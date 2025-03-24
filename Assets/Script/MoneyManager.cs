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

    public void AddMoney(int ammount)
    {
        currentMoney += ammount;
        moneyText.text = "CASH: " + currentMoney.ToString("000000");
    }

    public void CostMoney(int ammount)
    {
        if (currentMoney < ammount) return;
        currentMoney -= ammount;
        moneyText.text = "CASH: " + currentMoney.ToString("000000");
    }
}
