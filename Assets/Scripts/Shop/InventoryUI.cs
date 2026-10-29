using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

/// <summary>
/// Shows the player's owned cosmetics and lets them equip or unequip each one.
/// Toggled with the toggle key (I by default).
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject emptyLabel;
    [SerializeField] private Key toggleKey = Key.I;

    private readonly List<InventoryItemView> views = new();

    private PlayerInventory inventory;
    private PlayerEquipment equipment;
    private InventoryItemView.Factory itemViewFactory;

    [Inject]
    private void Construct(PlayerInventory inventory, PlayerEquipment equipment, InventoryItemView.Factory itemViewFactory)
    {
        this.inventory = inventory;
        this.equipment = equipment;
        this.itemViewFactory = itemViewFactory;
    }

    public bool IsOpen => panel.activeSelf;

    private void OnEnable()
    {
        inventory.ItemAdded += OnItemAdded;
        inventory.ItemRemoved += OnItemRemoved;
        equipment.EquipmentChanged += OnEquipmentChanged;
    }

    private void OnDisable()
    {
        inventory.ItemAdded -= OnItemAdded;
        inventory.ItemRemoved -= OnItemRemoved;
        equipment.EquipmentChanged -= OnEquipmentChanged;
    }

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
        views.Clear();

        foreach (var item in inventory.OwnedItems)
            AddView(item);

        UpdateEmptyLabel();
    }

    private void OnItemAdded(CosmeticItem item)
    {
        AddView(item);
        UpdateEmptyLabel();
    }

    private void OnItemRemoved(CosmeticItem item)
    {
        var view = views.Find(v => v.Item == item);
        if (view == null)
            return;

        views.Remove(view);
        Destroy(view.gameObject);
        UpdateEmptyLabel();
    }

    private void OnEquipmentChanged(CosmeticType type)
    {
        foreach (var view in views)
            if (view.Item.Type == type)
                view.Refresh(equipment.IsEquipped(view.Item));
    }

    private void ToggleEquip(CosmeticItem item)
    {
        if (equipment.IsEquipped(item))
            equipment.Unequip(item.Type);
        else
            equipment.Equip(item);
    }

    private void AddView(CosmeticItem item)
    {
        var view = itemViewFactory.Create();
        view.transform.SetParent(itemContainer, false);
        view.Setup(item, ToggleEquip);
        view.Refresh(equipment.IsEquipped(item));
        views.Add(view);
    }

    private void UpdateEmptyLabel() => emptyLabel.SetActive(inventory.OwnedItems.Count == 0);
}
