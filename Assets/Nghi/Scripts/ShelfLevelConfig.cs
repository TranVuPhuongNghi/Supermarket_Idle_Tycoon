using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//  itemData ở đây là của TẦNG NÀY, không phải của cả kệ.
//  Shelf A tầng 1: Banana, tầng 2: Apple (2 config với 2 itemData khác nhau)
[System.Serializable]
public class ShelfLevelConfig 
{
    [Header("Item")]
    public ItemData itemData;    // ← Loại item của riêng tầng này

    [Header("Layout")]
    public int capacity;        // Số slot của tầng này
    public float spacingX = 0f; // Khoảng cách ngang giữa các item
    public float offsetY = 0f;  // Offset Y của tầng này so với root

    [Header("Visual")]
    public float itemScale;

    [Header("Visual Parent Override")]
    public bool overridable;
    public Vector3 rootOverride;
}

//itemData → prefab + rotation + offset

//capacity → tầng đó chứa được bao nhiêu item
