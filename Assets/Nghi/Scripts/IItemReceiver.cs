using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemReceiver : IItemContainer, IItemTransferTarget
{
    bool TryRefill(IActor actor, int amount);

    bool TryReserveSlot(ItemData itemData, int amount, out List<int> reservedSlotIndices);
    
    void CommitItem(int index, ItemStack item);
}

public interface IItemTransferTarget
{
    BaseFlyDestination GetFlyDestination(int slotIndex, ItemData itemData);
}