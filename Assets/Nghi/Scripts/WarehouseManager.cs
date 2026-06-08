using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WarehouseManager : MonoBehaviour
{
    [Header("Slot Management")]
    //[SerializeField] private WarehouseStaffManager staffManager;
    [SerializeField] private List<Transform> slotSpawnPointTransforms; // Danh sách các vị trí spawn kệ hàng trong kho

    private readonly List<IShelf_Refill> spawnedWarehouseShelves = new List<IShelf_Refill>();

    private int currentIndex = 0; // Chỉ số kệ hiện tại để sinh 

    public IShelf_Refill SpawnWarehouseShelf(GameObject prefab, ItemData itemData)
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is null!");
            return null;
        }

        // Kiểm tra nếu đã đạt đến giới hạn kệ trong kho
        if (currentIndex >= slotSpawnPointTransforms.Count)
        {
            Debug.LogWarning("Warehouse is full!");
            return null;
        }

        Transform slotSpawnPoint = slotSpawnPointTransforms[currentIndex];
        currentIndex++; // Tăng chỉ số để lần sau sinh vào kệ tiếp theo

        // Sinh kệ tại vị trí slotSpawnPoint với rotation mặc định (Quaternion.identity)
        GameObject spawnedObj = Instantiate(prefab,
            slotSpawnPoint.position,
            Quaternion.identity,
            slotSpawnPoint);// Gắn vào làm con của slotSpawnPoint

        IShelf_Refill slot = spawnedObj.GetComponent<IShelf_Refill>();

        // Nếu có xuất hiện kệ WarehouseShelf 
        if (slot != null)
        {
            slot.SetItemData(itemData);
            slot.SetShelfLayoutInfo(itemData.shelfInfoData);
            // Áp dụng shelfRotation từ itemData để xoay kệ đúng hướng
            slot.ApplyRotation(itemData.shelfRotation);

            // Thêm đối tượng kệ vừa sinh vào danh sách các kệ warehouseShelves đã sinh
            spawnedWarehouseShelves.Add(slot); // Lưu lại đối tượng đã sinh vào list để quản lý 
            Debug.Log($"🗄️ Spawned WarehouseShelf at slot {currentIndex - 1}");
            Debug.Log($"Spawn shelf with item: {itemData.itemName}");

            // Đăng ký sự kiện ngay sau khi Spawn 
            RegisterRequestRefillEvent(slot);
            // Vừa sinh ra nếu kệ trống trải (< 50%)
            // thì cũng tự động kích hoạt gọi Staff luôn
            slot.RequestRefill();
        }

        BouncingModel bouncingModel = spawnedObj.GetComponent<BouncingModel>();
        if (bouncingModel != null)
        {
            bouncingModel.HandleBounce();
        }

        return slot;
    }

    public void RegisterRequestRefillEvent(IShelf_Refill shelf)
    {
        // WarehouseShelfManager nghe Container la lên: "Số lượng vật phẩm của kệ này đang giảm
        // hơn phân nửa!" thì liền có hành động TriggerRefill
        shelf.OnShelfNeedRefill += HandleTriggerRefill;
    }

    // Khi CÓ BẤT KỲ KỆ NÀO hú lên, hàm này sẽ bị kích hoạt ngay lập tức!
    public void HandleTriggerRefill(IShelf_Refill shelf)
    {
        if (shelf == null) return;
        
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
