using UnityEngine;

public class CashierManager : MonoBehaviour
{
    public static CashierManager instance;
    public Cashier[] cashiers;

    private void Awake()
    {
        instance = this;
    }

    public Cashier GetAvailableCashier()
    {
        foreach(Cashier c in cashiers)
        {
            if(c.isAvailable) return c;
        }
        return null;
    }
}
