using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
// Tay của Player — vừa là Provider (cho đi), vừa là Receiver (nhận vào).
// Không có loại hàng cố định, nhận được mọi thứ.
public class PlayerItemHolder : MonoBehaviour, IItemReceiver, IItemProvider, IHolderAnimatable
{
    [Header("Hold Settings")]
    [SerializeField] private Transform holdPoint; // Điểm giữ item
    [SerializeField] private int maxPerHold = 10; // Số item tối đa có thể giữ
    [SerializeField] private float customScaleForTheItemInHolder = 20f;

    [SerializeField] private int rows;
    [SerializeField] private int cols;

    [SerializeField] private float spacingX;
    [SerializeField] private float spacingY;
    [SerializeField] private float spacingZ;

    private ItemStack[] holdingItemSlot;
    private SlotReservationSystem slotReservationSystem;
    public ItemData ItemData => null;   // Sẵn sàng nhận mọi loại hàng

    public int MaxPerHold => maxPerHold;
    public Transform HoldPoint => holdPoint;

    public event Action<bool> OnHoldingStateChanged;

    public bool IsEmpty => slotReservationSystem.IsEmpty;
    public bool IsFull => slotReservationSystem.IsFull;

    public bool IsHoldingItems => !IsEmpty;

    public Transform RootTransform => holdPoint;
    private int MaxItemsPerLayer => rows * cols;

    private void Awake()
    {
        slotReservationSystem = new SlotReservationSystem(maxPerHold);
        holdingItemSlot = new ItemStack[maxPerHold]; // Khởi tạo mảng ô chứa của Player
    }

    public void OnItemArrived(ItemStack itemStack, int index)
    {
        if (index < 0 || index > holdingItemSlot.Length) return;

        itemStack.transform.localPosition = GetStackSlotLocalPosition(index);
        itemStack.transform.localRotation = Quaternion.identity;

        holdingItemSlot[index] = itemStack; // Thay thế cái null bằng hàng ItemStack
    }

    public bool TryRefill(IActor actor, int amount) => !IsFull;

    public bool TryTake(IActor actor, int amount) => !IsEmpty;

    public void CommitItem(int index, ItemStack itemStack)
    {
        slotReservationSystem.CommitOfSystem(index, itemStack); // Biến null thành item thật
        OnItemArrived(itemStack, index); // Gọi cập nhật visual
        // KHI HÀNG ĐÃ ĐÁP XUỐNG TAY: Kiểm tra để kích hoạt animation bưng đồ
        NotifyHoldingStateChanged();
    }

    public bool TryReserveSlot(ItemData itemData, int amount, out List<int> reservedSlotIndices)
    {
        reservedSlotIndices = new List<int>();

        for (int i = 0; i < amount; i++)
        {
            if (slotReservationSystem.ReserveSlotOfSystem(out int slotIndex))
            {
                reservedSlotIndices.Add(slotIndex);
            }
            else break;
        }
        return reservedSlotIndices.Count > 0;
    }

    public Vector3 GetStackSlotLocalPosition(int index)
    {
        return MoneyLayoutCalculator.GetPosition(
            index,
            MaxItemsPerLayer,
            rows,
            cols,
            spacingX,
            spacingY,
            spacingZ
            );
    }
     
    public List<ItemStack> DetachSpecificItem(ItemData targetItemData, int amount)
    {
        // 1. Tách khỏi Logic
        List<ItemStack> result = 
            slotReservationSystem.DetachSpecificType(targetItemData, amount);
        // 2. Tách khỏi Visual
        for(int i = 0; i < holdingItemSlot.Length; i++)
        {
            if (holdingItemSlot[i] != null && result.Contains(holdingItemSlot[i]))
            {
                holdingItemSlot[i] = null;
            }
        }
        // KHI ĐÃ BỐC HÀNG RA KHỎI TAY ĐỂ BAY ĐI: Kiểm tra lại xem tay còn món nào không
        NotifyHoldingStateChanged();
        return result;
    }

    public BaseFlyDestination GetFlyDestination(int slotIndex, ItemData itemData)
    {
        Vector3 localPos = GetStackSlotLocalPosition(slotIndex);

        return new FreeFlyDestination(holdPoint, localPos, customScaleForTheItemInHolder);
    }

    private void NotifyHoldingStateChanged()
    {
        // Bắn sự kiện ra ngoài, báo cho ai đang lắng nghe biết
        OnHoldingStateChanged?.Invoke(IsHoldingItems);
    }
}

