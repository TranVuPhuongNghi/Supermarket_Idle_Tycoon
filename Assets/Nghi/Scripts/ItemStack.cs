using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemStack : FlyingObject
{
    [SerializeField] private ItemData itemData;

    public ItemData ItemData => itemData;

    public void FlyToDestination(BaseFlyDestination destination, IFlyArrivalHandler arrivalHandler)
    {
        // Gọi hàm bay của lớp cha FlyingObject
        base.FlyTo(destination, arrivalHandler);
    }

    protected override void HandleCleanUp()
    {

    }
}


