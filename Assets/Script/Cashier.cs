using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Cashier : MonoBehaviour, IUpgradable, IPointerDownHandler
{
    public float processTime;
    public bool isAvailable => customers.Count < maxCustomer;
    public int maxCustomer;

    public Transform[] standPosition;
    public int currentAvailableStandingIndex;

    private Coroutine processCoroutine;

    public Queue<CustomerAI> customers = new Queue<CustomerAI>();

    public float[] processTimeUpgradeMileStones = { 8, 6, 5, 3 };

    public int currentUpgradeIndex = 0;

    public CanvasGroup progressBar;
    public Slider progressSlider;

    public int floorIndex;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        processTime = processTimeUpgradeMileStones[0];
        progressBar = transform.parent.GetComponentInChildren<CanvasGroup>();
        progressSlider = progressBar.GetComponent<Slider>();
        progressBar.alpha = 0;
        CashierManager.instance.UpdateCashier(this);
        MoneyManager.instance.UpdateProfit(GetProfit(0, floorIndex));
    }

    // Update is called once per frame
    void Update()
    {

    }

    public int SubscribeSlot(CustomerAI customer)
    {
        if (customer.isSubscribed) return -1; // Nếu đã đăng ký, không cho đăng ký lần nữa
        if (currentAvailableStandingIndex >= standPosition.Length) return -1;
        if (customers.Count >= maxCustomer) return -1;
        if (customers.Contains(customer)) return -1;
        currentAvailableStandingIndex++;
        return currentAvailableStandingIndex - 1;
    }


    public void StartProcess(CustomerAI customer)
    {
        if (customers.Contains(customer)) return;
        customers.Enqueue(customer);

        customers = new Queue<CustomerAI>(customers.OrderBy(c => c.arrivalTime));

        //Đăng ký trc tới sau, đăng ký sau tới trước?
        //Đăng ký sau tới trước thì đc xử lý trước
        if (processCoroutine == null)
        {
            processCoroutine = StartCoroutine(ProcessQueue());
        }

    }

    IEnumerator ProcessQueue()
    {
        while (customers.Count > 0)
        {
            CustomerAI currentCustomer = customers.Peek();
            NavMeshAgent agent = currentCustomer.GetComponent<NavMeshAgent>();

            if (agent != null)
            {
                agent.SetDestination(standPosition[0].position);
            }

            while (agent.pathPending) yield return null;
            while (agent.remainingDistance > agent.stoppingDistance) yield return null;

            float process = 0;

            while (process < processTime)
            {
                process += Time.deltaTime;
                StartCoroutine(SetProgressBarAlpha(1));
                progressSlider.value = process / processTime;
                yield return null;
            }

            StartCoroutine(SetProgressBarAlpha(0));

            customers.Dequeue();
            currentCustomer.DonePaying();
            currentAvailableStandingIndex--;
            currentAvailableStandingIndex = Mathf.Max(currentAvailableStandingIndex, 0);

            // Cập nhật lại vị trí của tất cả khách hàng theo thứ tự đến
            int i = 0;
            List<CustomerAI> sortedCustomers = customers.OrderBy(c => c.arrivalTime).ToList();
            customers = new Queue<CustomerAI>(sortedCustomers);

            foreach (CustomerAI customer in customers)
            {
                if (i >= standPosition.Length) break;
                NavMeshAgent agent1 = customer.GetComponent<NavMeshAgent>();

                if (agent1 != null)
                {
                    agent1.SetDestination(standPosition[i].position);
                }

                i++;
            }
        }

        processCoroutine = null;
    }

    IEnumerator SetProgressBarAlpha(float targetAlpha, float duration = 0.3f)
    {
        float startAlpha = progressBar.alpha;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            progressBar.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / duration);
            yield return null;
        }

        progressBar.alpha = targetAlpha;

    }
    public void Upgrade()
    {

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (currentUpgradeIndex + 1 >= processTimeUpgradeMileStones.Length) return;
        //Lấy profit hiện tại
        string currentProfit = GetProfit(currentUpgradeIndex, floorIndex).ToString() + "/10s";
        //Lấy profit sau khi được nâng cấp
        string estimatedProfit = GetProfit(currentUpgradeIndex + 1, floorIndex).ToString() + "/10s";


        UpgradeUI.instance.ShowUpgradePanel(name, "Profit", currentProfit, estimatedProfit, GetUpgradeCost(currentUpgradeIndex + 1, floorIndex), OnUpgraded);
    }

    public void OnUpgraded()
    {
        if (MoneyManager.instance.currentMoney < GetUpgradeCost(currentUpgradeIndex + 1, floorIndex)) return;
        currentUpgradeIndex++;
        processTime = processTimeUpgradeMileStones[currentUpgradeIndex];

        MoneyManager.instance.CostMoney(GetUpgradeCost(currentUpgradeIndex, floorIndex));

        //Chỉ lấy phần được cộng thêm so với mức cũ
        int currentProfit = GetProfit(currentUpgradeIndex, floorIndex) - GetProfit(currentUpgradeIndex - 1, floorIndex);

        MoneyManager.instance.UpdateProfit(currentProfit);
    }

    int GetUpgradeCost(int level, int floorIndex)
    {
        int baseUpgradeCost = 50;
        float upgradeMultiplierCost = 1.2f;
        float floorMultiplierCost = 0.1f;

        return (int)(baseUpgradeCost * Mathf.Pow(upgradeMultiplierCost, level) * (1 + floorIndex * floorMultiplierCost));
    }

    int GetProfit(int level, int floorIndex)
    {
        int baseProfit = 10;
        float profitMultiplier = 1.2f;
        float floorMultiplierCost = 0.1f;

        return (int)(baseProfit * Mathf.Pow(profitMultiplier, level) * (1 + floorIndex * floorMultiplierCost));
    }

}
