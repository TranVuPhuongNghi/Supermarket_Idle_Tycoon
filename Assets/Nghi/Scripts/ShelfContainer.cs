using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
// ItemData của từng layer lấy từ ShelfInfoData.configOfEachLevelList[i].itemData
// ItemData property (interface) trả về null → shelf này nhận nhiều loại
public abstract class ShelfContainer : MonoBehaviour, IShelfSetUp, IShelf_Refill
{
    [Header("Components")]
    // ItemStorage vẫn dùng nhưng chỉ track TỔNG SỐ LƯỢNG để trigger NeedRefill event
    // ItemStorage cũ chỉ track 1 loại → giờ dùng Dictionary<ItemData, int> 
    // để track từng loại riêng, tổng hợp lại cho IsFull/IsEmpty/NeedRefill
    [SerializeField] protected ItemStorage itemStorage;
    [SerializeField] protected ItemVisualizer itemVisualizer;

    [Header("Data Settings")]
    [SerializeField] protected ShelfInfoData info;
    protected ItemData itemData;

    [SerializeField] private ShelfRole role;
    public ShelfRole Role => role;

    protected IShelfRule rule;
    protected SlotReservationSystem slotReservationSystem; // Chi tiết từng loại track = SlotReservationSystem

    // Array which contains index of slots belong to a layer
    // Layer 1 (Apple) have slot from 0 -> 4, Layer 2 (Orange) have slot 5 -> 9
    private struct LayerSlotRange 
    {
        public int StartIndex;
        public int EndIndex;
        public ItemData ItemData;

        public bool Contain(int slotIndex) => slotIndex >= StartIndex && slotIndex <= EndIndex;
    }

    // Help item of each types fly into correct slot, not invade other slots.
    private LayerSlotRange[] layerSlotRangeArray; 

    public ItemStorage ItemStorage => itemStorage;
    public ItemVisualizer ItemVisualizer => itemVisualizer;

    // Multi-item shelf → trả về null (không giới hạn 1 loại).
    public ItemData ItemData => itemData;

    public ShelfInfoData Info => info;

    public bool IsEmpty => itemStorage.IsEmpty;
    // IsFull = storage đầy HOẶC không còn slot Empty nào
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
        if (info == null) return 0;
        int totalCapacity = 0;

