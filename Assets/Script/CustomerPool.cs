using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CustomerPool : MonoBehaviour
{
    public static CustomerPool instance;
    public Queue<GameObject> customerQueue = new Queue<GameObject>();
    public List<GameObject> customerPrefabs = new List<GameObject>();
    public Transform spawnPosition;
    public int maxCustomerCount;
    public int activeCustomerCount;

    public List<Transform> destinations = new List<Transform>();
    public Transform doorDestination;
    public Transform basketPosition;

    public float cooldownSpawn;

    NavMeshHit hit;
    float maxDistance = 5f; // Bán kính tìm kiếm gần NavMesh


    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject go = null;
            if (NavMesh.SamplePosition(spawnPosition.position, out hit, maxDistance, NavMesh.AllAreas))
            {
                go = Instantiate(customerPrefabs[Random.Range(0, customerPrefabs.Count)], hit.position, Quaternion.identity);
            }
            else
            {
                Debug.LogError("Không tìm thấy NavMesh gần vị trí spawn!");
                return;
            }
            CustomerAI customerAI = go.GetComponent<CustomerAI>();
            customerAI.destinations = destinations;
            customerAI.doorDestination = doorDestination;
            customerAI.basketPosition = basketPosition;
            customerQueue.Enqueue(go);
            go.SetActive(false);
        }

        InvokeRepeating(nameof(SpawnCustomer), 2f, cooldownSpawn);
    }

    void SpawnCustomer()
    {
        if (activeCustomerCount + 1 > maxCustomerCount) return;

        GameObject go = null;
        if (customerQueue.Count > 0)
        {
            go = customerQueue.Dequeue();
            go.transform.position = spawnPosition.position;
            go.SetActive(true);
        }
        else
        {
            if (NavMesh.SamplePosition(spawnPosition.position, out hit, maxDistance, NavMesh.AllAreas))
            {
                go = Instantiate(customerPrefabs[Random.Range(0, customerPrefabs.Count)], hit.position, Quaternion.identity);
            }
        }
        activeCustomerCount++;
        CustomerAI customerAI = go.GetComponent<CustomerAI>();
        customerAI.destinations = destinations;
        customerAI.doorDestination = doorDestination;
        customerAI.basketPosition = basketPosition;
    }

    public void PoolCustomer(GameObject customer)
    {
        customerQueue.Enqueue(customer);
        customer.SetActive(false);
        activeCustomerCount--;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateDestination(List<Transform> newDestinations)
    {
        destinations.AddRange(newDestinations);
    }
}
