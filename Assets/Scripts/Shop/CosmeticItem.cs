using UnityEngine;

/// <summary>
/// A cosmetic that can be sold in the shop. Create new ones via Assets > Create > Shop > Cosmetic Item.
/// </summary>
[CreateAssetMenu(fileName = "NewCosmetic", menuName = "Shop/Cosmetic Item")]
public class CosmeticItem : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private CosmeticType type;
    [SerializeField, Min(0)] private int price = 100;
    [SerializeField] private Sprite icon;
    [Tooltip("Optional. Leave empty to sell at full price.")]
    [SerializeField] private DiscountStrategy discount;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public CosmeticType Type => type;
    public Sprite Icon => icon;
    public DiscountStrategy Discount => discount;
    public bool HasDiscount => discount != null;

    /// <summary>
    /// The price before any discount.
    /// </summary>
    public int BasePrice => price;

    /// <summary>
    /// The price the player pays, with the discount strategy applied.
    /// </summary>
    public int Price => HasDiscount ? discount.Apply(price) : price;
}
