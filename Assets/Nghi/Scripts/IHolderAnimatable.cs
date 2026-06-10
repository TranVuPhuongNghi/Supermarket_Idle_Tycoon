using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHolderAnimatable 
{
    event Action<bool> OnHoldingStateChanged;
    bool IsHoldingItems { get; }
}
