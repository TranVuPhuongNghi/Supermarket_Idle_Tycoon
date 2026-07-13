using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelSpawner : MonoBehaviour
{
    [SerializeField] private WarehouseManager warehouseManager;

    [Header("Custom Rotation")]
    [SerializeField] private Vector3 spawnRotation;

    public void SpawnPrefab(ShelfData shelfData, Transform spawnPoint)
    {
        if (shelfData == null || shelfData.shelfPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("[ModelSpawner] Lỗi Data! ShelfData, Prefab hoặc SpawnPoint bị null.");
            return;
        }

        Quaternion finalRotation = Quaternion.Euler(spawnRotation);

        GameObject spawnedObj = Instantiate(
            shelfData.shelfPrefab, 
            spawnPoint.position, 
            finalRotation);

        if (spawnedObj.TryGetComponent(out IShelf_Refill shopShelf))
        {
            shopShelf.SetShelfLayoutInfo(shelfData.shelfInfoData);

            shopShelf.ApplyRotation(shelfData.shelfRotation);
        }

        Debug.Log($"Spawned {shelfData.shelfPrefab.name} at {spawnPoint.position}!");

        // Kiểm tra trong kệ vừa sinh ra có component Building không
        // Building là để xác định loại kệ, xem nó có phải kệ Shelf không hay nó là Cashier

        if (spawnedObj.TryGetComponent(out Building building)
            && building.ShelfData.buildingType == BuildingType.Shelf
            && warehouseManager != null
            && building.ShelfData != null)
        {
            // Nếu đúng là kệ Shelf thì gọi hàm HandleSpawnWarehouseShelf từ WarehouseManager
            warehouseManager.HandleSpawnWarehouseShelf(building.ShelfData);
        }
        else
        {
            Debug.LogWarning("[ModelSpawner] Spawner thiếu WarehouseManager!");
        }

        if (spawnedObj.TryGetComponent(out BouncingModel bouncingModel))
        {
            bouncingModel.HandleBounce();
        }
    }
}
