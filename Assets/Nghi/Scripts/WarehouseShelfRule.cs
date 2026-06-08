using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarehouseShelfRule : IShelfRule
{
    // Trong WarehouseShelf, chỉ có Player và ShopShelf AI mới lấy ItemStack được 
    public bool CanTake(IActor actor)
    {
        return actor.ActorType == ActorType.Player ||
            actor.ActorType == ActorType.ShopStaff;
    }

    // Trong WarehouseShelf, chỉ có WarehouseStaff mới Refill theo Paths được 
    public bool CanRefill(IActor actor)
    {
        return actor.ActorType == ActorType.WarehouseStaff;
    }
}
