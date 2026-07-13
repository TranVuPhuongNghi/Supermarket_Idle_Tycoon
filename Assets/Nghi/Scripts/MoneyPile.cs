using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MoneyPile : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private MoneyStack moneyStackPrefab;
    [SerializeField] private int totalMoney = 50; // Tổng giá trị $ của MoneyPile
    [SerializeField] private float collectInterval = 0.5f;
    [SerializeField] private float dropDownDuration = 0.4f;
    [SerializeField] private ObjectSpawner objectSpawner;

    private readonly List<MoneyStack> moneyStacksList = new List<MoneyStack>();

    private Coroutine collectCoroutine;

    private PlayerMoney playerMoney;
    private Transform playerTransform;

    private void Start()
    {
        SpawnMoney(totalMoney);
    }

    public void SpawnMoney(int totalValue)
    {
        Debug.Log($"[MoneyPile] SpawnMoney total = {totalValue}");

        Clear();

        int stackValue = moneyStackPrefab.ValuePerStack;

        int stacksAmountToSpawn = totalValue / stackValue;

        Debug.Log($"[MoneyPile] Will spawn {stacksAmountToSpawn} stacks");


        List<GameObject> newStack = objectSpawner.SpawnMoneyPile(
            moneyStackPrefab.gameObject, stacksAmountToSpawn);

        foreach (var item in newStack)
        {
            MoneyStack stack = item.GetComponent<MoneyStack>();
            if (stack != null)
            {
                moneyStacksList.Add(stack);
            }
        }
    }

    public void Clear()
    {
        foreach (var item in moneyStacksList)
        {
            Destroy(item.gameObject);
        }

        moneyStacksList.Clear();
    }

    public void BeginCollecting(PlayerMoney _playerMoney, Transform _playerTransform, float headOffset, float customScale)
    {
        playerMoney = _playerMoney;
        playerTransform = _playerTransform;

        if (collectCoroutine == null)
        {
            collectCoroutine = StartCoroutine(CollectCoroutine(headOffset, customScale));
        }
    }

    public IEnumerator CollectCoroutine(float headOffset, float customScale)
    {
        while (moneyStacksList.Count > 0) //&& isPlayerInTrigger
        {
            // 1. Lấy phần tử ở đáy (index 0) ra để bay tới người chơi
            int topItemStackIndex = moneyStacksList.Count - 1;
            MoneyStack topMoneyStack = moneyStacksList[topItemStackIndex];
            moneyStacksList.RemoveAt(topItemStackIndex);

            if (topMoneyStack != null)
            {
                topMoneyStack.transform.parent = null;

                Vector3 offset = new Vector3(0, headOffset, 0);
                BaseFlyDestination destination = 
                    new FreeFlyDestination(playerTransform, offset, customScale);

                var handler = new ItemArrivalHandler<MoneyStack>(destination, money =>
                {
                    playerMoney.AddMoney(money.ValuePerStack);
                });

                topMoneyStack.FlyToDestination(destination, handler);
            } 

            DropStack();

            yield return new WaitForSeconds(collectInterval);
        }

        collectCoroutine = null;
    }

    public void DropStack()
    {
        for (int i = 0; i < moneyStacksList.Count; i++)
        {
            MoneyStack stack = moneyStacksList[i];
            stack.transform.DOKill(); // Cọc tiền đang Tween dở dang, kill để tránh xung đột vị trí
            // Tính toán tầng hiện tại của cọc tiền dựa trên số lượng tối đa mỗi tầng
            int layerIndex = i / objectSpawner.MaxPerLayer;
            // Tính toán vị trí Local Y đích mà cọc tiền CẦN PHẢI ĐẾN
            float targetY = layerIndex * objectSpawner.SpacingY;

            // Lấy vị trí hiện tại của cọc tiền để biết nên di chuyển từ đâu
            Vector3 currentLocalPos = stack.transform.localPosition;

            // Giữ nguyên X, Z trên Grid, chỉ tịnh tiến Y xuống tầng thích hợp
            Vector3 endValue = new Vector3(currentLocalPos.x, targetY, currentLocalPos.z);

            stack.transform.DOLocalMove(endValue, dropDownDuration)
                .SetEase(Ease.OutQuad)
                .SetLink(stack.gameObject);

            //stack.transform.DOLocalMoveY(targetY, dropDownDuration).SetEase(Ease.OutQuad);

            //Vector3 pos = stack.transform.localPosition;
            //// Di chuyển mượt mà vị trí Y của cọc tiền về targetY sử dụng hàm Lerp
            //pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * 5f);
            //// Gán lại vị trí đã tính toán cho cọc tiền
            //stack.transform.localPosition = pos;
        }
    }

}
