using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InventoryItemView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text nameLabel;
    [SerializeField] private Text typeLabel;

    public void Setup(CosmeticItem item)
    {
        CosmeticIcon.Apply(iconImage, item);
        nameLabel.text = item.DisplayName;
        typeLabel.text = item.Type.ToString();
    }

    public class Factory : PlaceholderFactory<InventoryItemView> { }
}
