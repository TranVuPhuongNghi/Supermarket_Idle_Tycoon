using DG.Tweening;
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

    [SerializeField] private float dropDownDuration = 0.2f;

    private ItemStack[] holdingItemSlot;
    private SlotReservationSystem slotReservationSystem;
    public ItemData ItemData => null;   // Set PlayerHolder = null = nhận tất cả mọi loại hàng 

    public int MaxPerHold => maxPerHold;
    public Transform HoldPoint => holdPoint;
    public Transform RootTransform => holdPoint;

    public event Action<bool> OnHoldingStateChanged;

    public bool IsEmpty => slotReservationSystem.IsEmpty;
    public bool IsFull => slotReservationSystem.IsFull;

    public bool IsHoldingItems => !IsEmpty;
    // Tay nhận tất cả mọi loại, chỉ fail khi đã đầy.
    private int MaxItemsPerLayer => rows * cols;

    public int AvailableSlots => slotReservationSystem.AvailableSlots; // Công khai số Slot trống 

    public bool AcceptItemTypeOrNot(ItemData itemData) => !IsFull;
    public HashSet<ItemData> GetAcceptedItemTypes() => null; // null = không giới hạn loại

    public HashSet<ItemData> GetCurrentItemDataTypes() => slotReservationSystem.GetTypeOfItemData();
    private void Awake()
    {
        slotReservationSystem = new SlotReservationSystem(maxPerHold);
        holdingItemSlot = new ItemStack[maxPerHold]; // Khởi tạo mảng ô chứa của Player
    }

    public bool TryRefill(IActor actor, int amount) => !IsFull;

    public bool TryTake(IActor actor, int amount) => !IsEmpty;

    public void OnItemArrived(ItemStack itemStack, int index)
    {
        if (index < 0 || index >= holdingItemSlot.Length) return;

        itemStack.transform.localPosition = GetTargetLocalPositionFromSystem(index);

        itemStack.transform.localRotation = itemStack.ItemData != null ?
            Quaternion.Euler(itemStack.ItemData.itemRotation) : Quaternion.identity;

        holdingItemSlot[index] = itemStack; // Thay thế cái null bằng hàng ItemStack
    }

    public bool TryReserveSlot(ItemData itemData, int amount, out List<int> reservedSlotIndices)
    {
        reservedSlotIndices = new List<int>();

        for (int i = 0; i < amount; i++)
        {
            if (slotReservationSystem.ReserveSlotOfSystem(itemData, out int slotIndex))
            {
                reservedSlotIndices.Add(slotIndex);
            }
            else break;
        }
        return reservedSlotIndices.Count > 0;
    }

    public void CancelReservation(List<int> reservedIndices) =>
        slotReservationSystem.CancelReservation(reservedIndices);

    public void CommitItem(int index, ItemStack itemStack)
    {
        slotReservationSystem.CommitOfSystem(index, itemStack); // Biến null thành item thật
        OnItemArrived(itemStack, index); // Gọi cập nhật visual
        // KHI HÀNG ĐÃ ĐÁP XUỐNG TAY: Kiểm tra để kích hoạt animation bưng đồ
        NotifyHoldingStateChanged();
    }
     
    public List<ItemStack> DetachSpecificItem(ItemData targetItemData, int amount)
    {
        // 1. Tách khỏi Logic
        List<ItemStack> result = 
            slotReservationSystem.DetachSpecificType(targetItemData, amount);
        // 2. Tách khỏi Visual
        for(int i = holdingItemSlot.Length - 1; i >= 0; i--)
        {
            if (holdingItemSlot[i] != null && result.Contains(holdingItemSlot[i]))
            {
                holdingItemSlot[i] = null;
            }
        }

        RefreshVisualFromLogic();
        // KHI ĐÃ BỐC HÀNG RA KHỎI TAY ĐỂ BAY ĐI: Kiểm tra lại xem tay còn món nào không
        NotifyHoldingStateChanged();
        return result;
    }

    // Sau khi có item rời đi — đảm bảo không còn slot nào lệch/ chồng chéo,
    // đồng thời tween mượt các item còn lại "rơi" xuống đúng vị trí mới (DropBack).
    private void RefreshVisualFromLogic()
    {
        for(int i = 0; i < holdingItemSlot.Length; i++) // Dọn sạch Visual cũ để nạp lại từ Logic
        {
            ItemStack logicItem = slotReservationSystem.GetItemStackAt(i); // Lấy Item Logic ra 

            if (logicItem == null) continue;
            // Lấy dữ liệu đã dồn chuẩn xác từ SlotReservationSystem ép lên lại Visual
            holdingItemSlot[i] = logicItem; // Thay ItemStack cũ trong slot bằng ItemStack Logic 

            logicItem.transform.DOKill();
            Vector3 targetLocalPos = GetTargetLocalPositionFromSystem(i);
            logicItem.transform.DOLocalMoveY(targetLocalPos.y, dropDownDuration).SetEase(Ease.OutQuad);

        }
    }

    // HÀM TÍNH ĐÍCH ĐẾN KHI BẮT ĐẦU BAY
    public BaseFlyDestination GetFlyDestination(int slotIndex, ItemData itemData)
    {
        Vector3 targetLocalPos = GetTargetLocalPositionFromSystem(slotIndex); 

        float targetScale = (itemData != null) ? itemData.itemDefaultScale : customScaleForTheItemInHolder;

        return new FreeFlyDestination(holdPoint, targetLocalPos, targetScale);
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

    private void NotifyHoldingStateChanged()
    {
        // Bắn sự kiện ra ngoài, báo cho ai đang lắng nghe biết
        OnHoldingStateChanged?.Invoke(IsHoldingItems);
    }

    private Vector3 GetTargetLocalPositionFromSystem(int slotIndex)
    {
        Vector3 targetPosition = GetStackSlotLocalPosition(slotIndex);
        // Hỏi hệ thống đặt chỗ xem cao độ bù đắp trục Y là bao nhiêu
        targetPosition.y = slotReservationSystem.CalculateDynamicHeightOffset(slotIndex, MaxItemsPerLayer);
        return targetPosition;
    }

    public int GetTotalItemCountOf(ItemData itemData)
    {
        return slotReservationSystem.GetTotalItemCountOf(itemData); 
    }
}

