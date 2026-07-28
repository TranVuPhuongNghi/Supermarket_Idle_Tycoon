using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shelf : ShelfContainer
{
    // ShopShelf sẽ phải Override lại cái Virtual của class cha 
    protected override void Awake()
    {
        rule = new ShopShelfRule(); // Tiêm Rule vào 
        base.Awake();
    }

    protected override int GetCapacity()
    {
        return GetTotalCapacityFromInfoConfig();
    }
}
