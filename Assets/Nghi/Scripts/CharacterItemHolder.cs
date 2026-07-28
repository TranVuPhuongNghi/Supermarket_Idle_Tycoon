using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
// Tay của Player — vừa là Provider (cho đi), vừa là Receiver (nhận vào).
// Không có loại hàng cố định, nhận được mọi thứ.
public class CharacterItemHolder : MonoBehaviour, IItemReceiver, IItemProvider, IHolderAnimatable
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
    private bool isInitialized = false;

    public ItemData ItemData => null;   // Set PlayerHolder = null = nhận tất cả mọi loại hàng 

    public int MaxPerHold => maxPerHold;
    public Transform HoldPoint => holdPoint;
    public Transform RootTransform => holdPoint;

    public event Action<bool> OnHoldingStateChanged;

    public bool IsEmpty
    {
        get
        {
            InitializeIfNeeded();
            return slotReservationSystem.IsEmpty;
        }
    }

    public bool IsFull
    {
        get
        {
            InitializeIfNeeded(); 
            return slotReservationSystem.IsFull;
        }
    }

    public bool IsHoldingItems => !IsEmpty;

    // Tay nhận tất cả mọi loại, chỉ fail khi đã đầy.
    private int MaxItemsPerLayer => rows * cols;

    public bool AcceptItemTypeOrNot(ItemData itemData) => !IsFull;
    public HashSet<ItemData> GetAcceptedItemTypes() => null; // null = không giới hạn loại

    public HashSet<ItemData> GetCurrentItemDataTypes() => slotReservationSystem.GetTypeOfItemData();

    private int visualHoldCount = 0;
    private bool lastNotifiedVisualHolding = false;

    private void InitializeIfNeeded()
    {
        if (isInitialized) return;

        slotReservationSystem = new SlotReservationSystem(maxPerHold);
        holdingItemSlot = new ItemStack[maxPerHold];
        isInitialized = true;
    }

    private void Awake()
    {
        // Khởi tạo 1 lần duy nhất, cấm new lại lung tung gây rác memory
        InitializeIfNeeded();
    }

    private void OnEnable()
    {
        HolderRegistry.Register(this);
    }

    private void OnDisable()
    {
        HolderRegistry.Unregister(this);
    }

    public bool TryRefill(IActor actor, int amount) => !IsFull;

    public bool TryTake(IActor actor, int amount) => !IsEmpty;

    public void OnItemArrived(ItemStack itemStack, int index)
    {
        if (index < 0 || index >= holdingItemSlot.Length) return;

        // Vị trí tạm thời khi vừa đáp xuống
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

        // Item vừa THỰC SỰ đáp xuống tay -> visual hold tăng đúng 1.
        visualHoldCount++;
        NotifyHoldingStateChangedIfNeeded();

        RefreshVisualFromLogic();
    }

    public List<ItemStack> DetachSpecificItem(ItemData targetItemData, int amount)
    {
        // 1. Tách khỏi Logic
        List<ItemStack> result = slotReservationSystem.DetachSpecificType(targetItemData, amount);

        // 2. Tách khỏi Visual
        for (int i = holdingItemSlot.Length - 1; i >= 0; i--)
        {
            if (holdingItemSlot[i] != null && result.Contains(holdingItemSlot[i]))
            {
                holdingItemSlot[i] = null;
            }
        }

        RefreshVisualFromLogic();

        if (result.Count > 0)
        {
            visualHoldCount = Mathf.Max(0, visualHoldCount - result.Count);
            NotifyHoldingStateChangedIfNeeded();
        }

        return result;
    }

    private void NotifyHoldingStateChangedIfNeeded()
    {
        bool currentlyHoldingVisually = visualHoldCount > 0;
        if (currentlyHoldingVisually == lastNotifiedVisualHolding) return;

        lastNotifiedVisualHolding = currentlyHoldingVisually;
        OnHoldingStateChanged?.Invoke(currentlyHoldingVisually);
    }

    private void RefreshVisualFromLogic()
    {
        for (int i = 0; i < holdingItemSlot.Length; i++)
        {
            ItemStack logicItem = slotReservationSystem.GetItemStackAt(i);

            holdingItemSlot[i] = logicItem;

            if (logicItem == null) continue;

            // Nếu có hàng thật, update lại tween cho mượt mà (dồn đồ xuống hoặc đôn đồ lên)
            logicItem.transform.DOKill();
            Vector3 targetLocalPos = GetTargetLocalPositionFromSystem(i);
            logicItem.transform.DOLocalMoveY(targetLocalPos.y, dropDownDuration).SetEase(Ease.OutQuad);
        }
    }

    public BaseFlyDestination GetFlyDestination(int slotIndex, ItemData itemData)
    {
        Vector3 targetLocalPos = GetTargetLocalPositionFromSystem(slotIndex);
        float targetScale = (itemData != null) ? itemData.itemDefaultScale : customScaleForTheItemInHolder;

        return new FreeFlyDestination(holdPoint, targetLocalPos, targetScale);
    }

    public Vector3 GetStackSlotLocalPosition(int index)
    {
        return MoneyLayoutCalculator.GetPosition(
            index, MaxItemsPerLayer, rows, cols, spacingX, spacingY, spacingZ
        );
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

    public int GetTotalItemsInHands()
    {
        int total = 0;
        HashSet<ItemData> currentTypes = GetCurrentItemDataTypes();
        if (currentTypes != null)
        {
            foreach (var type in currentTypes)
            {
                total += GetTotalItemCountOf(type);
            }
        }
        return total;
    }

    public bool HasItem(ItemData targetItemData)
    {
        if (targetItemData == null) return false;
        return GetTotalItemCountOf(targetItemData) > 0;
    }

    public IEnumerable<ItemData> GetItemDataTopToBottom() =>
        slotReservationSystem.GetOccupiedItemDataTopToBottom(0, maxPerHold);
}

