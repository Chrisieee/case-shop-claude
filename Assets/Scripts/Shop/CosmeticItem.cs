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

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public CosmeticType Type => type;
    public int Price => price;
    public Sprite Icon => icon;
}
