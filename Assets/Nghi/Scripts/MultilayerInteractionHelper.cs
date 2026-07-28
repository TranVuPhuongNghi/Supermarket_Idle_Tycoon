using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MultilayerInteractionHelper
{
    public static List<TakeLane> BuildLanes(IEnumerable<ShelfContainer> shelves,
        Dictionary<ItemData, int> neededAmountOfItemData = null)
    {
        List<TakeLane> lanes = new List<TakeLane>();
        if (shelves == null) return lanes;

        foreach (ShelfContainer shelf in shelves)
        {
            if (shelf == null || shelf.Info == null) continue;
            if (shelf is not IItemProvider provider) continue;

            foreach (ShelfLevelConfig layer in shelf.Info.configOfEachLevelList)
            {
                if (layer.itemData == null) continue;
                if (neededAmountOfItemData != null &&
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
