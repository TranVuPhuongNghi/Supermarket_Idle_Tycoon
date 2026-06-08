using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyCollectHandler : IFlyArrivalHandler
{
    private PlayerMoney playerMoney;
    private int value;

    public MoneyCollectHandler(PlayerMoney _playerMoney, int _value)
    {
        this.playerMoney = _playerMoney;
        this.value = _value;
    }

    public void OnArrived(FlyingObject obj)
    {
        playerMoney.AddMoney(value);
        GameObject.Destroy(obj.gameObject);
    }
}
