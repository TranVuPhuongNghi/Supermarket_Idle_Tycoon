using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemProvider : IItemContainer
{
    bool TryTake(IActor actor, int amount);

    List<ItemStack> DetachSpecificItem(ItemData itemData, int amount);
}


