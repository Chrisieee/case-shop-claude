using UnityEngine;

/// <summary>
/// A pet that follows the player around.
/// </summary>
[CreateAssetMenu(fileName = "Pet_New", menuName = "Shop/Cosmetics/Pet")]
public class PetItem : CosmeticItem
{
    public override CosmeticType Type => CosmeticType.Pet;

    public override Color PlaceholderColor => new(0.45f, 0.8f, 0.45f);
}
