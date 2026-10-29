using UnityEngine;

/// <summary>
/// A hat the player wears on their head.
/// </summary>
[CreateAssetMenu(fileName = "Hat_New", menuName = "Shop/Cosmetics/Hat")]
public class HatItem : CosmeticItem
{
    public override CosmeticType Type => CosmeticType.Hat;

    public override Color PlaceholderColor => new(0.95f, 0.65f, 0.25f);
}
