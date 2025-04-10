using System.Collections;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;

    public TextMeshProUGUI moneyText;
    public GameObject moneyAddedEffect;
    public TextMeshProUGUI profitText;
    public int currentMoney = 200;

    public int profitPer10Secs = 100;

    string FormatNumber(float number)
    {
        if (number < 1000) return number.ToString("0");
        string[] suffixes = {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L",  "M", "N", "O", "P",
                                "Q", "R",  "S", "T", "U", "V", "W", "X", "Y", "Z"};
        int tier = (int)(Mathf.Log10(number) / 3) - 1;

        if(tier >= suffixes.Length)
        {
            int letterIndex = tier - suffixes.Length;
            char firstLetter = (char)('A' + letterIndex / 26);
            char secondLetter = (char)('A' + letterIndex % 26);
            return (number / Mathf.Pow(1000, tier + 1)).ToString("0.##") + firstLetter + secondLetter;
        }

        return (number / Mathf.Pow(1000, tier + 1)).ToString("0.##") + suffixes[tier];

    }

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateCashUI();
        InvokeRepeating(nameof(AddMoney), 1, 10);
    }

    //Cập nhật Profit mõi 10s mỗi khi update một thứ gì đó
    public void UpdateProfit(int ammount)
    {
        profitPer10Secs += ammount;
        profitText.text = $"{FormatNumber(profitPer10Secs)}/10s";
    }

    void UpdateCashUI()
    {
        moneyText.text = FormatNumber(currentMoney);
    }

    public bool AddMoney()
    {
        StartCoroutine(MoneyChangeEffect(true, profitPer10Secs)); //Spawn hiệu ứng +/- tiền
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
