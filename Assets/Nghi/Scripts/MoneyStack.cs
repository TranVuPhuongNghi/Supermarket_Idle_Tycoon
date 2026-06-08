using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyStack : FlyingObject
{
    [Header("Money Settings")]
    [SerializeField] private int valuePerStack = 10;
    //[SerializeField] private float heightFromHead = 0.5f;

    public int ValuePerStack => valuePerStack;

    public void FlyToDestination(BaseFlyDestination destination, IFlyArrivalHandler arrivalHandler)
    {
        base.FlyTo(destination, arrivalHandler);
    }

    protected override void HandleCleanUp()
    {
        Destroy(gameObject);
    }
}
