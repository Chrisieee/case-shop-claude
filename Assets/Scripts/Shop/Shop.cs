using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

/// <summary>
/// Shows the cosmetics for sale and lets the player buy them with gems.
/// Add or remove cosmetics by editing the Items list in the inspector.
/// </summary>
public class Shop : MonoBehaviour
{
    [SerializeField] private List<CosmeticItem> items = new();

    [Header("UI")]
    [SerializeField] private Transform itemContainer;
    [SerializeField] private Text gemsLabel;
    [SerializeField] private Button undoButton;
    [SerializeField] private Text undoLabel;

    private readonly List<ShopItemView> views = new();

    private PlayerWallet wallet;
    private PlayerInventory inventory;
    private PurchaseHistory history;
    private ShopItemView.Factory itemViewFactory;

    [Inject]
    private void Construct(PlayerWallet wallet, PlayerInventory inventory, PurchaseHistory history, ShopItemView.Factory itemViewFactory)
    {
        this.wallet = wallet;
        this.inventory = inventory;
        this.history = history;
        this.itemViewFactory = itemViewFactory;
    }

    private void OnEnable()
    {
        wallet.GemsChanged += OnGemsChanged;
        inventory.ItemAdded += OnItemAdded;
        inventory.ItemRemoved += OnItemRemoved;
        history.Changed += Refresh;
    }

    private void OnDisable()
    {
        wallet.GemsChanged -= OnGemsChanged;
        inventory.ItemAdded -= OnItemAdded;
        inventory.ItemRemoved -= OnItemRemoved;
        history.Changed -= Refresh;
    }

    private void Start()
    {
        undoButton.onClick.AddListener(() => UndoLastPurchase());
        BuildItemViews();
        Refresh();
    }

    public bool TryPurchase(CosmeticItem item)
    {
        if (item == null || inventory.Owns(item))
            return false;

        var snapshot = history.Capture(item);
        if (!wallet.TrySpend(item.Price))
            return false;

        inventory.Add(item);
        history.Record(snapshot);
        return true;
    }

    public bool UndoLastPurchase() => history.Undo();

    private void BuildItemViews()
    {
        foreach (Transform child in itemContainer)
            Destroy(child.gameObject);
        views.Clear();

        foreach (var item in items)
        {
            if (item == null)
                continue;

            var view = itemViewFactory.Create();
            view.transform.SetParent(itemContainer, false);
            view.Setup(item, purchased => TryPurchase(purchased));
            views.Add(view);
        }
    }

    private void Refresh()
    {
        gemsLabel.text = $"Gems: {wallet.Gems}";

        foreach (var view in views)
            view.Refresh(inventory.Owns(view.Item), wallet.CanAfford(view.Item.Price));

        undoButton.interactable = history.CanUndo;
        undoLabel.text = history.CanUndo ? $"Undo {history.LastPurchase.DisplayName}" : "Undo";
    }

    private void OnGemsChanged(int gems) => Refresh();

    private void OnItemAdded(CosmeticItem item) => Refresh();

    private void OnItemRemoved(CosmeticItem item) => Refresh();
}
