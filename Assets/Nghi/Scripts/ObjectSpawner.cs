using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Script này để spawn các object (MoneyPile, ItemStack bay)
// Tái sử dụng được cho nhiều mục đích khác nhau
// Chịu trách nhiệm spawn các object theo layout 3D
// Cung cấp hàm để spawn nhiều object theo layout 3D (dùng cho MoneyPile)
// Cung cấp hàm để spawn 1 object đơn lẻ (dùng cho ItemStack bay)
// Sử dụng MoneyLayoutCalculator để tính toán vị trí spawn theo layout 3D

// Script này nên gắn vào đâu? 
// Nên gắn vào một GameObject rỗng trong scene, có thể đặt tên là "ObjectSpawner"
// Gắn vào moneyPile hay gắn vào ItemStack được không?
// Không nên, vì script này là để quản lý việc spawn object chung 
// Nếu gắn vào moneyPile hay ItemStack thì sẽ không phù hợp vì chúng chỉ là các object cụ thể 
// Cần một nơi trung gian để quản lý việc spawn các object này

// Tìm được rồi, gắn vào gameObject Prefab WarehouseStaff 
// vì Staff sẽ spawn ItemStack bay từ mình nó ra
// Nhưng mà nó có Spawn dạng layout 3D trên Staff đâu 
// Tức là chỗ nào cần Spawn trước khi bay thì cần gắn script này vào chỗ đó à? 
// Hay chỉ cần gắn một lần trong Manager rồi dùng chung?    
// Về nguyên tắc thì chỉ cần gắn một lần trong Manager rồi dùng chung
// Nhưng để tiện cho việc quản lý và tổ chức code 
// thì có thể gắn vào từng chỗ cần spawn riêng biệt

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;

    [Header("Layout Settings")]
    //[SerializeField] private int itemPerRow = 5;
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

    //private Transform SpawnPoint => spawnPoint;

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
    public GameObject SpawnFlying(GameObject prefab)
    {
        return Instantiate(prefab, spawnPoint.position, Quaternion.identity);
    }

    private void Start()
    {
        // Dòng này để kiểm tra xem ObjectSpawner đang được gắn vào GameObject nào 
        Debug.Log($"[ObjectSpawner] added! in {gameObject.name}");
    }
}
