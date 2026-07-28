using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransferSystem : MonoBehaviour
{
    [SerializeField] private float staggerDelay = 0.2f;

    private WaitForSeconds staggerWaitCached;

    private void Awake()
    {
        staggerWaitCached = new WaitForSeconds(staggerDelay);
    }

    private readonly struct FlightTask
    {
        public readonly IItemProvider Provider;
        public readonly IItemReceiver Receiver;
        public readonly ItemData ItemType;
        public readonly int SlotIndex;

        public FlightTask(IItemProvider provider, IItemReceiver receiver, ItemData itemType, int slotIndex)
        {
            Provider = provider;
            Receiver = receiver;
            ItemType = itemType;
            SlotIndex = slotIndex;
        }
    }
 

    public bool TransferMultipleTypes(IItemProvider provider, IItemReceiver receiver, IActor actor,
        Dictionary<ItemData, int> amountsPerType, Action onCompleted = null)
    {
        return StartRefillInStackOrder(provider, receiver, actor, amountsPerType, onCompleted);
    }

    private bool StartRefillInStackOrder(IItemProvider provider, IItemReceiver receiver, IActor actor,
        Dictionary<ItemData, int> amountsPerType, Action onCompleted)
    {
        if (provider == null || receiver == null || amountsPerType == null || amountsPerType.Count == 0)
        {
            onCompleted?.Invoke();
            return false;
        }

        if (receiver.IsFull) { onCompleted?.Invoke(); return false; }
        if (!receiver.TryRefill(actor, 1)) { onCompleted?.Invoke(); return false; }

        List<ItemData> departureOrder = BuildDepartureOrder(provider, amountsPerType);
        if (departureOrder.Count == 0) { onCompleted?.Invoke(); return false; }

        Dictionary<ItemData, Queue<int>> reservedSlotsPerType = new Dictionary<ItemData, Queue<int>>();
        foreach (var kvp in amountsPerType)
        {
            if (kvp.Value <= 0) continue;
            if (receiver.TryReserveSlot(kvp.Key, kvp.Value, out List<int> indices) && indices.Count > 0)
            {
                reservedSlotsPerType[kvp.Key] = new Queue<int>(indices);
            }
        }

        if (reservedSlotsPerType.Count == 0) { onCompleted?.Invoke(); return false; }

        List<FlightTask> plan = new List<FlightTask>(); 

        foreach (ItemData itemType in departureOrder)
        {
            if (!reservedSlotsPerType.TryGetValue(itemType, out Queue<int> slotQueue) || slotQueue.Count == 0)
                continue;

            plan.Add(new FlightTask(provider, receiver, itemType, slotQueue.Dequeue()));
        }

        if (plan.Count == 0) { onCompleted?.Invoke(); return false; }

        StartCoroutine(StaggeredFlightRoutine(plan, onCompleted));
        return true;
    }

    private List<ItemData> BuildDepartureOrder(IItemProvider provider, Dictionary<ItemData, int> amountsPerType)
    {
        List<ItemData> order = new List<ItemData>();

        if (provider is CharacterItemHolder holder)
        {
            Dictionary<ItemData, int> remaining = new Dictionary<ItemData, int>(amountsPerType);

            foreach (ItemData itemData in holder.GetItemDataTopToBottom())
            {
                if (remaining.TryGetValue(itemData, out int left) && left > 0)
                {
                    order.Add(itemData);
                    remaining[itemData] = left - 1;
                }
            }
        }
        else
        {
            foreach (var kvp in amountsPerType)
                for (int i = 0; i < kvp.Value; i++) order.Add(kvp.Key);
        }

        return order;
    }

    public bool TransferRoundRobin(List<TakeLane> lanes, IItemReceiver receiver, IActor actor,
        Dictionary<ItemData, int> demand, List<ItemData> reservationOrder, Action onCompleted = null)
    {
        if (lanes == null || lanes.Count == 0 || receiver == null || demand == null || demand.Count == 0)
        {
            onCompleted?.Invoke();
            return false;
        }

        if (receiver.IsFull) { onCompleted?.Invoke(); return false; }
        if (!receiver.TryRefill(actor, 1)) { onCompleted?.Invoke(); return false; }

        Dictionary<ItemData, List<IItemProvider>> providersPerType = new Dictionary<ItemData, List<IItemProvider>>();
        foreach (var lane in lanes)
        {
            if (lane == null || lane.ItemData == null || lane.Provider == null) continue;

            if (!providersPerType.TryGetValue(lane.ItemData, out List<IItemProvider> providerList))
            {
                providerList = new List<IItemProvider>();
                providersPerType[lane.ItemData] = providerList;
            }

            if (!providerList.Contains(lane.Provider)) providerList.Add(lane.Provider);
        }

        List<ItemData> orderToProcess = (reservationOrder != null && reservationOrder.Count > 0)
            ? new List<ItemData>(reservationOrder)
            : new List<ItemData>(demand.Keys);

        orderToProcess.Reverse();

        List<FlightTask> plan = new List<FlightTask>();

        foreach (ItemData itemType in orderToProcess)
        {
            if (!demand.TryGetValue(itemType, out int amountToReserve) || amountToReserve <= 0) continue;
            if (!providersPerType.TryGetValue(itemType, out List<IItemProvider> providersForType)
                || providersForType.Count == 0) continue;

            if (!receiver.TryReserveSlot(itemType, amountToReserve, out List<int> reservedIndices)
                || reservedIndices.Count == 0) continue;

            for (int i = 0; i < reservedIndices.Count; i++)
            {
                IItemProvider assignedProvider = providersForType[i % providersForType.Count];
                plan.Add(new FlightTask(assignedProvider, receiver, itemType, reservedIndices[i]));
            }
        }

        if (plan.Count == 0)
        {
            onCompleted?.Invoke();
            return false;
        }

        plan.Sort((a, b) => a.SlotIndex.CompareTo(b.SlotIndex));

        StartCoroutine(StaggeredFlightRoutine(plan, onCompleted));
        return true;
    }

    private IEnumerator StaggeredFlightRoutine(List<FlightTask> plan, Action onAllLanded)
    {
        int remainingToLand = plan.Count;

        void HandleOneLanded()
        {
            remainingToLand--;
            if (remainingToLand <= 0) onAllLanded?.Invoke();
        }

        foreach (var task in plan)
        {
            LaunchOneFlight(task.Provider, task.Receiver, task.ItemType, task.SlotIndex, HandleOneLanded);
            yield return staggerWaitCached;
        }
    }

    private void LaunchOneFlight(IItemProvider provider, IItemReceiver receiver, ItemData itemData,
        int slotIndex, Action onLandedOrFailed)
    {
        List<ItemStack> detached = provider.DetachSpecificItem(itemData, 1);

        if (detached == null || detached.Count == 0)
        {
            receiver.CancelReservation(new List<int> { slotIndex });
            onLandedOrFailed?.Invoke();
            return;
        }

        ItemStack itemStack = detached[0];
        BaseFlyDestination destination = receiver.GetFlyDestination(slotIndex, itemStack.ItemData);

        if (destination == null)
        {
            receiver.CancelReservation(new List<int> { slotIndex });
            onLandedOrFailed?.Invoke();
            return;
        }

        Action<FlyingObject> onArrived = arrivedObj =>
        {
            if (arrivedObj is ItemStack arrivedItemStack)
                receiver.CommitItem(slotIndex, arrivedItemStack);

            onLandedOrFailed?.Invoke();
        };

        IFlyArrivalHandler handler = new ItemArrivalHandler<ItemStack>(destination, onArrived);
        itemStack.FlyTo(destination, handler);
    }

    private List<ItemData> HandleAcceptableItemData(IItemProvider provider, IItemReceiver receiver)
    {
        List<ItemData> result = new List<ItemData>();
        HashSet<ItemData> providerItemDataTypes = provider is CharacterItemHolder holder ?
            holder.GetCurrentItemDataTypes() : provider.GetAcceptedItemTypes();

        if (providerItemDataTypes == null || providerItemDataTypes.Count == 0) return result;

        HashSet<ItemData> receiverAcceptedItemDataTypes = receiver.GetAcceptedItemTypes();

        foreach (ItemData itemType in providerItemDataTypes)
        {
            if (itemType == null) continue;
            bool receiverAcceptType = receiverAcceptedItemDataTypes == null ||
                receiver.AcceptItemTypeOrNot(itemType);

            if (receiverAcceptType) result.Add(itemType);
        }
        return result;
    }

    public bool TransferSpecificItem(IItemProvider provider, IItemReceiver receiver, IActor actor, ItemData targetItem, int amount)
    {
        if (provider == null || receiver == null || targetItem == null) return false;
        if (receiver.IsFull) return false;
        if (!receiver.TryRefill(actor, amount)) return false;

        // Kiểm tra receiver có chấp nhận loại này không
        HashSet<ItemData> accepted = receiver.GetAcceptedItemTypes();
        if (accepted != null && !accepted.Contains(targetItem) && !receiver.AcceptItemTypeOrNot(targetItem))
        {
            return false;
        }

        Dictionary<ItemData, int> amountsPerType = new Dictionary<ItemData, int>
    {
        { targetItem, amount }
    };

        return StartRefillInStackOrder(provider, receiver, actor, amountsPerType, null);
    }
}


