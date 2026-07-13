using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Shelf Info Data")]
[System.Serializable]
public class ShelfInfoData : ScriptableObject
{
    public int shelfLevel => configOfEachLevelList.Count;        // SỐ HÀNG KỆ (Y)

    [Header("Shelf Layout")]
    public float layerSpacingY;   // Khoảng cách GIỮA CÁC TẦNG

    [Header("Shelf Layers")]
    public List<ShelfLevelConfig> configOfEachLevelList = new List<ShelfLevelConfig>();

    public int TotalCapacity
    {
        get
        {
            int total = 0;
            foreach(var config in configOfEachLevelList)
            {
                total += config.capacity;
            }
            return total;
        }
    }
}
