//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ItemStackHandler : IFlyArrivalHandler
//{
//    private PlayerItemHolder holder;
//    //private int slotIndex;
//    private GlobalStructs slot;

//    public ItemStackHandler(PlayerItemHolder _holder, GlobalStructs _slot)
//    {
//        this.holder = _holder;
//        this.slot = _slot;
//    }

//    public void OnArrived(FlyingObject obj)
//    {
//        var itemStack = obj.GetComponent<ItemStack>();

//        if (itemStack == null)
//        {
//            Debug.LogError("Flying object không có ItemStack");
//            return;
//        }

//        slot.ApplyToTransform(itemStack.transform);

//        holder.OnItemArrived(itemStack, slot.index);
//    }
//}
