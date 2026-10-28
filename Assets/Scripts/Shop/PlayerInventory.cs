using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private List<CosmeticItem> ownedItems = new();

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
