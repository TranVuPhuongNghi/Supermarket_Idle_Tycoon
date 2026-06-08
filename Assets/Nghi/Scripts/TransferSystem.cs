using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

// TransferSystem là "Nhà xe" — biết hàng từ đâu, đến đâu, giao kiểu nào
// Nó tạo callback phù hợp và ném vào ItemArrivalHandler
public class TransferSystem : MonoBehaviour
{
    public bool TransferItems(IItemProvider provider, IItemReceiver receiver, IActor actor, int amount)
    {
        if(provider == null || receiver == null) return false;  

        // 1. Kiểm tra "môn đăng hộ đối" (Đúng loại hàng không?)
        if (receiver.ItemData != null && provider.ItemData != null &&
            provider.ItemData != receiver.ItemData)
        {
            Debug.Log("Cá không thể để ở quầy Thịt nha cưng!");
            return false;
        }
        // 2. Hỏi bên nhận: "Mày còn chỗ không?"
        if (receiver.IsFull)
        {
            Debug.Log("Quầy/Tay đã đầy, không thể nhận thêm hàng!");
            return false;
        }

        // Phía Receiver đồng ý cho nạp hàng,
        // lúc này mới chính thức qua Provider rút hàng ra!
        if (!receiver.TryRefill(actor, amount)) return false;

        // Đặt chỗ ở Receiver và cho cất cánh
        if (!receiver.TryReserveSlot(receiver.ItemData, amount, out List<int> reservedSlotIndices))
        return false;

        // Tách hàng thật từ kho của Provider ra sau khi đã đảm bảo đầu nhận ok
        List<ItemStack> itemToFly = provider.DetachSpecificItem(provider.ItemData, amount);

        if (itemToFly == null || itemToFly.Count <= 0)
        {
            if (receiver is ShelfContainer shelfContainer)
                shelfContainer.CancelReservation(reservedSlotIndices);

            Debug.LogWarning("[TransferSystem] Provider không có hàng để giao!");
            return false;
        }

        int actualCount = Mathf.Min(itemToFly.Count, reservedSlotIndices.Count);

        for (int i = 0; i < actualCount; i++)
        {
            int capturedSlotIndex = reservedSlotIndices[i];

            ItemStack capturedItemStack = itemToFly[i];

            IItemReceiver capturedReceiver = receiver;

            BaseFlyDestination destination = receiver.GetFlyDestination
                (capturedSlotIndex, capturedItemStack.ItemData);

            if(destination == null)
            {
                Debug.LogError($"[TransferSystem] Không lấy được destination cho slot {capturedSlotIndex}!");
                continue;
            }

            Action<FlyingObject> onArrived = arrivedObj =>
            {
                if (arrivedObj is ItemStack arrivedItemStack)
                {
                    capturedReceiver.CommitItem(capturedSlotIndex, capturedItemStack);
                }
            };

            IFlyArrivalHandler handler = new ItemArrivalHandler<ItemStack>(destination, onArrived);

            capturedItemStack.FlyTo(destination, handler);
        }
        return true;
    }
}


