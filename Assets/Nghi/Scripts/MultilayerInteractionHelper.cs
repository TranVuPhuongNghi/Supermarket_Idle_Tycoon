using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
// Registry toàn cục lưu danh sách các ShopShelf đang hoạt động trong scene.
// Cho PlayerInteraction biết TRƯỚC được CHÍNH XÁC số lượng còn thiếu của từng loại hàng
public static class ShopShelfRegistry
{
    private static List<IShelf_Refill> registeredShelves = new List<IShelf_Refill>();

    public static bool HasRegisteredShelves => registeredShelves.Count > 0;

    public static void Register(IShelf_Refill shelf)
    {
        if(shelf!=null && !registeredShelves.Contains(shelf))

        registeredShelves.Add(shelf);
    }

    public static void Unregister(IShelf_Refill shelf)
    {
        registeredShelves.Remove(shelf);
    }

    // Trả về tập hợp các loại ItemData mà ÍT NHẤT 1 ShopShelf đã đăng ký còn chỗ trống để
    // nhận (tức đang thiếu loại đó). Nếu 1 loại đã đầy ở MỌI ShopShelf, nó sẽ KHÔNG có
    // trong tập hợp này nữa.
    public static Dictionary<ItemData, int> GetNeededAmountOfEachItemDataTypes()
    {
        Dictionary<ItemData, int> neededAmountOfEachItemDataTypes = new Dictionary<ItemData, int>();

        foreach(IShelf_Refill shelf in registeredShelves)
        {
            if (shelf == null) continue;

            HashSet<ItemData> acceptedItemData = shelf.GetAcceptedItemTypes();
            if (acceptedItemData == null) continue;

            foreach(var itemData in acceptedItemData)
            {
                // Mặt hàng itemData trên Shelf này có trống bao nhiêu Slot
                // Ví dụ Táo có 10 Slot, đã Occupied và Reserved 5 Slot -> Còn thiếu 5 Slot trống 
                int availableSlotCount = shelf.GetAvailableSlotCountForEachType(itemData);
                if (availableSlotCount <= 0) continue; // Không còn Slot trống thì skip 

                // Dùng TryGetValue để kiểm tra xem ItemData này đã từng ghi nhận báo thiếu hàng chưa 
                // Nếu đã từng có kệ báo thiếu loại ItemData với số lượng existingLackAmount rồi 
                neededAmountOfEachItemDataTypes[itemData] = 
                    neededAmountOfEachItemDataTypes.TryGetValue(itemData, out int existingLackAmount) ? 
                    // Cộng dồn số lượng thiếu mới phát hiện vào số lượng Slot cũ 
                    existingLackAmount + availableSlotCount : 
                    // Nếu là lần đầu tiên phát hiện thiếu số lượng itemData 
                    // thì giữ nguyên số Slot trống đang có 
                    availableSlotCount;
            }
        }
        return neededAmountOfEachItemDataTypes;
    }
}

public static class MultilayerInteractionHelper
{
    // Gom TẤT CẢ tầng (có cấu hình item hợp lệ) của TẤT CẢ kệ truyền vào thành 1 danh sách
    // Lane phẳng duy nhất. VD: kệ A 4 tầng + kệ B 3 tầng → 7 Lane.
    public static List<TakeLane> BuildLanes(IEnumerable<ShelfContainer> shelves, 
        Dictionary<ItemData, int> neededAmountOfItemData = null)
    {
        List<TakeLane> lanes = new List<TakeLane>();
        if (shelves == null) return lanes;
        // Duyệt qua từng shelf trong list các ShelfContainer 
        foreach (ShelfContainer shelf in shelves)
        {
            if (shelf == null || shelf.Info == null) continue;
            if (shelf is not IItemProvider provider) continue;
            // Duyệt qua từng config của tầng trong List các config thuộc từng tầng của 1 Shelf  
            foreach (ShelfLevelConfig layer in shelf.Info.configOfEachLevelList)
            {
                if (layer.itemData == null) continue;
                if (neededAmountOfItemData != null && 
                    // Nếu kệ không có chứa ItemData nào giống ItemData của tầng config này  
                    // Tức là kệ không chứa loại ItemData này thì skip 
                    !neededAmountOfItemData.ContainsKey(layer.itemData)) continue;

                lanes.Add(new TakeLane(provider, layer.itemData));
            }
        }
        return lanes;
    }
}

public class TakeLane
{
    public IItemProvider Provider { get; }
    public ItemData ItemData { get; }

    public TakeLane(IItemProvider provider, ItemData itemData)
    {
        Provider = provider;
        ItemData = itemData;
    }
}
