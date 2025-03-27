using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CustomerAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    private Transform currentDestination;

    public List<Transform> destinations = new List<Transform>();
    public Transform doorDestination;
    public Transform basketPosition;

    public float idleCooldown;
    public float idleTimer;

    public string currentAnimation;

    private Cashier currentCashier;
    public int currentSubscribeSlotIndex;

    private int currentBuyValue = 0;

    public float arrivalTime;
    public bool isSubscribed;
    private int currentStandIndex = -1;

    public GameObject emptyBasket;
    public GameObject fullBasket;

    public enum State
    {
        None,
        GetBasket,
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
        emptyBasket.SetActive(false);
        fullBasket.SetActive(false);
        ChangeState(State.GetBasket);
        StartCoroutine(StateMachine());
    }

    private void OnEnable()
    {
        idleTimer = idleCooldown;
        state = State.None;
        currentAnimation = "";
        currentBuyValue = 0;
        emptyBasket.SetActive(false);
        fullBasket.SetActive(false);
        if (animator != null)
            ChangeState(State.GetBasket);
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
                case State.GetBasket:
                    yield return StartCoroutine(GetBasket());
                    break;
                case State.Browsing:
                    yield return StartCoroutine(Browsing());
                    break;
                case State.Picking:
                    yield return StartCoroutine(Picking());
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
                isSubscribed = false;
                break;
        }

    }

    IEnumerator GetBasket()
    {
        if (!agent.hasPath) agent.SetDestination(basketPosition.position);
        while(agent.pathPending) yield return null;
        while(agent.remainingDistance > agent.stoppingDistance) yield return null;
        yield return new WaitForSeconds(0.2f);
        emptyBasket.SetActive(true);
        ChangeState(State.Browsing);
    }

    IEnumerator Browsing()
    {
        if (!agent.hasPath)
        {
            currentDestination = destinations[Random.Range(0, destinations.Count)];
            agent.SetDestination(currentDestination.position);
        }

        while (agent.pathPending) yield return null;
        //Khi agent đến vị trí thì chuyển sang Picking
        while (agent.remainingDistance > agent.stoppingDistance) yield return null;
        ChangeState(State.Picking);
    }

    IEnumerator Picking()
    {
        Vector3 lookAtPosition = (currentDestination.position - transform.position).normalized;
        lookAtPosition.y = 0;
        yield return StartCoroutine(LookAt(lookAtPosition));

        yield return new WaitForSeconds(2f);

        emptyBasket.SetActive(false);
        fullBasket.SetActive(true);
        currentBuyValue += Random.Range(10, 50);
        ChangeState(State.Paying);
    }

    IEnumerator Paying()
    {
        while (!isSubscribed) // Lặp cho đến khi đăng ký slot thành công
        {
            currentCashier = CashierManager.instance.GetBestCashier(transform);

            if (currentCashier == null)
            {
                ChangeAnimation("Idle");
                yield return new WaitForSeconds(2f); // Đợi rồi thử lại
                yield break;
            }

            currentStandIndex = currentCashier.SubscribeSlot(this);
            if (currentStandIndex == -1)
            {
                ChangeAnimation("Idle");
                yield return new WaitForSeconds(2f); // Đợi rồi thử tìm quầy khác
                isSubscribed = false;
                yield break;
            }

            isSubscribed = true; // Đánh dấu đã đăng ký thành công
            Transform currentStandPosition = currentCashier.standPosition[currentStandIndex];

            if (!agent.hasPath) agent.SetDestination(currentStandPosition.position);

            while (agent.pathPending) yield return null;
            while (agent.remainingDistance > agent.stoppingDistance) yield return null;


            //Tới đây thì vì lý do nào đó mà currentCashier có thể lại bị null dù đã chắc chắn đăng ký ở khúc trên rồi

            arrivalTime = Time.time; // Ghi lại thời gian đến quầy
            currentCashier.StartProcess(this);

            Vector3 lookAtPosition = (currentCashier.transform.position - transform.position).normalized;
            lookAtPosition.y = 0;
            yield return StartCoroutine(LookAt(lookAtPosition));
            ChangeAnimation("Idle");
        }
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
