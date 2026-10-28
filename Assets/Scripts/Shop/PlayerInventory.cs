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

    public bool Owns(CosmeticItem item) => ownedItems.Contains(item);

    public bool Add(CosmeticItem item)
    {
        if (item == null || Owns(item))
            return false;

        ownedItems.Add(item);
        ItemAdded?.Invoke(item);
        return true;
    }
}
