using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyCollector : MonoBehaviour
{
    [SerializeField] private float headOffset = 0.5f;
    [SerializeField] private float customScale = 20f;
    private PlayerMoney playerMoney;

    private void Awake()
    {
        playerMoney = GetComponent<PlayerMoney>();
        Debug.Log($"[MoneyCollector] Awake on {gameObject.name}");

        if (playerMoney == null)
        {
            Debug.LogError("[MoneyCollector] ❌ PlayerMoney NOT FOUND!");
            playerMoney = GetComponentInParent<PlayerMoney>();

            if (playerMoney == null)
            {
                Debug.Log("[MoneyCollector] ✅ PlayerMoney found");
                playerMoney = GetComponentInChildren<PlayerMoney>();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        MoneyPile moneyPile = other.GetComponent<MoneyPile>();
        if (moneyPile == null)
        {
            moneyPile = other.GetComponentInParent<MoneyPile>();
            if (moneyPile == null)
            {
                moneyPile = other.GetComponentInChildren<MoneyPile>();
            }
        }

        if (moneyPile != null)
        {
            moneyPile.BeginCollecting(playerMoney, transform, headOffset, customScale);
        }
    }
}
