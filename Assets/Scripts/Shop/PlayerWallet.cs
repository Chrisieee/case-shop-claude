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

    public Memento CreateMemento() => new Snapshot(gems);

    public void Restore(Memento memento)
    {
        var snapshot = (Snapshot)memento;
        if (snapshot.Gems == gems)
            return;

        gems = snapshot.Gems;
        GemsChanged?.Invoke(gems);
    }

    /// <summary>
    /// Opaque snapshot of the wallet; only the wallet can read what is inside.
    /// </summary>
    public abstract class Memento { }

    private sealed class Snapshot : Memento
    {
        public Snapshot(int gems) => Gems = gems;

        public int Gems { get; }
    }
}
