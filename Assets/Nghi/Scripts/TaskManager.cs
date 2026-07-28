using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public static class HolderRegistry
{
    private static readonly List<CharacterItemHolder> activeHolders = new List<CharacterItemHolder>();

    public static IReadOnlyList<CharacterItemHolder> ActiveHolders => activeHolders;

    public static void Register(CharacterItemHolder holder)
    {
        if (holder != null && !activeHolders.Contains(holder))
        {
            activeHolders.Add(holder);
        }
    }

    public static void Unregister(CharacterItemHolder holder)
    {
        if (holder != null)
        {
            activeHolders.Remove(holder);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnLoad()
    {
        activeHolders.Clear();
    }
}

public static class ShelfRegistry
{
    private static List<IShelf_Refill> registeredShelves = new List<IShelf_Refill>();

    private static List<IShelf_Refill> registeredWarehouseShelves = new List<IShelf_Refill>();

    public static IReadOnlyList<IShelf_Refill> GetAllShelves() => registeredShelves;
    public static IReadOnlyList<IShelf_Refill> GetAllWarehouseShelf() => registeredWarehouseShelves;

    public static bool HasRegisteredShelves => registeredShelves.Count > 0;

    public static event System.Action OnDemandChanged;

    public static void Register(IShelf_Refill shelf)
    {
        if (shelf == null) return;

        if (shelf.Role == ShelfRole.Shop && !registeredShelves.Contains(shelf))
        {
            registeredShelves.Add(shelf);
            shelf.OnShelfNeedRefill += HandleShelfNeedRefill; // FIX
        }

        if (shelf.Role == ShelfRole.Warehouse && !registeredWarehouseShelves.Contains(shelf))
        {
            registeredWarehouseShelves.Add(shelf);
        }

        NotifyDemandChanged(); 
    }

    public static void Unregister(IShelf_Refill shelf)
    {
        if (shelf == null) return;

        if (shelf.Role == ShelfRole.Shop && registeredShelves.Contains(shelf))
        {
            registeredShelves.Remove(shelf);
            shelf.OnShelfNeedRefill -= HandleShelfNeedRefill; // FIX
        }

        if (shelf.Role == ShelfRole.Warehouse && registeredWarehouseShelves.Contains(shelf))
        {
            registeredWarehouseShelves.Remove(shelf);
        }
    }

    private static void HandleShelfNeedRefill(IShelf_Refill shelf) => NotifyDemandChanged();

    public static void NotifyDemandChanged() => OnDemandChanged?.Invoke();

    public static Dictionary<ItemData, int> GetNeededAmountOfEachItemDataTypes()
    {
        Dictionary<ItemData, int> neededAmountOfEachItemDataTypes = new Dictionary<ItemData, int>();

        foreach (IShelf_Refill shelf in registeredShelves)
        {
            if (shelf == null) continue;

            HashSet<ItemData> acceptedItemData = shelf.GetAcceptedItemTypes();
            if (acceptedItemData == null) continue;

            foreach (var itemData in acceptedItemData)
            {
                int availableSlotCount = shelf.GetAvailableSlotCountForEachType(itemData);
                if (availableSlotCount <= 0) continue;

                neededAmountOfEachItemDataTypes[itemData] =
                    neededAmountOfEachItemDataTypes.TryGetValue(itemData, out int existingLackAmount) ?
                    existingLackAmount + availableSlotCount :
                    availableSlotCount;
            }
        }
        return neededAmountOfEachItemDataTypes;
    }
}

public static class ShopDemandCalculator
{
    public static int CalculateRealNeededAmount(ItemData itemType)
    {
        int totalShopDemand = 0;

        foreach (var shelf in ShelfRegistry.GetAllShelves())
        {
            if (shelf != null && !shelf.IsFull && shelf.AcceptItemTypeOrNot(itemType))
            {
                if (shelf is IShelf_Refill receiver)
                    totalShopDemand += receiver.GetAvailableSlotCountForEachType(itemType);
            }
        }

        int totalItemsHeldByAllActors = 0;

        foreach (var holder in HolderRegistry.ActiveHolders)
        {
            if (holder != null)
            {
                totalItemsHeldByAllActors += holder.GetTotalItemCountOf(itemType);
            }
        }

        return Mathf.Max(0, totalShopDemand - totalItemsHeldByAllActors);
    }

    public static Dictionary<ItemData, int> GetNetDemandForActor(CharacterItemHolder currentHolder)
    {
        Dictionary<ItemData, int> netDemand = new Dictionary<ItemData, int>();

        Dictionary<ItemData, int> shopNeededAmounts = ShelfRegistry.HasRegisteredShelves
            ? ShelfRegistry.GetNeededAmountOfEachItemDataTypes()
            : null;

        if (shopNeededAmounts == null || shopNeededAmounts.Count == 0) return netDemand;

        foreach (var kvp in shopNeededAmounts)
        {
            int actualNeed = CalculateRealNeededAmount(kvp.Key);
            if (actualNeed > 0)
            {
                netDemand[kvp.Key] = actualNeed;
            }
        }

        return netDemand;
    }

    public static int GetShopPriorityRank(ItemData itemType)
    {
        if (itemType == null) return int.MaxValue;

        IReadOnlyList<IShelf_Refill> shelves = ShelfRegistry.GetAllShelves();
        for (int i = 0; i < shelves.Count; i++)
        {
            IShelf_Refill shelf = shelves[i];
            if (shelf != null && !shelf.IsFull && shelf.AcceptItemTypeOrNot(itemType) &&
                shelf.GetAvailableSlotCountForEachType(itemType) > 0)
            {
                return i;
            }
        }

        return int.MaxValue;
    }
}
