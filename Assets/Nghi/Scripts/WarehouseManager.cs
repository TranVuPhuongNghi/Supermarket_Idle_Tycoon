using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[RequireComponent(typeof(GridSpawner))]
public class WarehouseManager : MonoBehaviour
{
    private GridSpawner gridSpawner; // Chứa tham chiếu đến GridSpawner cùng GameObject

    private readonly List<IShelf_Refill> spawnedWarehouseShelves = new List<IShelf_Refill>();

    private int currentIndex = 0; // Chỉ số kệ hiện tại để sinh 

    private void Awake()
    {
        gridSpawner = GetComponent<GridSpawner>(); // // Lấy GridSpawner đã được Add ở Inspector ra
    }

    // itemData ở đây dùng để lấy shelfInfoData và shelfRotation.
    // Actual item data của từng layer nằm trong shelfInfoData.configOfEachLevelList.
    public IShelf_Refill SpawnWarehouseShelf
        (GameObject prefab, ShelfInfoData info, Vector3 shelfRotation)
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is null!");
            return null;
        }

        // Kiểm tra nếu đã đạt đến giới hạn kệ trong kho
        if (currentIndex >= gridSpawner.MaxCapacity)
        {
            Debug.LogWarning("Warehouse is full!");
            return null;
        }

        Vector3 spawnPos = gridSpawner.GetGridPosition(currentIndex);

        // Sinh kệ kế thừa hoàn toàn vị trí và GÓC XOAY
        GameObject spawnedObj = Instantiate(prefab,
            spawnPos,
            Quaternion.identity,
            transform);// Gắn vào làm con của WarehouseManager 

        currentIndex++; // Tăng chỉ số để lần sau sinh vào kệ tiếp theo

        // Nếu có xuất hiện kệ WarehouseShelf 
        if (spawnedObj.TryGetComponent(out IShelf_Refill shelf))
        {
            // Set layout info trước để build cache cho các tầng hàng
            shelf.SetShelfLayoutInfo(info);
            // Áp dụng góc xoay đặc thù của loại kệ đó(Xoay tương đối hoặc xoay nội bộ)
            shelf.ApplyRotation(shelfRotation);

            // Thêm đối tượng kệ vừa sinh vào danh sách các kệ warehouseShelves đã sinh
            spawnedWarehouseShelves.Add(shelf); // Lưu lại đối tượng đã sinh vào list để quản lý 
            Debug.Log($"🗄️ Spawned WarehouseShelf at slot {currentIndex - 1}");

            // Đăng ký sự kiện ngay sau khi Spawn 
            RegisterRequestRefillEvent(shelf);
            // Vừa sinh ra nếu kệ trống trải (< 50%)
            // thì cũng tự động kích hoạt gọi Staff luôn
            shelf.RequestRefill();
        }

        if (spawnedObj.TryGetComponent(out BouncingModel bouncingModel))
        {
            bouncingModel.HandleBounce();
        }

        return shelf;
    }

    // Hàm Overload nhận trực tiếp ScriptableObject ShelfData nhằm tối ưu hóa việc gọi code và dọn rác
    public IShelf_Refill HandleSpawnWarehouseShelf(ShelfData shelfData)
    {
        if (shelfData == null)
        {
            Debug.LogError("[WarehouseManager] ShelfData is null!");
            return null;
        }

        return SpawnWarehouseShelf
            (shelfData.warehouseShelfPrefab, shelfData.shelfInfoData, shelfData.shelfRotation);
    }

    public void RegisterRequestRefillEvent(IShelf_Refill shelf)
    {
        // WarehouseShelfManager nghe Container: "Số lượng vật phẩm của kệ này đang giảm
        // hơn phân nửa!" thì liền có hành động TriggerRefill
        shelf.OnShelfNeedRefill += HandleTriggerRefill;
    }

    public void HandleTriggerRefill(IShelf_Refill shelf)
    {
        if (shelf == null || !shelf.NeedRefill) return;
        
        if (shelf.NeedRefill)
        {
            Debug.Log($"[Manager] Kệ {shelf.RootTransform.name}" +
                $" la lên cần hàng! Đang gọi Staff...");
            WarehouseRefillTrigger.Instance.TriggerRefill();
        }
    }

    public void UnRegisterRequestRefillEvent(IShelf_Refill shelf)
    {
        shelf.OnShelfNeedRefill -= HandleTriggerRefill;
    }

    public bool HasShelvesNeedingRefill() =>
        spawnedWarehouseShelves.Any(shelf => shelf != null && shelf.NeedRefill);
}
