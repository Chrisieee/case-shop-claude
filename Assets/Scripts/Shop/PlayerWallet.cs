using System;
using UnityEngine;

public class PlayerWallet
{
    [Serializable]
    public class Settings
    {
        [SerializeField, Min(0)] private int startingGems = 500;

        public int StartingGems => startingGems;
    }

    private int gems;

    public PlayerWallet(Settings settings) => gems = settings.StartingGems;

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
