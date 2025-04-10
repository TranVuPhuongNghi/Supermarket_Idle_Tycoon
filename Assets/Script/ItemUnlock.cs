using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemUnlock : MonoBehaviour, IUnlockable, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject unlockPrompt;
    public int unlockCost;
    private List<Transform> childList = new List<Transform>();
    public List<Transform> destinations = new List<Transform>(); // Này chỉ dành cho kệ hàng
    public enum ItemType
    {
        Cashier,
        Goods,
    }
    public ItemType type;

    public void Unlock()
    {
        if (MoneyManager.instance.CostMoney(unlockCost))
        {
            foreach(Transform child in childList)
            {
                child.gameObject.SetActive(true);
            }
            FloorCam.instance.UpdateFloorVisual();

            if (type == ItemType.Goods) CustomerPool.instance.UpdateDestination(destinations);
 
            unlockPrompt.SetActive(false);

            Destroy(GetComponent<Collider>());
            Destroy(this);
        }
    }

    public void UpdateState()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        unlockPrompt = transform.Find("Canvas").gameObject;
        unlockPrompt.SetActive(false);

        foreach (Transform child in transform)
        {
            if(child.name.Contains("Destination"))
            destinations.Add(child);

            childList.Add(child);
            child.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        string objectName = type == ItemType.Cashier ? "Quầy thu ngân" : "Kệ hàng hoá";
        SystemNotifyUI.instance.SendNotify("Mở khoá", $"Bạn có chắc muốn mở khóa {objectName} này với giá {unlockCost} không?", Unlock);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        unlockPrompt.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        unlockPrompt.SetActive(false);
    }
}
