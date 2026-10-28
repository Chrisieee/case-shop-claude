using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ShopItemView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text nameLabel;
    [SerializeField] private Text typeLabel;
    [SerializeField] private Button buyButton;
    [SerializeField] private Text buyLabel;

    public CosmeticItem Item { get; private set; }

    public void Setup(CosmeticItem item, Action<CosmeticItem> onBuy)
    {
        Item = item;
        CosmeticIcon.Apply(iconImage, item);
        nameLabel.text = item.DisplayName;
        typeLabel.text = item.Type.ToString();

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => onBuy(item));
    }

    public void Refresh(bool owned, bool affordable)
    {
        buyButton.interactable = !owned && affordable;
        buyLabel.text = owned ? "Owned" : $"{Item.Price} gems";
    }

    public class Factory : PlaceholderFactory<ShopItemView> { }
}
