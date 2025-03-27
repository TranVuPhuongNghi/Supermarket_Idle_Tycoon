using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CashierManager : MonoBehaviour
{
    public static CashierManager instance;
    public List<Cashier> cashiers = new List<Cashier>();

    private void Awake()
    {
        instance = this;
        cashiers.Clear();
    }

    public Cashier GetBestCashier(Transform customerPosition)
    {
        List<Cashier> availableCashiers = new List<Cashier>();
        foreach(Cashier c in cashiers)
        {
            if(c.isAvailable) 
                availableCashiers.Add(c);
        }

        if(availableCashiers.Count == 0)
        return null;

        Cashier bestCashier = availableCashiers.OrderBy(c => Vector3.Distance(c.transform.position, customerPosition.position))
                                               .ThenBy(c => c.currentAvailableStandingIndex)
                                               .First();
        return bestCashier;
    }

    public void UpdateCashier(Cashier newCashier)
    {
        cashiers.Add(newCashier);
    }
}
