using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactionRadius = 2f; // Bán kính tương tác    
    [SerializeField] private int amountItemsToTransferEachTime = 1; // Số lượng item mỗi lần lấy
    [SerializeField] private float takeCooldown = 0.5f;
    [SerializeField] private Player playerActor;
    [SerializeField] private float flyDuration;

    [SerializeField] private TransferSystem transferSystem;

    private float lastTakeTime;
    private PlayerItemHolder itemHolder;


    private void Awake()
    {
        itemHolder = GetComponent<PlayerItemHolder>();

        if (itemHolder == null)
        {
            itemHolder = GetComponentInChildren<PlayerItemHolder>();
        }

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
        if (Time.time - lastTakeTime < takeCooldown) return;

        bool success = TryTakeItemFromNearbyShelf();

        if (success)
        {
            lastTakeTime = Time.time;
        }
    }

    /// FIX: Không gọi shelf.TryTake() trước rồi mới TransferItems nữa.
    /// TransferSystem đã tự xử lý gate check (TryRefill + TryTake) bên trong.
    /// Gọi riêng TryTake trước sẽ gây DOUBLE CHECK và tiềm năng DOUBLE DETACH.
    public bool TryTakeItemFromNearbyShelf()
    {
        if (itemHolder.IsFull) return false;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRadius);

        foreach (var collider in hitColliders)
        {
            IShelf_Refill shelf = collider.GetComponent<IShelf_Refill>();

            if (shelf == null || shelf.IsEmpty) continue;
            if (shelf is not IItemProvider provider) continue;

            // TransferSystem tự lo gate check (TryTake, TryRefill, TryReserveSlot)
            bool succeed = transferSystem.TransferItems(
                provider,
                itemHolder,
                playerActor,
                amountItemsToTransferEachTime
                );

            if (succeed) return true;
        }
        return false;

    }

    public bool TryRefillItemFromNearbyShelf()
    {
        if (itemHolder.IsEmpty) return false;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRadius);

        foreach (Collider result in hitColliders)
        {
            IItemReceiver receiver = result.GetComponent<IItemReceiver>();
            // Điều kiện: Có receiver, receiver chưa đầy, và tay Player có đồ
            if (receiver == null || receiver.IsFull) continue;

            bool succeed = transferSystem.TransferItems(
                itemHolder,
                receiver,
                playerActor,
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
