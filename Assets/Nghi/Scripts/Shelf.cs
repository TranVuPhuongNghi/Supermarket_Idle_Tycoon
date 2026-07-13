using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shelf : ShelfContainer
{
    // ShopShelf sẽ phải Override lại cái Virtual của class cha 
    protected override void Awake()
    {
        rule = new ShopShelfRule();
        base.Awake();

        ShopShelfRegistry.Register(this);
    }

    private void OnDestroy()
    {
        ShopShelfRegistry.Unregister(this);
    }

    protected override int GetCapacity()
    {
        return GetTotalCapacityFromInfoConfig();
    }
}
