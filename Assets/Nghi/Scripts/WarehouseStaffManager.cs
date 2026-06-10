using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WarehouseStaffManager : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private GameObject staffPrefab; // Prefab nhân viên kho
    [SerializeField] private GameObject visualStaff;
    [SerializeField] private WarehouseStaff warehouseStaff; // Tham chiếu đến nhân viên kho movements
    [SerializeField] private WarehouseManager warehouseManager; 
    [SerializeField] private ShelfDetector shelfDetector; // Tham chiếu đến ShelfDetector
    
    [SerializeField] private ObjectSpawner objectSpawner; 
    [SerializeField] private TruckStaff truckStaff; // Tham chiếu đến TruckStaff

    [Header("Fill Settings")]
    [SerializeField] private float fillDelay = 0.15f; // Thời gian delay giữa các lần fill

    private bool isWorking = false; // Trạng thái làm việc của nhân viên kho    

    public bool IsWorking => isWorking;

    private void Awake()
    {
        if(warehouseStaff != null && shelfDetector == null)
        {
            shelfDetector = warehouseStaff.GetComponent<ShelfDetector>();
        }

        if (shelfDetector == null)
        {
            Debug.LogWarning("ShelfDetector NOT FOUND on WarehouseStaff");
        }
    }

    public void StartWorking()
    {
        if (isWorking) return; 

        Debug.Log("StartWorking CALLED");

        StartCoroutine(WorkRoutine());
    }

    private IEnumerator WorkRoutine()
    {
        isWorking = true;

        Debug.Log("[StaffManager] Phát hiện có kệ dưới 50%, xuất xe ngay!");
        if (truckStaff != null)
        {
            yield return truckStaff.MoveToDoor();
        }
           
        if (visualStaff != null) visualStaff.SetActive(true);
        Debug.Log("Staff xuất hiện!");
        if (truckStaff != null) truckStaff.gameObject.SetActive(true);

        yield return StartCoroutine(FillWhileMoving());

        if (truckStaff != null)
            yield return truckStaff.MoveToParking();

        Debug.Log("Hoàn thành!");
        isWorking = false;
        Debug.Log("[StaffManager] Toàn bộ kho đã đầy đủ, Staff nghỉ ngơi!");
    }

    private IEnumerator FillWhileMoving()
    {
        Coroutine moveCoroutine = StartCoroutine(warehouseStaff.MoveAlongPath());
        // chờ 1 frame cho IsMoving bật
        yield return null;

        while (warehouseStaff.IsMoving)
        {
            List<IShelf_Refill> detectedShelves = shelfDetector.DetectWarehouseShelves();

            foreach (var shelf in detectedShelves)
            {
                TryFillSingleItemOnShelf(shelf);
            }

            yield return new WaitForSeconds(fillDelay);
        }

        yield return moveCoroutine;
    }

    private void TryFillSingleItemOnShelf(IShelf_Refill shelf)
    {
        // null hoặc đã đầy (bao gồm cả slot đã Reserved) thì bỏ qua
        if (shelf == null || shelf.IsFull) return;

        ItemData requiredItemData = shelf.ItemData;

        if(requiredItemData == null || requiredItemData.itemPrefab == null)
        {
            Debug.LogWarning($"Kệ {shelf.RootTransform.name} chưa được gán ItemData nên không biết fill gì!");
            return;
        }
        // Đặt chỗ trước — nếu không còn chỗ nào (kể cả Reserved) thì dừng
        if (shelf.TryReserveSlot(requiredItemData, 1, out List<int> reservedSlotIndices))
        {
            int capturedSlotIndex = reservedSlotIndices[0];
            IShelf_Refill capturedShelf = shelf;

            GameObject spawnedObj = objectSpawner.SpawnFlying(requiredItemData.itemPrefab);

            if (spawnedObj == null)
            {
                Debug.LogError("[StaffManager] Không thể spawn flying object!");
                if (capturedShelf is ShelfContainer sc) sc.CancelReservation(reservedSlotIndices);
                return;
            }

            if (!spawnedObj.TryGetComponent<ItemStack>(out ItemStack item))
            {
                Debug.LogError($"[StaffManager] Object spawn ra thiếu component ItemStack trên {spawnedObj.name}!");
                if (capturedShelf is ShelfContainer sc) sc.CancelReservation(reservedSlotIndices);
                return;
            }

            BaseFlyDestination destination =
                    shelf.GetFlyDestination(capturedSlotIndex, requiredItemData);

            if (destination == null)
            {
                Debug.LogError($"[StaffManager] Không lấy được destination slot {capturedSlotIndex}!");
                if (capturedShelf is ShelfContainer sc)
                    sc.CancelReservation(reservedSlotIndices);
                return;
            }

            ItemStack capturedItem = item;

            Action<ItemStack> onItemArrived = arrivedItem =>
            {
                shelf.CommitItem(capturedSlotIndex, capturedItem);
            };

            var handler = new ItemArrivalHandler<ItemStack>(destination, onItemArrived);

            capturedItem.FlyTo(destination, handler);
        }
    }
}
