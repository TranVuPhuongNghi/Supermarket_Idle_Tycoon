using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemUnlock : MonoBehaviour, IUnlockable, IPointerDownHandler
{
    //public GameObject prompt;
    public int unlockCost;
    private List<Transform> childList = new List<Transform>();

    public void Unlock()
    {
        if (MoneyManager.instance.CostMoney(unlockCost))
        {
            foreach(Transform child in childList)
            {
                child.gameObject.SetActive(true);
            }
            Destroy(this);
        }
    }

    public void UpdateState()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //prompt.SetActive(true);
        foreach(Transform child in transform)
        {
            childList.Add(child);
            child.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SystemNotifyUI.instance.SendNotify("Mở khoá", $"Bạn có chắc muốn mở khóa vật dụng này với giá {unlockCost} không?", Unlock);
    }
}
