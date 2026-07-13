using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemReceiver : IItemContainer, IItemTransferTarget
{
    bool TryRefill(IActor actor, int amount);
    // Đặt chỗ slot cho một loại item cụ thể.
    // Multi-item shelf cần biết loại nào để đặt chỗ đúng layer.

    bool TryReserveSlot(ItemData itemData, int amount, out List<int> reservedSlotIndices);
    
    void CommitItem(int index, ItemStack item);

    void CancelReservation(List<int> reservedIndices);
}

public interface IItemTransferTarget
{
    BaseFlyDestination GetFlyDestination(int slotIndex, ItemData itemData);
}