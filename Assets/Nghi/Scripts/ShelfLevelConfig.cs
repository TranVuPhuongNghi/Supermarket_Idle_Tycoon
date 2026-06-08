using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.Port;

[System.Serializable]
public class ShelfLevelConfig 
{
    [Header("Item")]
    public ItemData itemData;
    
    [Header("Layout")]
    public int capacity;
    public float spacingX = 0f;
    public float offsetY = 0f;

    [Header("Visual")]
    public float itemScale;

    [Header("Visual Parent Override")]
    public bool overridable;
    public Vector3 rootOverride;
}

//itemData → prefab + rotation + offset

//capacity → tầng đó chứa được bao nhiêu item
