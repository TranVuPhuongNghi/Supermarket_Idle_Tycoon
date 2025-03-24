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

    private int currentBuyValue = 0;

    public enum State
    {
        None,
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
        currentAnimation = "";
        state = State.None;
        currentBuyValue = 0;
        ChangeState(State.Browsing);
        StartCoroutine(StateMachine());
    }

    private void OnEnable()
    {
        idleTimer = idleCooldown;
        state = State.None;
        currentAnimation = "";
        currentBuyValue = 0;
        if (animator != null)
            ChangeState(State.Browsing);
        StartCoroutine(StateMachine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator StateMachine()
    {
        while (true)
        {
            switch (state)
            {
                case State.Browsing:
                    yield return StartCoroutine(Browsing());
                    ChangeState(State.Picking);
                    break;
                case State.Picking:
                    yield return StartCoroutine(Picking());
                    ChangeState(State.Paying);
                    break;
                case State.Paying:
                    yield return StartCoroutine(Paying());
                    break;
                case State.Exiting:
                    yield return StartCoroutine(Exiting());
                    break;
            }
            yield return null;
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
        if (newState == state) return;
        state = newState;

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

    }

    IEnumerator Browsing()
    {
        if (!agent.hasPath)
        {
            currentDestination = destinations[Random.Range(0, destinations.Length)];
            agent.SetDestination(currentDestination.position);
        }

        while (agent.pathPending) yield return null;
        //Khi agent đến vị trí thì chuyển sang Picking
        while (agent.remainingDistance > agent.stoppingDistance) yield return null;
    }

    IEnumerator Picking()
    {
        Vector3 lookAtPosition = (currentDestination.position - transform.position).normalized;
        lookAtPosition.y = 0;
        yield return StartCoroutine(LookAt(lookAtPosition));

        yield return new WaitForSeconds(2f);

        currentBuyValue += Random.Range(10, 50);
    }

    IEnumerator Paying()
    {
        while (!agent.hasPath && currentCashier == null)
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
                yield return null;
            }

            yield return null;

            if (currentCashier == null)
            {
                Debug.LogWarning("Không tìm thấy quầy tính tiền khả dụng cho " + gameObject.name);
            }
        }

        while (agent.pathPending) yield return null;

        while (agent.remainingDistance > agent.stoppingDistance) yield return null;

        currentCashier.StartProcess(this);
        Vector3 lookAtPosition = (currentCashier.transform.position - transform.position).normalized;
        lookAtPosition.y = 0;
        yield return StartCoroutine(LookAt(lookAtPosition));
        ChangeAnimation("Idle");
    }

    public void DonePaying()
    {
        ChangeState(State.Exiting);
        MoneyManager.instance.AddMoney(currentBuyValue);
        currentCashier = null;
    }

    IEnumerator Exiting()
    {
        //Di chuyển ra khỏi cửa
        if (!agent.hasPath)
        {
            agent.SetDestination(doorDestination.position);
        }

        while (agent.pathPending) yield return null;
        while (agent.remainingDistance > agent.stoppingDistance) yield return null;

        CustomerPool.instance.PoolCustomer(gameObject);
        //PoolThisObject

    }

    IEnumerator LookAt(Vector3 lookAtPosition)
    {
        agent.updateRotation = false;
        Quaternion rotation = Quaternion.LookRotation(lookAtPosition);

        while (Quaternion.Angle(transform.rotation, rotation) > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 5 * Time.deltaTime);
            yield return null;
        }
        agent.updateRotation = true;
    }
}
