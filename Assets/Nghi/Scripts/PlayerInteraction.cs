using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour 
{
    [SerializeField] private float interactionRadius = 2f; // Bán kính tương tác    
    [SerializeField] private int amountItemsToTransferEachTime = 1; // Số lượng item mỗi lần lấy

    [SerializeField] private float cooldown = 0.5f;

    [SerializeField] private Player playerActor;
    [SerializeField] private TransferSystem transferSystem;
     
    private float lastInteractTime;

    private CharacterItemHolder itemHolder;

    private Collider[] hitCollider = new Collider[20];
     
    private bool isTakingInProgress;
    private void Awake()
    {
        itemHolder = GetComponent<CharacterItemHolder>() ?? GetComponentInChildren<CharacterItemHolder>();

        if (transferSystem == null)
        {
            transferSystem = FindObjectOfType<TransferSystem>();
            if (transferSystem == null)
            {
                Debug.LogError("[PlayerInteraction] Thiếu TransferSystem trong Scene!");
            }
        }
    }

    void Update()
    {
        float now = Time.time;
        // Refill ShopShelf ưu tiên hơn: nếu đang đứng cạnh ShopShelf và có hàng thì refill trước
        if (now - lastInteractTime >= cooldown)
        {
            if (TryRefillItemFromNearbyShelf())
            {
                lastInteractTime = now;
                return; // Đã làm gì đó rồi, frame này không take nữa
            }
        }

        if (now - lastInteractTime >= cooldown)  // Take hàng từ WarehouseShelf
        {
            if (TryTakeItemFromNearbyShelf())  
            {
                lastInteractTime = now;
            }
        }
    } 

    public bool TryTakeItemFromNearbyShelf()
    {
        if (isTakingInProgress) return false;

        if (itemHolder.IsFull) return false;

        int hitCount = Physics.OverlapSphereNonAlloc
            (transform.position, interactionRadius, hitCollider);

        List<ShelfContainer> validShelves = new List<ShelfContainer>();

        for (int i = 0; i < hitCount; i++)
        {
            IShelf_Refill shelf = hitCollider[i].GetComponent<IShelf_Refill>();

            if (shelf == null || shelf.IsEmpty) continue;
            if (shelf is not ShelfContainer shelfContainer) continue;
            if (shelf is not IItemProvider) continue;
            if (!shelf.CanActorTake(playerActor)) continue;
            if (validShelves.Contains(shelfContainer)) continue;

            validShelves.Add(shelfContainer);
        }

        if (validShelves.Count == 0) return false;

        if (!ShelfRegistry.HasRegisteredShelves) return false;

        Dictionary<ItemData, int> netDemand = ShopDemandCalculator.GetNetDemandForActor(itemHolder);

        if (netDemand.Count == 0) return false;

        List<TakeLane> lanes = MultilayerInteractionHelper.BuildLanes(validShelves, netDemand);
        if (lanes.Count == 0) return false;

        List<ItemData> reservationOrder = netDemand.Keys
            .OrderByDescending(itemType => ShopDemandCalculator.GetShopPriorityRank(itemType))
            .ToList();

        isTakingInProgress = true;
        bool started = transferSystem.TransferRoundRobin(
            lanes, itemHolder, playerActor, netDemand, reservationOrder,
            () => isTakingInProgress = false
        );

        if (!started) isTakingInProgress = false;
        return started;
    }

    public bool TryRefillItemFromNearbyShelf()
    {
        if (itemHolder.IsEmpty) return false; 

        ItemData topItem = itemHolder.GetItemDataTopToBottom().FirstOrDefault();
        if (topItem == null) return false;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRadius);

        foreach (Collider result in hitColliders)
        {
            IShelf_Refill shelf = result.GetComponent<IShelf_Refill>();

            if (shelf == null || shelf.IsFull) continue;
            if (shelf is not IItemReceiver receiver) continue;
            if (!shelf.CanActorRefill(playerActor)) continue;

            HashSet<ItemData> acceptedTypes = receiver.GetAcceptedItemTypes();
            bool canAcceptTopItem = acceptedTypes == null ||
                                    acceptedTypes.Contains(topItem) ||
                                    receiver.AcceptItemTypeOrNot(topItem);

            if (!canAcceptTopItem) continue;

            bool succeed = transferSystem.TransferSpecificItem(
                itemHolder,
                receiver,
                playerActor,
                topItem,
                amountItemsToTransferEachTime
            );

            if (succeed) return true; 
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
