using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Shows the player's owned cosmetics. Toggled with the toggle key (I by default).
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private GameObject panel;
    [SerializeField] private InventoryItemView itemViewPrefab;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject emptyLabel;
    [SerializeField] private Key toggleKey = Key.I;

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

    private void AddView(CosmeticItem item) => Instantiate(itemViewPrefab, itemContainer).Setup(item);

    private void UpdateEmptyLabel() => emptyLabel.SetActive(inventory.OwnedItems.Count == 0);
}
