using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory
{
    [Serializable]
    public class Settings
    {
        [SerializeField] private List<CosmeticItem> startingItems = new();

        public IReadOnlyList<CosmeticItem> StartingItems => startingItems;
    }

    private readonly List<CosmeticItem> ownedItems = new();

    public PlayerInventory(Settings settings)
    {
        foreach (var item in settings.StartingItems)
            if (item != null && !Owns(item))
                ownedItems.Add(item);
    }

    public IReadOnlyList<CosmeticItem> OwnedItems => ownedItems;

    public event Action<CosmeticItem> ItemAdded;

    public event Action<CosmeticItem> ItemRemoved;

    public bool Owns(CosmeticItem item) => ownedItems.Contains(item);

    public bool Add(CosmeticItem item)
    {
        if (item == null || Owns(item))
            return false;

        ownedItems.Add(item);
        ItemAdded?.Invoke(item);
        return true;
    }

    public Memento CreateMemento() => new Snapshot(ownedItems);

    /// <summary>
    /// Brings the owned items back to the snapshot, raising ItemRemoved and ItemAdded for each difference.
    /// </summary>
    public void Restore(Memento memento)
    {
        var snapshot = (Snapshot)memento;

        for (int i = ownedItems.Count - 1; i >= 0; i--)
        {
            var item = ownedItems[i];
            if (snapshot.Items.Contains(item))
                continue;

            ownedItems.RemoveAt(i);
            ItemRemoved?.Invoke(item);
        }

        foreach (var item in snapshot.Items)
            Add(item);
    }

    /// <summary>
    /// Opaque snapshot of the inventory; only the inventory can read what is inside.
    /// </summary>
    public abstract class Memento { }

    private sealed class Snapshot : Memento
    {
        public Snapshot(IEnumerable<CosmeticItem> items) => Items = new List<CosmeticItem>(items);

        public List<CosmeticItem> Items { get; }
    }
}
