using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuckingMoneyZone : MonoBehaviour
{
    [SerializeField] private int moneyRequired; // Tồng tiền cần hút để xây quầy.
    // Time giữa mỗi lần hút (1 giây hút 1 lần) 
    [SerializeField] private float suckInterval = 1f; // Số giây giữa mỗi lần hút tiền
    // Mỗi lần hút bao nhiêu tiền
    [SerializeField] private int moneyAmountSuckedPerInterval; // Số tiền hút được mỗi lần

    [SerializeField] private ModelSpawner modelSpawner;

    private float timer; // Đếm thời gian đứng trong vùng
    private int moneySucked; // Số tiền đã đã hút được
    private bool isPlayerInZone; // Kiểm tra người chơi có trong vùng hút tiền hay không

    // Reference tới component PlayerMoney của player (để trừ tiền trực tiếp)
    private PlayerMoney playerMoney;


    [SerializeField] private ShelfData shelfData;
    [SerializeField] private ItemData itemData;
    [SerializeField] private Transform spawnPoint;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger enter by: " + other.name);
        Debug.Log("Tag: " + other.tag);
        Debug.Log("Has PlayerMoney: " + (other.GetComponent<PlayerMoney>() != null));

        if (other.CompareTag("PLAYER"))
        {
            //Debug.Log("Player ENTER zone: " + name);
            isPlayerInZone = true;

            // Và lấy ở đây thì sẽ chắc chắn chỉ lấy đúng tiền của đối tượng Player
            // khi người chơi đi vào vùng hút tiền
            playerMoney = other.GetComponent<PlayerMoney>();
            // Phòng trường hợp PlayerMoney không nằm trực tiếp trên object có tag "PLAYER"
            if (playerMoney == null)
            {
                playerMoney = other.GetComponentInParent<PlayerMoney>();
                if (playerMoney == null)
                {
                    playerMoney = other.GetComponentInChildren<PlayerMoney>();
                }
            }

            // Reset bộ đếm thời gian khi người chơi mới vào vùng
            timer = 0f;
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

    private void HandleSuckingMoney()
    {
        // Kiểm tra điều kiện để hút tiền
        // Nếu người chơi không trong vùng hoặc không có PlayerMoney thì dừng
        if (!isPlayerInZone)
        {
            //Debug.Log("Không hút: player ra khỏi zone!"); 
            return;
        }

        // Còn lại nếu đủ điều kiện để hút tiền thì tiến hành hút
        timer += Time.deltaTime; // Bắt đầu chạy bộ đếm thời gian

        // Nếu bộ đếm thời gian lớn hơn khoảng thời gian hút mỗi lần 
        // Ví dụ mỗi 2 giây hút 1 lần thì khi timer > 2.0f sẽ tiến hành hút tiền
        if (timer > suckInterval)  
        {
            timer = 0f; // Reset bộ đếm thời gian
            Debug.Log("Bắt đầu hút tiền...");

            // Thử hút tiền từ người chơi
            if (playerMoney.TrySpendMoney(moneyAmountSuckedPerInterval) == true)
            {
                // Số tiền đã hút được tăng lên theo số tiền mỗi lần hút
                moneySucked += moneyAmountSuckedPerInterval;
                Debug.Log("Tổng tiền đã hút: " + moneySucked + "/" + moneyRequired);

                if (moneySucked >= moneyRequired)
                {
                    Debug.Log("Đã hút đủ tiền để xây quầy!");

                    if (modelSpawner == null)
                    {
                        Debug.LogError("Thiếu modelSpawner trong Inspector!");
                        return;
                    }

                    modelSpawner.SpawnPrefab(shelfData, itemData, spawnPoint); // Gọi hàm sinh quầy từ ModelSpawner
                    enabled = false; // Tắt script này đi sau khi đã xây quầy xong
                    Destroy(gameObject); // Xóa vùng hút tiền đi
                }
            }
            else
            {
                Debug.Log("Không đủ tiền để hút thêm!");
            }
        }
    }

    private void Update()
    {
        //if (!isPlayerInZone || playerMoney == null) return;

        HandleSuckingMoney();
    }
}
