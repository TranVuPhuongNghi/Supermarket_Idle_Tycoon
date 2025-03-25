using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;

    public TextMeshProUGUI moneyText;
    public int currentMoney = 1000;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        moneyText.text = "CASH: " + currentMoney.ToString("000000");
    }

    public bool AddMoney(int ammount)
    {
        currentMoney += ammount;
        moneyText.text = "CASH: " + currentMoney.ToString("000000");
        return true;
    }

    public bool CostMoney(int ammount)
    {
        if (currentMoney < ammount) return false;
        currentMoney -= ammount;
        moneyText.text = "CASH: " + currentMoney.ToString("000000");
        return true;
    }
}
