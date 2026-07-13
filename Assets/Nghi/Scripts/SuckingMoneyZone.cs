using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuckingMoneyZone : MonoBehaviour
{
    [SerializeField] private int defaultMoneyRequired; // Tồng tiền cần hút để xây quầy.
    [SerializeField] private ShelfData defaultShelfData;


    [SerializeField] private float suckInterval = 0.5f; // Số giây giữa mỗi lần hút tiền
    [SerializeField] private int moneyAmountSuckedPerInterval; // Số tiền hút được mỗi lần
    [SerializeField] private Transform spawnPoint;

    // Injection 
    private ModelSpawner modelSpawner;
    private Action OnCompleteCallBack;
    private int runtimeMoneyRequired;
    private ShelfData runtimeShelfData;

    private float timer; // Đếm thời gian đứng trong vùng
    private int moneySucked; // Số tiền đã đã hút được
    private bool isPlayerInZone; // Kiểm tra người chơi có trong vùng hút tiền hay không
    private PlayerMoney playerMoney;

    public void SetupZone(ModelConfig _modelConfig, ModelSpawner _modelSpawner, Action _onCompletedCallBack)
    {
        modelSpawner = _modelSpawner;
        OnCompleteCallBack = _onCompletedCallBack;

        if (_modelConfig != null)
        {
            runtimeMoneyRequired = _modelConfig.moneyRequired > 0 ? 
                _modelConfig.moneyRequired : defaultMoneyRequired;

            runtimeShelfData = _modelConfig.shelfDataOverride != null ? 
                _modelConfig.shelfDataOverride : defaultShelfData;
        }
        else
        {
            runtimeMoneyRequired = defaultMoneyRequired;
            runtimeShelfData = defaultShelfData;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger enter by: " + other.name);
        Debug.Log("Tag: " + other.tag);

        if (other.CompareTag("PLAYER"))
        {
            isPlayerInZone = true;

            if(other.TryGetComponent(out playerMoney) ||
                other.transform.parent.TryGetComponent(out playerMoney))
            {
                isPlayerInZone = true;
                // Reset bộ đếm thời gian khi người chơi mới vào vùng
                timer = 0f;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PLAYER"))
        {
            Debug.Log("Player EXIT zone: " + name);

            isPlayerInZone = false;
            playerMoney = null;
        }
    }

    private void Update()
    {
        if (!isPlayerInZone || playerMoney == null) return; // Nếu player không đứng trong Zone, skip 
        HandleSuckingMoney();
    }

    private void HandleSuckingMoney()
    {
        if (!isPlayerInZone)
        {
            return;
        }

        // Còn lại nếu đủ điều kiện để hút tiền thì tiến hành hút
        timer += Time.deltaTime; // Bắt đầu chạy bộ đếm thời gian

        if (timer > suckInterval)  
        {
            timer = 0f; // Reset bộ đếm thời gian
            Debug.Log("Bắt đầu hút tiền...");

            // Thử hút tiền từ người chơi
            if (playerMoney.TrySpendMoney(moneyAmountSuckedPerInterval))
            {
                // Số tiền đã hút được tăng lên theo số tiền mỗi lần hút
                moneySucked += moneyAmountSuckedPerInterval;
                Debug.Log("Tổng tiền đã hút: " + moneySucked + "/" + defaultMoneyRequired);

                if (moneySucked >= runtimeMoneyRequired)
                {
                    Debug.Log("Đã hút đủ tiền để xây quầy!");

                    BuildModel();
                }
            }
            else
            {
                Debug.Log("Không đủ tiền để hút thêm!");
            }
        }
    }

    private void BuildModel()
    {
        if (modelSpawner == null)
        {
            Debug.LogError("Thiếu modelSpawner trong Inspector!");
            return;
        }

        modelSpawner.SpawnPrefab(runtimeShelfData, spawnPoint);

        OnCompleteCallBack?.Invoke(); // Call cho GridSpawner biết là đã Spawn xong Prefab để SpawnNext 

        enabled = false;
        Destroy(gameObject);
    }
}
