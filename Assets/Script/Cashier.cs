using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        processTime = processTimeUpgradeMileStones[currentUpgradeIndex];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SubscribeSlot()
    {
        if (customers.Count >= maxCustomer) return;
        currentAvailableStandingIndex++;
    }

    public void StartProcess(CustomerAI customer)
    {
        if(customers.Contains(customer)) return;
        customers.Enqueue(customer);

        if (processCoroutine == null)
        {
            processCoroutine = StartCoroutine(ProcessQueue());
        }
    }

    IEnumerator ProcessQueue()
    {
        while(customers.Count > 0)
        {
            CustomerAI currentCustomer = customers.Peek();
            yield return new WaitForSeconds(processTime);

            customers.Dequeue();
            currentCustomer.DonePaying();

            currentAvailableStandingIndex--;
            currentAvailableStandingIndex = Mathf.Max(currentAvailableStandingIndex, 0);

            int i = 0;
            foreach (CustomerAI customer in customers)
            {
                if (i >= standPosition.Length) break; // Tránh lỗi out of bounds
                NavMeshAgent agent = customer.GetComponent<NavMeshAgent>();

                if (agent != null)
                {
                    agent.SetDestination(standPosition[i].position);
                }

                i++;
            }

        }
        processCoroutine = null;
    }

    public void Upgrade()
    {
       
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (currentUpgradeIndex + 1 >= processTimeUpgradeMileStones.Length) return;

        UpgradeUI.instance.ShowUpgradePanel(name, "Process Time", processTime, processTimeUpgradeMileStones[currentUpgradeIndex + 1], OnUpgraded);
    }

    public void OnUpgraded()
    {
        if (currentUpgradeIndex + 1 >= processTimeUpgradeMileStones.Length) return;
        currentUpgradeIndex++;
        processTime = processTimeUpgradeMileStones[currentUpgradeIndex];
    }
}
