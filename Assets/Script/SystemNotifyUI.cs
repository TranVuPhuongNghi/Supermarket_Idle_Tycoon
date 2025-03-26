using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SystemNotifyUI : MonoBehaviour
{
    public static SystemNotifyUI instance;

    public GameObject panel;

    public TextMeshProUGUI title;
    public TextMeshProUGUI content;
    public Button yesButton;
    public Button noButton;

    private System.Action currentYesAction;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        panel.SetActive(false);
    }

    public void SendNotify(string _title, string _content, System.Action onYesAction)
    {
        currentYesAction = null;

        panel.SetActive(true);
        title.text = _title;
        content.text = _content;

        yesButton.onClick.RemoveAllListeners();

        yesButton.onClick.AddListener(() =>
        {
            currentYesAction = onYesAction;
            currentYesAction?.Invoke();
        });
    }
}
