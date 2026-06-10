using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarehouseShelf : ShelfContainer
{
    public bool isEmpty => itemStorage.IsEmpty;

    protected override void Awake()
    {
        rule = new WarehouseShelfRule();
        base.Awake();
    }

    protected override int GetCapacity()
    {
        return GetTotalCapacityFromInfoConfig();
    }
}
