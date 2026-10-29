using UnityEngine;

/// <summary>
/// A cosmetic that can be sold in the shop. Each subclass is one kind of cosmetic;
/// create new ones via Assets > Create > Shop > Cosmetics.
/// </summary>
public abstract class CosmeticItem : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField, Min(0)] private int price = 100;
    [SerializeField] private Sprite icon;
    [Tooltip("Optional. Leave empty to sell at full price.")]
    [SerializeField] private DiscountStrategy discount;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public Sprite Icon => icon;
    public DiscountStrategy Discount => discount;
    public bool HasDiscount => discount != null;

    /// <summary>
    /// The equipment slot this cosmetic goes in.
    /// </summary>
    public abstract CosmeticType Type { get; }

    /// <summary>
    /// Color shown instead of the icon when no icon is assigned.
    /// </summary>
    public abstract Color PlaceholderColor { get; }

    /// <summary>
    /// The price before any discount.
    /// </summary>
    public int BasePrice => price;

    /// <summary>
    /// The price the player pays, with the discount strategy applied.
    /// </summary>
    public int Price => HasDiscount ? discount.Apply(price) : price;
}
