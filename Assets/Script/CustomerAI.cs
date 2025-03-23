using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CustomerAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    private Transform currentDestination;

    public Transform[] destinations;
    public Transform doorDestination;

    public float idleCooldown;
    public float idleTimer;

    public string currentAnimation;

    private Cashier currentCashier;
    public int currentSubscribeSlotIndex;

    public enum State
    {
        Browsing,
        Picking,
        Paying,
        Exiting,
    }

    public State state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>(); 
        idleTimer = idleCooldown;
        ChangeState(State.Browsing);
    }

    private void OnEnable()
    {
        idleTimer = idleCooldown;
        if(animator != null) 
        ChangeState(State.Browsing);
    }

    // Update is called once per frame
    void Update()
    {
        HandleState();
    }

    void HandleState()
    {
        switch (state)
        {
            case State.Browsing:
                Browsing();
                break;
            case State.Picking:
                Picking();
                break;
            case State.Paying:
                Paying();
                break;
            case State.Exiting:
                Exiting();
                break;
        }
    }

    void ChangeAnimation(string newAnim)
    {
        if (newAnim == currentAnimation) return;
        currentAnimation = newAnim;
        animator.CrossFade(currentAnimation, 0.2f);
    }

    void ChangeState(State newState)
    {
        switch (newState)
        {
            case State.Browsing:
                ChangeAnimation("Walk");
                break;
            case State.Picking:
                ChangeAnimation("Idle");
                idleTimer = idleCooldown;
                break;
            case State.Paying:
                ChangeAnimation("Walk");
                idleTimer = idleCooldown;
                break;
            case State.Exiting:
                ChangeAnimation("Walk");
                break;
        }

        if (newState != state)
        {
            state = newState;
        }
    }

    void Browsing()
    {
        if (!agent.hasPath)
        {
            currentDestination = destinations[Random.Range(0, destinations.Length)];
            agent.SetDestination(currentDestination.position);
        }

        if (agent.pathPending) return;
        //Khi agent đến vị trí thì chuyển sang Picking
        if (agent.remainingDistance < agent.stoppingDistance) ChangeState(State.Picking);
    }

    void Picking()
    {
        //Đứng im một vài giây thì chuyển sang Paying
        if (idleTimer > 0)
        {
            idleTimer -= Time.deltaTime;
            agent.updateRotation = false;
            Vector3 lookAtPosition = (currentDestination.position - transform.position).normalized;
            lookAtPosition.y = 0;
            LookAt(lookAtPosition);
        }
        else
        {
            agent.updateRotation = true;
            ChangeState(State.Paying);
        }
    }

    void Paying()
    {
        if (!agent.hasPath && currentCashier == null)
        {
            int retryCount = 0;
            const int maxRetries = 5; // Giới hạn số lần thử để tránh vô hạn

            while (retryCount < maxRetries)
            {
                currentCashier = CashierManager.instance.GetAvailableCashier();
                if (currentCashier != null)
                {
                    currentSubscribeSlotIndex = currentCashier.currentAvailableStandingIndex;
                    if (currentSubscribeSlotIndex < currentCashier.standPosition.Length)
                    {
                        Transform standingPosition = currentCashier.standPosition[currentSubscribeSlotIndex];
                        Debug.Log(standingPosition + " Đăng ký bởi " + gameObject.name);
                        currentCashier.SubscribeSlot();
                        agent.SetDestination(standingPosition.position);
                        break;
                    }
                }
                retryCount++;
            }

            if (currentCashier == null)
            {
                Debug.LogWarning("Không tìm thấy quầy tính tiền khả dụng cho " + gameObject.name);
            }
        }

        if (agent.pathPending) return;
        if (agent.remainingDistance < agent.stoppingDistance)
        {
            currentCashier.StartProcess(this);
            Vector3 lookAtPosition = (currentCashier.transform.position - transform.position).normalized;
            lookAtPosition.y = 0;
            LookAt(lookAtPosition);
            ChangeAnimation("Idle");
        }
    }

    public void DonePaying()
    {
        ChangeState(State.Exiting);
        currentCashier = null;
    }

    void Exiting()
    {
        //Di chuyển ra khỏi cửa
        if (!agent.hasPath)
        {
            agent.SetDestination(doorDestination.position);
        }

        if (agent.pathPending) return;
        if (agent.remainingDistance < agent.stoppingDistance)
        {
            CustomerPool.instance.PoolCustomer(gameObject);
            //PoolThisObject
        }
    }

    void LookAt(Vector3 lookAtPosition)
    {
        Quaternion rotation = Quaternion.LookRotation(lookAtPosition);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 5 * Time.deltaTime);
    }
}
