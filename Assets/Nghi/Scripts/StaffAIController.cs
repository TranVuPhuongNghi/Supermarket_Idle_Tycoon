using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class StaffAIController : MonoBehaviour, IActor
{
    public ActorType ActorType => ActorType.ShopStaff;

    public enum StaffState { Idle, EvaluateSituation, MovingToWarehouse, TakingItem, MovingToShop, RefillingItem }

    [Header("AI Settings")]
    [SerializeField] private float interactDistance = 1.5f;
    [SerializeField] private float thinkDelayWhenHolding = 0.25f;
    [SerializeField] private float thinkDelayWhenEmpty = 1.0f;
    [SerializeField] private float finalSettleDelay = 0.2f;

    [Header("References")]
    [SerializeField] private TransferSystem transferSystem;

    private NavMeshAgent agent;
    private CharacterAnimation characterAnimation;
    private CharacterItemHolder itemHolder;

    private StaffState currentState = StaffState.Idle;

    private ShelfContainer targetWarehouseShelf;
    private ShelfContainer targetShopShelf;

    private bool isExecutingTask = false;
    private bool wakeUpRequested = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        itemHolder = GetComponent<CharacterItemHolder>();
        characterAnimation = GetComponent<CharacterAnimation>();

        if (transferSystem == null)
            transferSystem = FindObjectOfType<TransferSystem>();
    }

    private void OnEnable()
    {
        ShelfRegistry.OnDemandChanged += HandleDemandChanged;
    }

    private void OnDisable()
    {
        ShelfRegistry.OnDemandChanged -= HandleDemandChanged;
    }

    private void HandleDemandChanged()
    {
        wakeUpRequested = true;
    }

    private void Start()
    {
        TransitionToState(StaffState.EvaluateSituation);
    }

    private void Update()
    {
        UpdateLocomotionAnimation();

        switch (currentState)
        {
            case StaffState.Idle:
                break;
            case StaffState.EvaluateSituation:
                DecideNextMove();
                break;
            case StaffState.MovingToWarehouse:
                CheckArrival(targetWarehouseShelf, StaffState.TakingItem);
                break;
            case StaffState.TakingItem:
                ExecuteTakeTask();
                break;
            case StaffState.MovingToShop:
                CheckArrival(targetShopShelf, StaffState.RefillingItem);
                break;
            case StaffState.RefillingItem:
                ExecuteRefillTask();
                break;
        }
    }

    private void UpdateLocomotionAnimation()
    {
        if (characterAnimation == null || agent == null) return;
        float speedPercent = agent.velocity.magnitude / agent.speed;
        characterAnimation.SetMoveSpeed(speedPercent);
    }

    private void TransitionToState(StaffState newState)
    {
        currentState = newState;
        isExecutingTask = false;
    }

    private void DecideNextMove()
    {
        if (itemHolder.IsHoldingItems)
        {
            if (FindShopForCurrentItems())
            {
                TransitionToState(StaffState.MovingToShop);
                return;
            }

            if (!itemHolder.IsFull && FindWarehouseForNeededItems())
            {
                TransitionToState(StaffState.MovingToWarehouse);
                return;
            }

            StartCoroutine(IdleRoutine(thinkDelayWhenHolding));
            return;
        }

        if (FindWarehouseForNeededItems())
        {
            TransitionToState(StaffState.MovingToWarehouse);
            return;
        }

        StartCoroutine(IdleRoutine(thinkDelayWhenEmpty));
    }

    private int CalculateRealNeededAmount(ItemData itemType)
    {
        return ShopDemandCalculator.CalculateRealNeededAmount(itemType);
    }

    private bool FindWarehouseForNeededItems()
    {
        targetWarehouseShelf = null;

        var shopNeededAmounts = ShelfRegistry.GetNeededAmountOfEachItemDataTypes();
        if (shopNeededAmounts == null || shopNeededAmounts.Count == 0) return false;

        foreach (var result in shopNeededAmounts)
        {
            ItemData neededItem = result.Key;

            if (CalculateRealNeededAmount(neededItem) <= 0) continue;

            foreach (var shelf in ShelfRegistry.GetAllWarehouseShelf())
            {
                if (shelf != null && !shelf.IsEmpty && shelf.GetAcceptedItemTypes().Contains(neededItem))
                {
                    IItemProvider provider = shelf as IItemProvider;
                    if (provider != null && provider.HasItem(neededItem))
                    {
                        targetWarehouseShelf = shelf as ShelfContainer;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private bool FindShopForCurrentItems()
    {
        targetShopShelf = null;

        foreach (var itemType in itemHolder.GetItemDataTopToBottom().Distinct())
        {
            foreach (var shelf in ShelfRegistry.GetAllShelves())
            {
                if (shelf != null && !shelf.IsFull && shelf.AcceptItemTypeOrNot(itemType))
                {
                    if (shelf is IShelf_Refill receiver && receiver.GetAvailableSlotCountForEachType(itemType) > 0)
                    {
                        targetShopShelf = shelf as ShelfContainer;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void CheckArrival(MonoBehaviour target, StaffState nextState)
    {
        if (target == null)
        {
            TransitionToState(StaffState.EvaluateSituation);
            return;
        }

        agent.SetDestination(target.transform.position);

        if (!agent.pathPending && agent.remainingDistance <= interactDistance)
        {
            agent.isStopped = true;
            TransitionToState(nextState);
        }
        else
        {
            agent.isStopped = false;
        }
    }

    private void ExecuteTakeTask()
    {
        if (isExecutingTask) return;
        isExecutingTask = true;

        IItemProvider provider = targetWarehouseShelf as IItemProvider;

        if (provider == null || itemHolder.IsFull || targetWarehouseShelf.IsEmpty)
        {
            FinishTakeTask();
            return;
        }

        List<TakeLane> lanes = new List<TakeLane>();
        Dictionary<ItemData, int> demand = new Dictionary<ItemData, int>();

        int currentTotalInHands = itemHolder.GetTotalItemsInHands();
        int remainingCapacity = itemHolder.MaxPerHold - currentTotalInHands;
        bool hasSomethingToTake = false;

        foreach (var itemType in provider.GetAcceptedItemTypes())
        {
            if (remainingCapacity <= 0) break;

            int strictlyNeedsToTake = CalculateRealNeededAmount(itemType);

            if (strictlyNeedsToTake > 0 && provider.HasItem(itemType))
            {
                int finalAmountToTake = Mathf.Min(strictlyNeedsToTake, remainingCapacity);

                lanes.Add(new TakeLane(provider, itemType));
                demand[itemType] = finalAmountToTake;

                remainingCapacity -= finalAmountToTake;
                hasSomethingToTake = true;
            }
        }

        if (!hasSomethingToTake)
        {
            FinishTakeTask();
            return;
        }

        List<ItemData> reservationOrder = demand.Keys
            .OrderByDescending(itemType => ShopDemandCalculator.GetShopPriorityRank(itemType))
            .ToList();

        bool started = transferSystem.TransferRoundRobin(lanes, itemHolder, this, demand, reservationOrder, () =>
        {
            FinishTakeTask();
        });

        if (!started) FinishTakeTask();
    }

    private void ExecuteRefillTask()
    {
        if (isExecutingTask) return;
        isExecutingTask = true;

        ShelfContainer receiver = targetShopShelf as ShelfContainer;
        if (receiver == null || itemHolder.IsEmpty || receiver.IsFull)
        {
            FinishRefillTask();
            return;
        }

        Dictionary<ItemData, int> amountsPerType = new Dictionary<ItemData, int>();

        foreach (var itemType in itemHolder.GetCurrentItemDataTypes())
        {
            if (!receiver.AcceptItemTypeOrNot(itemType)) continue;

            int amountInHands = itemHolder.GetTotalItemCountOf(itemType);
            int amountNeededAtShop = receiver.GetAvailableSlotCountForEachType(itemType);
            int amountToRefill = Mathf.Min(amountInHands, amountNeededAtShop);

            if (amountToRefill > 0) amountsPerType[itemType] = amountToRefill;
        }

        if (amountsPerType.Count == 0)
        {
            FinishRefillTask();
            return;
        }

        bool started = transferSystem.TransferMultipleTypes(itemHolder, receiver, this, amountsPerType, () =>
        {
            StartCoroutine(FinalSettleThenFinishRefill());
        });

        if (!started) FinishRefillTask();
    }

    private IEnumerator FinalSettleThenFinishRefill()
    {
        yield return new WaitForSeconds(finalSettleDelay);
        FinishRefillTask();
    }

    private void FinishTakeTask()
    {
        targetWarehouseShelf = null;

        if (!itemHolder.IsFull && FindWarehouseForNeededItems())
        {
            TransitionToState(StaffState.MovingToWarehouse);
        }
        else if (itemHolder.IsHoldingItems)
        {
            if (FindShopForCurrentItems())
                TransitionToState(StaffState.MovingToShop);
            else
                TransitionToState(StaffState.EvaluateSituation);
        }
        else
        {
            TransitionToState(StaffState.EvaluateSituation);
        }
    }

    private void FinishRefillTask()
    {
        targetShopShelf = null;

        if (itemHolder.IsHoldingItems)
        {
            if (FindShopForCurrentItems())
                TransitionToState(StaffState.MovingToShop);
            else
                TransitionToState(StaffState.EvaluateSituation);
        }
        else
        {
            TransitionToState(StaffState.EvaluateSituation);
        }
    }

    private IEnumerator IdleRoutine(float delay)
    {
        TransitionToState(StaffState.Idle);
        agent.isStopped = true;
        wakeUpRequested = false;

        float elapsed = 0f;
        while (elapsed < delay && !wakeUpRequested)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        TransitionToState(StaffState.EvaluateSituation);
    }
}
