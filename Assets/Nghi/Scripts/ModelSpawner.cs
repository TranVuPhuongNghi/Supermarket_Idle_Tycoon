using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelSpawner : MonoBehaviour
{
    [SerializeField] private WarehouseManager warehouseManager;

    [Header("Custom Rotation")]
    [SerializeField] private Vector3 spawnRotation;

    public void SpawnPrefab(ShelfData shelfData, ItemData itemData, Transform spawnPoint)
    {
        if (shelfData == null)
        {
            Debug.LogWarning("ShelfData is null.");
            return;
        }

        if (itemData == null)
        {
            Debug.LogWarning("ItemData is null.");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("Spawn point is null.");
            return;
        }

        Quaternion finalRotation = Quaternion.Euler(spawnRotation);

        GameObject spawnedObj = Instantiate(
            shelfData.shelfPrefab, 
            spawnPoint.position, 
            finalRotation);

        Debug.Log($"Spawned {shelfData.shelfPrefab.name} at {spawnPoint.position}!");

        // Kiểm tra trong kệ vừa sinh ra có component Building không
        // Building là để xác định loại kệ, xem nó có phải kệ Shelf không hay nó là Cashier
        Building building = spawnedObj.GetComponent<Building>();

        if (building!=null && building.ShelfData.buildingType == BuildingType.Shelf)
        {
            // Nếu đúng là kệ Shelf thì gọi hàm SpawnWarehouseShelf từ WarehouseManager
            warehouseManager.SpawnWarehouseShelf(
                building.ShelfData.warehouseShelfPrefab, 
                itemData
                );
        }

        BouncingModel bouncingModel = spawnedObj.GetComponent<BouncingModel>();
        if (bouncingModel != null)
        {
            bouncingModel.HandleBounce();
        }
    }
}
