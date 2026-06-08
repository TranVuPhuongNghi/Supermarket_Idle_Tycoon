using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Dùng để lưu trữ và quản lý số tiền của người chơi trong trò chơi.
// Cung cấp các phương thức để chi tiêu và thêm tiền.
// Cho phép kiểm tra xem người chơi có đủ tiền để chi tiêu hay không.
// Có thể mở rộng thêm các tính năng như thu thập tiền thưởng, giao dịch, v.v.
public class PlayerMoney : MonoBehaviour
{
    [SerializeField] private int startMoney = 0;
    public int CurrentMoney { get; private set; }

    private void Awake()
    {
        CurrentMoney = startMoney;
    }

    // Trả về true nếu đủ tiền để chi tiêu, đồng thời trừ số tiền đó rồi trả về true
    public bool TrySpendMoney(int amount)
    {
        // Kiểm tra nếu không đủ tiền thì trả về false
        if (CurrentMoney < amount) return false;

        CurrentMoney -= amount;
        return true;
    }

    // Thêm tiền vào số dư hiện tại
    public void AddMoney(int amount)
    {
        CurrentMoney += amount;
    }

    public void SetMoney(int amount)
    {
        CurrentMoney = amount;
    }
}
