using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ShelfContainer : MonoBehaviour, IShelfSetUp, IShelf_Refill
{
    [Header("Components")]
    [SerializeField] protected ItemStorage itemStorage;
    [SerializeField] protected ItemVisualizer itemVisualizer;
    [Header("Data Settings")]
    [SerializeField] protected ShelfInfoData info;
    [SerializeField] protected ItemData itemData;

    protected IShelfRule rule;
    protected SlotReservationSystem slotReservationSystem;

    public ItemStorage ItemStorage => itemStorage;
    public ItemVisualizer ItemVisualizer => itemVisualizer;

    public ItemData ItemData => itemData;

    public bool IsEmpty => itemStorage.IsEmpty;
    public bool IsFull => itemStorage.IsFull || slotReservationSystem.IsFull;

    public Transform RootTransform => transform;
    public bool NeedRefill => itemStorage.NeedsReFill;
    public int AvailableVisualCount => itemVisualizer.VisualCount;
    public int StorageCount => itemStorage.CurrentItemAmount;

    public event Action<IShelf_Refill> OnShelfNeedRefill;
    protected virtual int GetCapacity()
    {
        return GetTotalCapacityFromInfoConfig();
    }

    public int GetTotalCapacityFromInfoConfig()
    {
        int totalCapacity = 0;

        foreach (var c in info.configOfEachLevelList)
        {
            totalCapacity += c.capacity;
        }
        return totalCapacity;
    }

    public void SetItemData(ItemData data)
    {
        if (data == null)
        {
            Debug.LogError("❌ ItemData null");
            return;
        }

        itemData = data; // Gán dữ liệu ItemStack cho kệ
        itemStorage.SetItemData(data); // Gán dữ liệu ItemStack cho ItemStorage
    }

    public void SetShelfLayoutInfo(ShelfInfoData _info)
    {
        if (info == null)
        {
            Debug.LogError($"❌ ShelfLayoutData is NULL on {gameObject.name}");
            return;
        }
        info = _info;
        itemVisualizer.SetupLayoutInfo(info, GetTotalCapacityFromInfoConfig());
    }

    public void ApplyRotation(Vector3 rot) => 
        itemVisualizer.ApplyShelfRotationVisualParent(rot);

    public void RequestRefill() => OnShelfNeedRefill?.Invoke(this);

    protected virtual void Awake()
    {
        if (itemStorage == null)
        {
            itemStorage = GetComponent<ItemStorage>();
        }

        if (itemVisualizer == null)
        {
            itemVisualizer = GetComponent<ItemVisualizer>();
        }

        int totalCapacity = GetCapacity();

        slotReservationSystem = new SlotReservationSystem(totalCapacity);
        // Khởi tạo mảng cố định cho Visualizer
        itemVisualizer.SetupLayoutInfo(info, totalCapacity);
        itemStorage.SetMaxAmount(totalCapacity);
        itemStorage.SetItemData(itemData);

        itemStorage.OnStorageItemAmountChanged += HandleAmountBelowHalf;
        Debug.Log($"Shelf {name}'s capacity: {totalCapacity} - item storage: {itemStorage.MaxItems}");
    }

    protected void OnDisable()
    {
        itemStorage.OnStorageItemAmountChanged -= HandleAmountBelowHalf;
    }

    private void HandleAmountBelowHalf(int current, int max)
    {
        if (itemStorage.NeedsReFill)
        {
            OnShelfNeedRefill?.Invoke(this);
        }
    }

    // Khi ai đó actor muốn lấy đồ từ kệ với một số lượng amount nào đó 
    public bool TryTake(IActor actor, int amount)
    {
        if (rule != null && !rule.CanTake(actor)) { return false; }

        if (itemStorage.IsEmpty) { return false; }

        List<ItemStack> takenItems = DetachSpecificItem(itemData, amount);
        return takenItems != null && takenItems.Count > 0;
    }

    
    // Nếu một ai đó actor muốn refill cái kệ này, refill một số lượng nào đó 
    public bool TryRefill(IActor actor, int amount)
    {
        // Kiểm tra luật xem cái actor đó có phù hợp để refill kệ không? 
        if(rule != null && !rule.CanRefill(actor)) { return false; }
        // Nếu kệ đã đầy thì không cần refill thêm làm gì
        if(itemStorage.IsFull) { return false; }

        return true;
    }

    public List<ItemStack> DetachSpecificItem(ItemData targetItemData, int amount)
    {
        // 1. Logic: lấy index và ItemStack từ SlotReservationSystem
        List<ItemStack> detachedReservedItems = slotReservationSystem.DetachSpecificType(targetItemData, amount);
        if (detachedReservedItems.Count == 0) return detachedReservedItems;

        // 2. Trừ số lượng thật trong kho dữ liệu
        itemStorage.Remove(amount);

        // 3. Visual: tách đúng những item mà logic đã xác định
        //    Tìm index của chúng trong visualSlot rồi tách
        List<ItemStack> visualItem = 
            itemVisualizer.DetachItemVisual(targetItemData, detachedReservedItems.Count);

        return (visualItem.Count > 0) ? visualItem : detachedReservedItems;
    }

    public bool TryReserveSlot(ItemData targetItemData, int amount, out List<int> reservedSlotIndices)
    {
        reservedSlotIndices = new List<int>();
        // Nếu kệ đã quy định loại hàng (Mâm nào thức nấy), mà hàng đem đến lại sai loại
        // -> Từ chối!
        if (itemData != null && targetItemData != itemData) { return false; }

        // Sau đó duyệt qua số lượng cần đặt chỗ 
        for (int i = 0; i < amount; i++)
        {
            if (slotReservationSystem.ReserveSlotOfSystem(out int index))
            {
                reservedSlotIndices.Add(index);
            }
            else break;
        }
        return reservedSlotIndices.Count > 0;
    }

    public void CommitItem(int index, ItemStack item)
    {
        // 1. Cập nhật dữ liệu
        slotReservationSystem.CommitOfSystem(index, item);  // Biến null thành item thật

        itemStorage.Add(1); // Cập nhật số lượng data thật
        // 2. Cập nhật hình ảnh (Chỗ này nè!)
        itemVisualizer.AddItemVisualAtSlot(index, item); // Cập nhật visual
    }

    public BaseFlyDestination GetFlyDestination(int slotIndex, ItemData itemData)
    {
        // Visualizer chỉ đơn thuần nhận index và xuất ra tọa độ bay
        if (itemVisualizer.TryCalculateDestination(slotIndex, out BaseFlyDestination destination))
        {
            return destination;
        }

        Debug.LogError($"Can't get fly destination for {this.gameObject.name}!");
        return null;
    }

    public void CancelReservation(List<int> reservedIndices)
    {
        slotReservationSystem.CancelReservation(reservedIndices);
    }

    //public bool CanReceiveValidItem(ItemData targetItemData)
    //{
    //    if (targetItemData != null && targetItemData != targetItemData) return false;
    //    return true;
    //}

    //public int GetRemainingSlotSpaceForASpecificItem(ItemData targetItem)
    //{
    //    if (targetItemData != null && targetItem != targetItemData) return 0;

    //    return slotReservationSystem.AvailableSlots;
    //}
}
