using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;

    [Header("Layout Settings")]
    [SerializeField] private int rows;
    [SerializeField] private int cols;
    [SerializeField] private float spacingX = 0.5f;
    [SerializeField] private float spacingY = 0.2f;
    [SerializeField] private float spacingZ = 0.8f;

    public int MaxPerLayer => rows * cols;

    public int Rows => rows;
    public int Cols => cols;
    public float SpacingX => spacingX;
    public float SpacingY => spacingY;
    public float SpacingZ => spacingZ;

    // Spawn nhiều objects theo layout 3D (cho MoneyPile)
    public List<GameObject> SpawnMoneyPile(GameObject moneyPrefab, int count)
    {
        List<GameObject> spawned = new List<GameObject>();

        for(int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(moneyPrefab, spawnPoint);
            //
            Vector3 localPos = MoneyLayoutCalculator.GetPosition(
                i,
                MaxPerLayer,
                rows,
                cols,
                spacingX,
                spacingY,
                spacingZ
                );

            obj.transform.localPosition = localPos;
            spawned.Add(obj);
        }
        return spawned;
    }

    // Spawn 1 object để bay (cho Items bay từ Staff)
    // Tức là trước khi bay thì object sẽ được spawn sẵn ở điểm ban đầu trước rồi mới từ điểm đó bay đi
    public GameObject SpawnFlyingGameObject(GameObject prefab)
    {
        return Instantiate(prefab, spawnPoint.position, Quaternion.identity);
    }

    private void Start()
    {
        // Dòng này để kiểm tra xem ObjectSpawner đang được gắn vào GameObject nào 
        Debug.Log($"[ObjectSpawner] added! in {gameObject.name}");
    }
}
