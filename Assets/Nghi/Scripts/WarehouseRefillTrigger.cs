using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarehouseRefillTrigger : MonoBehaviour
{
    public static WarehouseRefillTrigger Instance { get; private set; }
    
    [SerializeField] private WarehouseStaffManager warehouseStaffManager; // Tham chiếu đến WarehouseStaffManager
    [SerializeField] private float cooldownTime = 5f; // Thời gian cooldown giữa các lần refill 

    private float lastRefillTime = -999; // Thời gian lần refill cuối cùng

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

        if (Time.time - lastRefillTime < cooldownTime)
        {
            return; // Vẫn đang trong thời gian cooldown, không thực hiện refill
        }

        lastRefillTime = Time.time; // Cập nhật thời gian refill cuối cùng

        if (warehouseStaffManager != null)
        {
            Debug.Log("TRIGGER REFILL!");
            warehouseStaffManager.StartWorking();
        }
    }
}
