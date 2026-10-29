using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class EquipmentSlotView : MonoBehaviour
{
    private static readonly Color EmptyIconColor = new(1f, 1f, 1f, 0.08f);

    [SerializeField] private Image iconImage;
    [SerializeField] private Text typeLabel;
    [SerializeField] private Text nameLabel;
    [SerializeField] private Button unequipButton;

    public CosmeticType Type { get; private set; }

    public void Setup(CosmeticType type, Action<CosmeticType> onUnequip)
    {
        Type = type;
        typeLabel.text = type.ToString();

        unequipButton.onClick.RemoveAllListeners();
        unequipButton.onClick.AddListener(() => onUnequip(type));
    }

    /// <summary>
    /// Shows the equipped item, or an empty slot when item is null.
    /// </summary>
    public void Refresh(CosmeticItem item)
    {
        if (item != null)
        {
            CosmeticIcon.Apply(iconImage, item);
            nameLabel.text = item.DisplayName;
        }
        else
        {
            iconImage.sprite = null;
            iconImage.color = EmptyIconColor;
            nameLabel.text = "Empty";
        }

        unequipButton.gameObject.SetActive(item != null);
    }

    public class Factory : PlaceholderFactory<EquipmentSlotView> { }
}
