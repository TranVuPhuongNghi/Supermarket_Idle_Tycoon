using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SpawnerMode
{
    Sequence,       
    AllAtOnce,     
    ManualOnly
}

[Serializable]
public class ModelConfig
{
    [SerializeField] public int moneyRequired;
    [SerializeField] public ShelfData shelfDataOverride;
    [SerializeField] public GameObject customizePrefab;
}

static class GridHelper
{
    public static Vector3 GetGridWorldPosition(int index, int cols, float spacingX, float spacingZ, 
        Transform originalTransform)
    {
        // Hàng = Index tổng chia lấy nguyên cho Số Cột
        int r = index / cols;
        // Cột = Index tổng chia lấy dư cho Số Cột
        int c = index % cols;
        // Top-Left origin: X tăng dần sang phải (Cột), Z giảm dần xuống dưới (Hàng)
        // trừ Z đi để nó mở rộng dần về phía dưới so với hướng nhìn chuẩn
        Vector3 localPos = new Vector3(c * spacingX, 0, -r * spacingZ);
        // Dịch ra World Space dựa theo Transform gốc
        return originalTransform.transform.TransformPoint(localPos);
    }

    public static void OnDrawGizmos(int rows, int cols, float spacingX, float spacingZ,
        Transform originalTransform)
    {
        if (rows <= 0 || cols <= 0) return;

        Gizmos.color = new Color(0f, 1f, 1f, 0.5f);
        // VẼ GIZMOS THEO GÓC XOAY CỦA GAMEOBJECT PARENT CHỨA NÓ
        Gizmos.matrix = originalTransform.localToWorldMatrix;
        // Vòng lặp hàng trước, vòng lặp cột sau. Vì tính theo hàng, ở hàng đầu tiên spawn cột đầu tiên
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // Vì Gizmos.matrix đã lo phần World Space, ta chỉ việc đưa cái tọa độ gốc (tựa như hàm Spawn)
                Vector3 localPos = new Vector3(c * spacingX, 0, -r * spacingZ);
                // Trọng tâm vẽ tại localPos, kích thước vẽ của mỗi Cube 
                Gizmos.DrawWireCube(localPos, new Vector3(1.5f, 0.1f, 1.5f));
            }
        }
    }
}

public class GridSpawner : MonoBehaviour
{
    [SerializeField] private int rows;
    [SerializeField] private int cols;
    [SerializeField] private float spacingX;
    [SerializeField] private float spacingZ;

    [SerializeField] private GameObject defaultPrefabToSpawn;
    [SerializeField] private SpawnerMode spawnMode = SpawnerMode.Sequence;

    [SerializeField] private List<ModelConfig> modelConfigList = new List<ModelConfig>();
    [SerializeField] private ModelSpawner modelSpawner;

    private int currentIndex;
    public int MaxCapacity => rows * cols;

    public Vector3 GetGridPosition(int index)
    {
        return GridHelper.GetGridWorldPosition(index, cols, spacingX, spacingZ, transform);
    }
    private void Start()
    {
        if (spawnMode != SpawnerMode.ManualOnly && defaultPrefabToSpawn == null)
        {
            Debug.LogError($"[GridSpawner] Spawner {gameObject.name} đang thiếu Prefab");
            return;
        }

        currentIndex = 0;

        if (spawnMode == SpawnerMode.Sequence)
        {
            SpawnSequence();
        }
        else if (spawnMode == SpawnerMode.AllAtOnce) { SpawnAllAtOnce(); }
    }

    private void SpawnSequence()
    {
        // Nếu biến đếm vượt quá tổng số ô của Grid thì dừng lại
        if (currentIndex >= MaxCapacity)
        {
            Debug.Log("[GridSpawner] Đã mở rộng xong toàn bộ Grid khu vực này!");
            return; 
        }

        GameObject spawnObj = SpawnAtPosition(currentIndex);
        // Spawn xong gọi cho chạy tiếp hàng khác 
        if (spawnObj != null && spawnObj.TryGetComponent(out SuckingMoneyZone zone))
        {
            ModelConfig currentModelData = null;
            // Nếu vẫn đang còn Model để Spawn ra tức chưa Spawn hết Model 
            if (currentIndex < modelConfigList.Count)
            {
                currentModelData = modelConfigList[currentIndex]; // Gán Data vào Data thứ index trong L
            }
            else
            {
                Debug.LogWarning($"[GridSpawner] Thiếu Data cho ô thứ {currentIndex}!");
            }
            // Tiêm Data đó vào Zone 
            zone.SetupZone(currentModelData, modelSpawner, OnPreviousCompleted);
        }
        else
        {
            OnPreviousCompleted();
        }
    }

    private void SpawnAllAtOnce()
    {
        for(int i = 0; i < MaxCapacity; i++)
        {
            SpawnAtPosition(i);
        }
    }

    private GameObject SpawnAtPosition(int index)
    {
        // Tính toán lại index cục bộ để check Custom Prefab
        //int targetIndex = r * cols + c;

        GameObject prefabToUse = defaultPrefabToSpawn;
        // Nếu chưa Spawn hết Model và có customPrefab thì dùng, không thì dùng DefaultPrefab 
        if(index < modelConfigList.Count && modelConfigList[index].customizePrefab != null)
        {
            // Gán Prefab vào Prefab của ModelConfig thứ index 
            prefabToUse = modelConfigList[index].customizePrefab; 
        }

        Vector3 worldPos = GetGridPosition(index);

        Quaternion rootRotation = transform.rotation;

        return Instantiate(prefabToUse, worldPos, rootRotation, transform);
    }

    // Callback
    public void OnPreviousCompleted()
    {
        currentIndex++;

        SpawnSequence();
    }

    private void OnDrawGizmos()
    {
        GridHelper.OnDrawGizmos(rows, cols, spacingX, spacingZ, transform);
    }
}
