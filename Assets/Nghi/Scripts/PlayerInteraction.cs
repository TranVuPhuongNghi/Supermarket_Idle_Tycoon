using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactionRadius = 2f; // Bán kính tương tác    
    [SerializeField] private int amountItemsToTransferEachTime = 1; // Số lượng item mỗi lần lấy

    [SerializeField] private float cooldown = 0.5f;

    [SerializeField] private Player playerActor;
    [SerializeField] private TransferSystem transferSystem;

    private float lastInteractTime;

    private PlayerItemHolder itemHolder;

    private Collider[] hitCollider = new Collider[20];

    private bool isTakingInProgress;
    private void Awake()
    {
        itemHolder = GetComponent<PlayerItemHolder>() ?? GetComponentInChildren<PlayerItemHolder>();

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

        if(now - lastInteractTime >= cooldown)  // Take hàng từ WarehouseShelf
        {
            if (TryTakeItemFromNearbyShelf())
            {
                lastInteractTime = now;
            }
        }
    }

    // FIX: Không gọi shelf.TryTake() trước rồi mới TransferItems nữa.
    // TransferSystem đã tự xử lý gate check (TryRefill + TryTake) bên trong.
    // Gọi riêng TryTake trước sẽ gây DOUBLE CHECK và tiềm năng DOUBLE DETACH.
    //public bool TryTakeItemFromNearbyShelf()
    //{
    //    if (itemHolder.IsFull) return false; // Nếu holder đầy rồi thì không Take thêm nữa 

    //    int availableSlot = itemHolder.AvailableSlots;
    //    if (availableSlot <= 0) return false;

    //    // Quét tất cả các Collider xung quanh
    //    int hitCount = Physics.OverlapSphereNonAlloc(transform.position, interactionRadius, hitCollider);
    //    List <ShelfContainer> validShelves = new List <ShelfContainer>();

    //    for(int i = 0; i < hitCount; i++)
    //    {
    //        // Kiểm tra xem Collider detect được có phải là 1 Shelf không 
    //        IShelf_Refill shelf = hitCollider[i].GetComponent<IShelf_Refill>();

    //        if (shelf == null || shelf.IsEmpty) continue; // Nếu Shelf không còn gì để lấy thì thôi 
    //        if (shelf is not ShelfContainer shelfContainer) continue;
    //        if (shelf is not IItemProvider provider) continue;
    //        if (!shelf.CanActorTake(playerActor)) continue;
    //        // Shelf có nhiều Collider vẫn chỉ tính 1 lần
    //        if (validShelves.Contains(shelfContainer)) continue; 

    //        // TransferSystem tự lo gate check (TryTake, TryRefill, TryReserveSlot)
    //        bool succeed = transferSystem.TransferItems(
    //            provider,
    //            itemHolder,
    //            playerActor,
    //            amountItemsToTransferEachTime
    //            );

    //        if (succeed) return true;
    //    }
    //    return false;
    //}

    public bool TryTakeItemFromNearbyShelf()
    {
        if(isTakingInProgress) return false;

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
            if (validShelves.Contains(shelfContainer)) continue; // Shelf có nhiều Collider vẫn chỉ tính 1 lần

            validShelves.Add(shelfContainer);
        }

        if (validShelves.Count == 0) return false;

        Dictionary<ItemData, int> shopNeededAmounts = ShopShelfRegistry.HasRegisteredShelves
            ? ShopShelfRegistry.GetNeededAmountOfEachItemDataTypes()
            : null;

        if (shopNeededAmounts == null || shopNeededAmounts.Count == 0) return false;

        Dictionary<ItemData, int> netDemand = new Dictionary<ItemData, int>();

        foreach (var kvp in shopNeededAmounts)
        {
            ItemData type = kvp.Key;
            int totalShopNeeds = kvp.Value;

            // Player đang cầm bao nhiêu (cộng cả hàng đang bay tới Player)?
            int playerAlreadyHas = itemHolder.GetTotalItemCountOf(type);

            // Nhu cầu thực sự = Quầy cần - Player đã cầm sẵn
            int actualNeed = totalShopNeeds - playerAlreadyHas;

            if (actualNeed > 0)
            {
                netDemand[type] = actualNeed;
            }
        }

        // Đã đủ hàng trên tay rồi thì ko lấy thêm!
        if (netDemand.Count == 0) return false;

        // Xây lane và bắt đầu lấy hàng với Net Demand chuẩn xác
        List<TakeLane> lanes = MultilayerInteractionHelper.BuildLanes(validShelves, netDemand);
        if (lanes.Count == 0) return false;

        isTakingInProgress = true;
        bool started = transferSystem.TransferRoundRobin(
            lanes, itemHolder, playerActor, netDemand,
            () => isTakingInProgress = false // Khóa này chỉ mở khi toàn bộ Coroutine đã Done!
        );

        if (!started) isTakingInProgress = false;
        return started;
    }

    public bool TryRefillItemFromNearbyShelf()
    {
        if (itemHolder.IsEmpty) return false; // Nếu như Holder không còn món nào để Refill thì thôi 

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRadius);

        foreach (Collider result in hitColliders)
        {
            IShelf_Refill shelf = result.GetComponent<IShelf_Refill>();

            if (shelf == null || shelf.IsFull) continue;
            if (shelf is not IItemReceiver receiver) continue;
            if (!shelf.CanActorRefill(playerActor)) continue;

            bool succeed = transferSystem.TransferItems(
                itemHolder,
                receiver,
                playerActor,
                amountItemsToTransferEachTime
                );

            if(succeed) return true;
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
