using UnityEngine;

/// <summary>
/// Strategy for reducing an item's price. Each subclass is one way of giving a discount;
/// create assets of them and assign one to a cosmetic's Discount field.
/// </summary>
public abstract class DiscountStrategy : ScriptableObject
{
    /// <summary>
    /// Returns the discounted price. Never returns less than zero.
    /// </summary>
    public abstract int Apply(int price);

    /// <summary>
    /// Short text shown in the shop, e.g. "-20%" or "-50 gems".
    /// </summary>
    public abstract string Label { get; }
}
