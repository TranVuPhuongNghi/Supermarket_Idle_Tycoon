using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarehouseRefillTrigger : MonoBehaviour
{
    public static WarehouseRefillTrigger Instance { get; private set; }
    
    [SerializeField] private WarehouseStaffManager warehouseStaffManager; // Tham chiếu đến WarehouseStaffManager
    [SerializeField] private float cooldownTime = 5f; // Thời gian cooldown giữa các lần refill 

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Còn nếu không có Instance nào tồn tại thì gán this là Instance
        Instance = this;
    }

    // TriggerRefill này sẽ được gọi từ các kệ hàng WarehouseShelf khi các kệ hàng cần refill
    public void TriggerRefill()
    {
        if (warehouseStaffManager == null) return;
        
        if(warehouseStaffManager.IsWorking) return;

        Debug.Log("TRIGGER REFILL!");
        warehouseStaffManager.StartWorking();
    }
}
