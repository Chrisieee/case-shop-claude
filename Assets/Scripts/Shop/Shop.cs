using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the cosmetics for sale and lets the player buy them with gems.
/// Add or remove cosmetics by editing the Items list in the inspector.
/// </summary>
public class Shop : MonoBehaviour
{
    [SerializeField] private List<CosmeticItem> items = new();

    [Header("Player")]
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private PlayerInventory inventory;

    [Header("UI")]
    [SerializeField] private ShopItemView itemViewPrefab;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private Text gemsLabel;

    private readonly List<ShopItemView> views = new();

    private void OnEnable()
    {
        wallet.GemsChanged += OnGemsChanged;
        inventory.ItemAdded += OnItemAdded;
    }

    private void OnDisable()
    {
        wallet.GemsChanged -= OnGemsChanged;
        inventory.ItemAdded -= OnItemAdded;
    }

    private void Start()
    {
        BuildItemViews();
        Refresh();
    }

    public bool TryPurchase(CosmeticItem item)
    {
        if (item == null || inventory.Owns(item))
            return false;

        if (!wallet.TrySpend(item.Price))
            return false;

        inventory.Add(item);
        return true;
    }

    private void BuildItemViews()
    {
        foreach (Transform child in itemContainer)
            Destroy(child.gameObject);
        views.Clear();

        foreach (var item in items)
        {
            if (item == null)
                continue;

            var view = Instantiate(itemViewPrefab, itemContainer);
            view.Setup(item, purchased => TryPurchase(purchased));
            views.Add(view);
        }
    }

    private void Refresh()
    {
        gemsLabel.text = $"Gems: {wallet.Gems}";

        foreach (var view in views)
            view.Refresh(inventory.Owns(view.Item), wallet.CanAfford(view.Item.Price));
    }

    private void OnGemsChanged(int gems) => Refresh();

    private void OnItemAdded(CosmeticItem item) => Refresh();
}
