using System.Transactions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI instance;

    public GameObject upgradeUIPanel;
    public TextMeshProUGUI objectName;
    public TextMeshProUGUI statName;
    public TextMeshProUGUI currentStat;
    public TextMeshProUGUI newStat;
    public TextMeshProUGUI priceText;
    public Button upgradeButton;

    private System.Action currentAction;


    private void Awake()
    {
        instance = this;
        upgradeUIPanel.SetActive(false);
    }

    public void ShowUpgradePanel(string _objectName, string _statName, float _currentStat, float _newStat, float price, System.Action onUpgraded)
    {
        upgradeUIPanel.SetActive(true);
        objectName.text = _objectName;
        statName.text = _statName;
        currentStat.text = _currentStat.ToString();
        newStat.text = _newStat.ToString();
        priceText.text = price.ToString();
        currentAction = onUpgraded;

        upgradeButton.onClick.AddListener(() =>
        {
            currentAction?.Invoke();
            upgradeUIPanel.SetActive(false);
            currentAction = null;
        });
    }
}
