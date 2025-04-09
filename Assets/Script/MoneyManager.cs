using System.Collections;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;

    public TextMeshProUGUI moneyText;
    public GameObject moneyAddedEffect;
    public TextMeshProUGUI profitText;
    public int currentMoney = 1000;

    public int profitPer10Secs = 100;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateCashUI();
        InvokeRepeating(nameof(AddMoney), 1, 10);
    }

    public void UpdateProfit(int ammount)
    {
        profitPer10Secs += ammount;
        profitText.text = $"{profitPer10Secs}/10s";
    }

    void UpdateCashUI()
    {
        moneyText.text = currentMoney.ToString("00000000");
    }

    public bool AddMoney()
    {
        StartCoroutine(MoneyChangeEffect(true, profitPer10Secs));
        currentMoney += profitPer10Secs;
        UpdateCashUI();
        return true;
    }

    IEnumerator MoneyChangeEffect(bool isPlus, int ammount)
    {
        TextMeshProUGUI text = moneyAddedEffect.GetComponent<TextMeshProUGUI>();
        text.color = isPlus ? Color.green : Color.red;

        if(isPlus) text.text = $"+{ammount}";
        else       text.text = $"-{ammount}";
        moneyAddedEffect.SetActive(true);
        yield return new WaitForSeconds(1f);
        moneyAddedEffect.SetActive(false);
    }

    public bool CostMoney(int ammount)
    {
        if (currentMoney < ammount) return false;
        StartCoroutine(MoneyChangeEffect(false, ammount));
        currentMoney -= ammount;
        UpdateCashUI();
        return true;
    }
}
