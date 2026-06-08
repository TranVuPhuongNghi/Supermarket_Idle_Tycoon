using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopShelfRule : IShelfRule
{
    public bool CanTake(IActor actor)
    {
        return actor.ActorType == ActorType.Customer;
    }

    public bool CanRefill(IActor actor)
    {
        return actor.ActorType == ActorType.Player ||
            actor.ActorType == ActorType.ShopStaff;
    }
}
