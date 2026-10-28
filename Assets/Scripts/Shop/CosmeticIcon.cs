using UnityEngine;
using UnityEngine.UI;

public static class CosmeticIcon
{
    /// <summary>
    /// Shows the item's icon, or a colored placeholder per type when no icon is assigned.
    /// </summary>
    public static void Apply(Image image, CosmeticItem item)
    {
        image.sprite = item.Icon;
        image.color = item.Icon != null ? Color.white : PlaceholderColor(item.Type);
    }

    private static Color PlaceholderColor(CosmeticType type) => type switch
    {
        CosmeticType.Hat => new Color(0.95f, 0.65f, 0.25f),
        CosmeticType.Pet => new Color(0.45f, 0.8f, 0.45f),
        CosmeticType.Skin => new Color(0.45f, 0.6f, 0.95f),
        _ => Color.gray
    };
}