        foreach (var c in info.configOfEachLevelList)
        {
            totalCapacity += c.capacity;
        }
        return totalCapacity;
    }

    public void SetShelfLayoutInfo(ShelfInfoData _info)
    {
        if (_info == null)
        {
            Debug.LogError($"❌ ShelfLayoutData is NULL on {gameObject.name}");
            return;
        }

        info = _info;
        int capacity = GetTotalCapacityFromInfoConfig();
        itemVisualizer.SetupLayoutInfo(info, capacity);
        BuildLayerRangeCache();
        itemStorage.SetMaxAmount(capacity);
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

        // Xây cache layer range từ info hiện tại
        BuildLayerRangeCache();

        itemStorage.OnStorageItemAmountChanged += HandleAmountBelowHalf;
        Debug.Log($"Shelf {name}'s capacity: {totalCapacity} - item storage: {itemStorage.MaxItems}");

        ShelfRegistry.Register(this);
    }

    protected void OnDisable()
    {
        itemStorage.OnStorageItemAmountChanged -= HandleAmountBelowHalf;

        ShelfRegistry.Unregister(this);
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

    public bool CanActorTake(IActor actor)
    {
        if (rule == null) return false;
        return rule.CanTake(actor);
    }

    public bool CanActorRefill(IActor actor)
    {
        if(rule == null) return false;
        return rule.CanRefill(actor);
    }

    // Tách item theo đúng loại, tìm đúng layer range để detach.
    // Đảm bảo không bao giờ lấy nhầm Apple từ layer Banana.
    public List<ItemStack> DetachSpecificItem(ItemData targetItemData, int amount)
    {
        if (targetItemData == null) return new List<ItemStack>();

        LayerSlotRange? matchedRange = FindRangeForItem(targetItemData);

        if (matchedRange == null)
        {
            Debug.LogWarning($"[ShelfContainer] {gameObject.name} không tìm được layer cho {targetItemData.itemName}!");
            return new List<ItemStack>();
        }

        var range = matchedRange.Value;

        // 1. Logic: detach trong đúng range của layer đó
        List<ItemStack> detachedReservedItems =
            slotReservationSystem.DetachSpecificItemInRange(targetItemData, amount, range.StartIndex, range.EndIndex);
        
        if (detachedReservedItems.Count == 0) return detachedReservedItems;

        // 2. Trừ số lượng thật trong kho dữ liệu
        itemStorage.Remove(detachedReservedItems.Count);

        // 3. Visual: tách đúng những item mà logic đã xác định
        //    Tìm index của chúng trong visualSlot rồi tách
        List<ItemStack> visualItem = 
            itemVisualizer.DetachItemVisual(targetItemData, detachedReservedItems.Count);

        return (visualItem.Count > 0) ? visualItem : detachedReservedItems;
    }

    // Đặt chỗ slot cho đúng layer chứa itemData.
    // VD: Reserve slot cho Apple → tìm layer nào có itemData = Apple
    // → reserve trong range đó.
    public bool TryReserveSlot(ItemData targetItemData, int amount, out List<int> reservedSlotIndices)
    {
        reservedSlotIndices = new List<int>();
        
        if(targetItemData == null || layerSlotRangeArray == null) return false;
        // Tìm layer phù hợp với loại item này
        LayerSlotRange? matchedLayer = FindRangeForItem(targetItemData);

        if (matchedLayer == null)
        {
            Debug.LogWarning($"[ShelfContainer] {gameObject.name} không có layer nào chứa {targetItemData.itemName}!");
            return false;
        }

        var range = matchedLayer.Value; // Lấy Range matched

        // Sau đó duyệt qua số lượng cần đặt chỗ 
        for (int i = 0; i < amount; i++)
        {
            if (slotReservationSystem.ReserveSlotInRange
                (range.StartIndex, range.EndIndex, out int index))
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

    // Trả về true nếu ít nhất 1 layer trong shelf này chứa itemData đó
    // VÀ layer đó còn chỗ trống.
    public bool AcceptItemTypeOrNot(ItemData itemData)
    {
        if (itemData == null) return false;
        if(layerSlotRangeArray == null) return false;

        foreach(var range in layerSlotRangeArray)
        {
            if (range.ItemData == itemData && 
                slotReservationSystem.HasAvailableSlotInRange
                (range.StartIndex, range.EndIndex))
            {
                return true;
            }
        }return false;
    }

    // Trả về tất cả loại item data shelf này có thể chứa
    // (từ config của các layer).
    public HashSet<ItemData> GetAcceptedItemTypes()
    {
        if(info == null) return new HashSet<ItemData>();

        return new HashSet<ItemData>(
            info.configOfEachLevelList
            .Where(c => c.itemData != null)
            .Select(c => c.itemData)
            );
    }

    public int GetAvailableSlotCountForEachType(ItemData itemData)
    {
        if(itemData == null || layerSlotRangeArray == null) return 0;

        int total = 0;
        foreach(var range in layerSlotRangeArray)
        {
            if(range.ItemData == itemData) // Nếu như ItemData thuộc Range của từng layer khớp 
            {
                total += slotReservationSystem.
                    CountAvailableSlotInRange(range.StartIndex, range.EndIndex);
            }
        }
        return total;
    }

    // Tính và cache [startIndex, endIndex) cho từng layer.
    // Gọi lại mỗi khi ShelfInfoData thay đổi.
    private void BuildLayerRangeCache()
    {
        if (info == null)
        {
            layerSlotRangeArray = Array.Empty<LayerSlotRange>();
            return;
        }

        layerSlotRangeArray = new LayerSlotRange
            [info.configOfEachLevelList.Count];

        int collected = 0;
        // Duyệt qua số lượng các config hàng kệ 
        for(int i = 0; i < info.configOfEachLevelList.Count; i++)
        {
            var config = info.configOfEachLevelList[i]; // Lấy config
            // Khởi tạo giá trị của Slot thứ i 
            layerSlotRangeArray[i] = new LayerSlotRange
            {
                StartIndex = collected, 
                EndIndex = collected + config.capacity,
                ItemData = config.itemData
            };
            collected += config.capacity; // Cộng dồn capacity của tầng
        }
    }

    // Tìm LayerSlotRange đầu tiên có ItemData khớp với targetItemData.
    // Trả về null nếu không có layer nào phù hợp.
    private LayerSlotRange? FindRangeForItem(ItemData targetItemData)
    {
        if(layerSlotRangeArray==null) return null;

        foreach(var range in layerSlotRangeArray)
        {
            if (range.ItemData == targetItemData)
            {
                return range;
            }
        }return null;
    }

    public bool HasItem(ItemData targetItemData)
    {
        // Check rỗng để khỏi dính NullReferenceException ngu người
        if (targetItemData == null || layerSlotRangeArray == null) return false;

        // Bới móc xem cái món hàng này nó nằm ở cái tầng (layer) nào của kệ
        LayerSlotRange? matchedRange = FindRangeForItem(targetItemData);

        // Nếu nó trả về null, tức là kệ này còn chả thiết kế để bán món này. Lấy đâu ra mà có?
        if (matchedRange == null)
        {
            return false;
        }

        var range = matchedRange.Value;

        // Tổng số vị trí slot quy định cho riêng cái layer này (Ví dụ: Từ slot 0 đến 4 -> 5 slots)
        // Chú ý: Ở vòng lặp của cưng, EndIndex là exclusive (cộng dồn capacity) 
        // Nên tổng slot = EndIndex - StartIndex.
        int totalSlotsInLayer = range.EndIndex - range.StartIndex;

        // Lấy số vị trí còn trống (đang gọi cái hàm cưng viết sẵn đó)
        int availableSlots = slotReservationSystem.CountAvailableSlotInRange(range.StartIndex, range.EndIndex);

        // Lấy tổng trừ trống ra cái đang chứa. 
        // Nếu lớn hơn 0 tức là ít nhất đang có 1 món hàng nằm trên layer đó!
        int currentlyOccupied = totalSlotsInLayer - availableSlots;

        return currentlyOccupied > 0;
    }

    public int GetTotalItemCountOf(ItemData itemData)
    {
        return slotReservationSystem.GetTotalItemCountOf(itemData);
    }
}
