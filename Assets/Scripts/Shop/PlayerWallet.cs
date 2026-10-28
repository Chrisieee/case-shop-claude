using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField, Min(0)] private int gems = 500;

    public int Gems => gems;

    public event Action<int> GemsChanged;

    public bool CanAfford(int amount) => gems >= amount;

    public bool TrySpend(int amount)
    {
        if (amount < 0 || !CanAfford(amount))
            return false;

        gems -= amount;
        GemsChanged?.Invoke(gems);
        return true;
    }

    public void AddGems(int amount)
    {
        if (amount <= 0)
            return;

        gems += amount;
        GemsChanged?.Invoke(gems);
    }
}
