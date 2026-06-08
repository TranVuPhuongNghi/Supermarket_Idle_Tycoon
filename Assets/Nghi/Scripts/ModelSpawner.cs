using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelSpawner : MonoBehaviour
{
    //[SerializeField] private GameObject prefabToSpawn;
    //[SerializeField] private Transform spawnPoint;
    [SerializeField] private WarehouseManager warehouseManager;

    [Header("Custom Rotation")]
    [SerializeField] private Vector3 spawnRotation;

    // Hàm này để sinh prefab dựa trên ShelfData và ItemData tại vị trí spawnPoint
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

        // Rotation cuối cùng sau khi áp dụng custom rotation
        // Quaternion.Euler là chuyển từ Vector3 (góc xoay theo độ) sang Quaternion
        // Quaternion là dạng biểu diễn xoay trong không gian 3D
        // Nói chung Quaternion.Euler là để tạo góc xoay từ Vector3
        Quaternion finalRotation = Quaternion.Euler(spawnRotation);

        // Sinh đối tượng từ prefab kệ ShopShelf tại vị trí spawnPoint với rotation đã tính
        // Mỗi kệ Spawn ra sẽ được lưu vào biến spawnedObj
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
