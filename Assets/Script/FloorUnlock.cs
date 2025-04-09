using UnityEngine;
using UnityEngine.EventSystems;

public class FloorUnlock : MonoBehaviour, IUnlockable, IPointerDownHandler
{
    public ItemUnlock[] itemUnlocks;

    bool isUnlocked;
    public int unlockCost;

    public GameObject prompt;

    private void Start()
    {
        itemUnlocks = GetComponentsInChildren<ItemUnlock>();
        if (itemUnlocks.Length > 0)
            foreach (ItemUnlock itemUnlock in itemUnlocks)
            {
                itemUnlock.enabled = isUnlocked;
            }
        prompt.SetActive(true);
    }

    public void Unlock()
    {
        if (MoneyManager.instance.CostMoney(unlockCost))
        {
            isUnlocked = true;
            if (itemUnlocks.Length > 0)
                foreach (ItemUnlock itemUnlock in itemUnlocks)
                {
                    itemUnlock.enabled = isUnlocked;
                }
            UpdateState();
            Destroy(this);
        }
    }

    public void UpdateState()
    {
        prompt.SetActive(!isUnlocked);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SystemNotifyUI.instance.SendNotify("Mở khoá tầng", $"Bạn có muốn mở khoá tầng với {unlockCost} không?", Unlock);
    }
}
