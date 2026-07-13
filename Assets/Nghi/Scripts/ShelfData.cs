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
    [Header("Layout & Items Info")]
    public Vector3 shelfRotation;           // Xoay kệ hướng nào là do Kệ quyết định
    public ShelfInfoData shelfInfoData;     // Các tầng và item nằm trong từng tầng
} 
