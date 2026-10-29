using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InventoryItemView : MonoBehaviour
{
    private static readonly Color EquipColor = new(0.3f, 0.75f, 0.45f);
    private static readonly Color UnequipColor = new(0.55f, 0.45f, 0.6f);

    [SerializeField] private Image iconImage;
    [SerializeField] private Text nameLabel;
    [SerializeField] private Text typeLabel;
    [SerializeField] private Button equipButton;
    [SerializeField] private Text equipLabel;

    public CosmeticItem Item { get; private set; }

    public void Setup(CosmeticItem item, Action<CosmeticItem> onToggleEquip)
    {
        Item = item;
        CosmeticIcon.Apply(iconImage, item);
        nameLabel.text = item.DisplayName;
        typeLabel.text = item.Type.ToString();

        equipButton.onClick.RemoveAllListeners();
        equipButton.onClick.AddListener(() => onToggleEquip(item));
    }

    public void Refresh(bool equipped)
    {
        equipLabel.text = equipped ? "Unequip" : "Equip";
        equipButton.image.color = equipped ? UnequipColor : EquipColor;
    }

    public class Factory : PlaceholderFactory<InventoryItemView> { }
}
