using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Shelf Data")]
public class ShelfData : ScriptableObject
{
    public BuildingType buildingType;
    [Header("Shop")]
    public GameObject shelfPrefab;
    [Header("Warehouse")]
    public GameObject warehouseShelfPrefab;
}
