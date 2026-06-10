using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
