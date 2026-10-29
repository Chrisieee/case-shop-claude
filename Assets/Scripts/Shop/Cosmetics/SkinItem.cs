using UnityEngine;

/// <summary>
/// A skin that changes the player's whole look.
/// </summary>
[CreateAssetMenu(fileName = "Skin_New", menuName = "Shop/Cosmetics/Skin")]
public class SkinItem : CosmeticItem
{
    public override CosmeticType Type => CosmeticType.Skin;

    public override Color PlaceholderColor => new(0.45f, 0.6f, 0.95f);
}
