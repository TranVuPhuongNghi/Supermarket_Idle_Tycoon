using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ShopShelfRegistry
{
    private static List<IShelf_Refill> registedShelves = new List<IShelf_Refill>();

    public static bool HasRegistedShelves => registedShelves.Count > 0;

    public static void Register(IShelf_Refill shelf)
    {
        if(shelf!=null && !registedShelves.Contains(shelf))

        registedShelves.Add(shelf);
    }

    public static void Unregister(IShelf_Refill shelf)
    {
        registedShelves.Remove(shelf);
    }

    // Trả về tập hợp các loại ItemData mà ÍT NHẤT 1 ShopShelf đã đăng ký còn chỗ trống để
    // nhận (tức đang thiếu loại đó). Nếu 1 loại đã đầy ở MỌI ShopShelf, nó sẽ KHÔNG có
    // trong tập hợp này nữa.
    public static HashSet<ItemData> GetNeededItemDataTypes()
    {
        HashSet<ItemData> neededItemDataTypes = new HashSet<ItemData>();

        foreach(IShelf_Refill shelf in registedShelves)
        {
            if (shelf == null) continue;

            HashSet<ItemData> acceptedItemData = shelf.GetAcceptedItemTypes();
            if (acceptedItemData == null) continue;

            foreach(var itemData in acceptedItemData)
            {
                if (shelf.AcceptItemTypeOrNot(itemData))
                neededItemDataTypes.Add(itemData);
            }
        }
        return neededItemDataTypes;
    }

}

public class MultilayerInteractionHelper
{
    // Gom TẤT CẢ tầng (có cấu hình item hợp lệ) của TẤT CẢ kệ truyền vào thành 1 danh sách
    // Lane phẳng duy nhất. VD: kệ A 4 tầng + kệ B 3 tầng → 7 Lane.
    public static List<TakeLane> BuildLanes(IEnumerable<ShelfContainer> shelves, 
        HashSet<ItemData> acceptedItemData = null)
    {
        List<TakeLane> lanes = new List<TakeLane>();
        if (shelves == null) return lanes;

        foreach (ShelfContainer shelf in shelves)
        {
            if (shelf == null || shelf.Info == null) continue;
            if (shelf is not IItemProvider provider) continue;

            foreach (ShelfLevelConfig layer in shelf.Info.configOfEachLevelList)
            {
                if (acceptedItemData != null && !acceptedItemData.Contains(layer.itemData)) continue;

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
