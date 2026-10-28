using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

/// <summary>
/// Shows the player's owned cosmetics. Toggled with the toggle key (I by default).
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject emptyLabel;
    [SerializeField] private Key toggleKey = Key.I;

    private PlayerInventory inventory;
    private InventoryItemView.Factory itemViewFactory;

    [Inject]
    private void Construct(PlayerInventory inventory, InventoryItemView.Factory itemViewFactory)
    {
        this.inventory = inventory;
        this.itemViewFactory = itemViewFactory;
    }

    public bool IsOpen => panel.activeSelf;

    private void OnEnable() => inventory.ItemAdded += OnItemAdded;

    private void OnDisable() => inventory.ItemAdded -= OnItemAdded;

    private void Start()
    {
        Rebuild();
        SetOpen(false);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard[toggleKey].wasPressedThisFrame)
            SetOpen(!IsOpen);
    }

    public void SetOpen(bool open) => panel.SetActive(open);

    private void Rebuild()
    {
        foreach (Transform child in itemContainer)
            Destroy(child.gameObject);

        foreach (var item in inventory.OwnedItems)
            AddView(item);

        UpdateEmptyLabel();
    }

    private void OnItemAdded(CosmeticItem item)
    {
        AddView(item);
        UpdateEmptyLabel();
    }

    private void AddView(CosmeticItem item)
    {
        var view = itemViewFactory.Create();
        view.transform.SetParent(itemContainer, false);
        view.Setup(item);
    }

    private void UpdateEmptyLabel() => emptyLabel.SetActive(inventory.OwnedItems.Count == 0);
}
