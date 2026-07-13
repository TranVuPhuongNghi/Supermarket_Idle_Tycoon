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
    [SerializeField] private float delayPerInteraction = 0.15f; // Thời gian delay giữa các lần fill
    [SerializeField] private int itemPerInteraction = 1;

    private bool isWorking = false; // Trạng thái làm việc của nhân viên kho    
    
    public bool IsWorking => isWorking;

    private WaitForSeconds waitForFillDelay;

    private void Awake()
    {
        if (warehouseStaff != null && shelfDetector == null)
        {
            shelfDetector = warehouseStaff.GetComponent<ShelfDetector>();
        }

        if (shelfDetector == null)
        {
            Debug.LogWarning("ShelfDetector NOT FOUND on WarehouseStaff");
        }

        waitForFillDelay = new WaitForSeconds(delayPerInteraction);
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
        yield return null;  // chờ 1 frame cho IsMoving bật

        while (warehouseStaff.IsMoving)
        {
            List<IShelf_Refill> detectedShelves = shelfDetector.DetectWarehouseShelves(warehouseStaff);

            foreach (var shelf in detectedShelves)
            {
                //if (!shelf.CanActorRefill(warehouseStaff)) continue;
                yield return StartCoroutine(TryFillSingleItemOnShelf(shelf));
            }

            yield return waitForFillDelay;
        }

        yield return moveCoroutine;
    }

    // Refill 1 kệ Warehouse bằng cách duyệt từng layer config.
    // Mỗi layer có ItemData riêng → spawn đúng prefab, reserve đúng slot.
    private IEnumerator TryFillSingleItemOnShelf(IShelf_Refill shelf)
    {
        // null hoặc đã đầy (bao gồm cả slot đã Reserved) thì bỏ qua
        if (shelf == null || shelf.IsFull) yield break;

        ShelfContainer shelfContainer = shelf as ShelfContainer;
        if (shelfContainer == null) yield break;

        ShelfInfoData shelfInfo = shelfContainer.Info; // Lấy Info ra để duyệt Config List trong Info 
        if (shelfInfo == null) yield break;

        foreach(var config in shelfInfo.configOfEachLevelList)
        {
            if(config.itemData == null) continue;
            // Thử đặt 1 chỗ để fill, nếu đặt không được thì Layer này đầy rồi, qua layer tiếp theo 
            if (!shelf.TryReserveSlot(config.itemData, 1, out List<int> reservedIndices)) continue;

            SpawnAndFlyToSlot(shelf, shelfContainer, config, reservedIndices[0]);
            yield return waitForFillDelay;
        }
    }

    private void SpawnAndFlyToSlot(IShelf_Refill shelf, ShelfContainer container,
        ShelfLevelConfig config, int slotIndex)
    {
        // Muốn Spawn ra thì phải lấy Prefab từ ItemData trong Config 
        ItemData itemData = config.itemData;

        if (itemData.itemPrefab == null)
        {
            Debug.LogWarning($"[StaffManager] Layer itemData '{itemData.itemName}' thiếu itemPrefab!");
            container.CancelReservation(new List<int> { slotIndex }); // ??????????????
            return;
        }
        // Spawn Instantiate ItemPrefab ra  
        GameObject spawnObj = objectSpawner.SpawnFlyingGameObject(itemData.itemPrefab);

        if (spawnObj == null)
        {
            Debug.LogError("[StaffManager] SpawnFlying trả về null!");
            container.CancelReservation(new List<int> { slotIndex });
            return;
        }

        if(!spawnObj.TryGetComponent<ItemStack>(out ItemStack itemStack))
        {
            Debug.LogError($"[StaffManager] Object spawn thiếu ItemStack component!");
            container.CancelReservation(new List<int> { slotIndex });
            return;
        }

        // Nếu SpawnObj là ItemStack thì tính Destination 
        BaseFlyDestination destination = container.GetFlyDestination(slotIndex, itemData);
        if (destination == null)
        {
            Debug.LogError($"[StaffManager] Không lấy được destination slot {slotIndex}!");
            container.CancelReservation(new List<int> { slotIndex });
            return;
        }

        // Lưu Captured 
        int capturedSlot = slotIndex;
        ItemStack capturedItem = itemStack;
        IShelf_Refill capturedShelf = shelf;
        // Commit khi Item tới nơi 
        Action<ItemStack> OnItemArrived = item =>
        {
            capturedShelf.CommitItem(capturedSlot, capturedItem);
        };
        // Tạo handler 
        var handler = new ItemArrivalHandler<ItemStack>(destination, OnItemArrived);
        itemStack.FlyTo(destination, handler);
    }
}
