using UnityEngine;
using UnityEngine.UI;

public static class CosmeticIcon
{
    /// <summary>
    /// Shows the item's icon, or the item's placeholder color when no icon is assigned.
    /// </summary>
    public static void Apply(Image image, CosmeticItem item)
    {
        image.sprite = item.Icon;
        image.color = item.Icon != null ? Color.white : item.PlaceholderColor;
    }
}
