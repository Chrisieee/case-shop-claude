using System;
using System.Collections.Generic;

/// <summary>
/// The cosmetics the player is wearing: at most one owned item per cosmetic type.
/// </summary>
public class PlayerEquipment
{
    private readonly Dictionary<CosmeticType, CosmeticItem> equipped = new();
    private readonly PlayerInventory inventory;

    public PlayerEquipment(PlayerInventory inventory)
    {
        this.inventory = inventory;
        inventory.ItemRemoved += OnItemRemoved;
    }

    /// <summary>
    /// Raised with the slot's type whenever an item is equipped into or removed from it.
    /// </summary>
    public event Action<CosmeticType> EquipmentChanged;

    /// <summary>
    /// The item equipped in the given slot, or null when the slot is empty.
    /// </summary>
    public CosmeticItem GetEquipped(CosmeticType type) => equipped.TryGetValue(type, out var item) ? item : null;

    public bool IsEquipped(CosmeticItem item) => item != null && GetEquipped(item.Type) == item;

    /// <summary>
    /// Equips an owned item, replacing whatever was in its slot.
    /// </summary>
    public bool Equip(CosmeticItem item)
    {
        if (item == null || !inventory.Owns(item) || IsEquipped(item))
            return false;

        equipped[item.Type] = item;
        EquipmentChanged?.Invoke(item.Type);
        return true;
    }

    public bool Unequip(CosmeticType type)
    {
        if (!equipped.Remove(type))
            return false;

        EquipmentChanged?.Invoke(type);
        return true;
    }

    // Only owned items can be worn, so an item that leaves the inventory (e.g. an undone purchase) comes off too.
    private void OnItemRemoved(CosmeticItem item)
    {
        if (IsEquipped(item))
            Unequip(item.Type);
    }
}
