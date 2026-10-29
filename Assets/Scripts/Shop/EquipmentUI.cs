using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

/// <summary>
/// Shows one slot per cosmetic type with the item the player has equipped in it.
/// Toggled with the toggle key (Tab by default).
/// </summary>
public class EquipmentUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private Key toggleKey = Key.Tab;

    private readonly Dictionary<CosmeticType, EquipmentSlotView> slots = new();

    private PlayerEquipment equipment;
    private EquipmentSlotView.Factory slotViewFactory;

    [Inject]
    private void Construct(PlayerEquipment equipment, EquipmentSlotView.Factory slotViewFactory)
    {
        this.equipment = equipment;
        this.slotViewFactory = slotViewFactory;
    }

    public bool IsOpen => panel.activeSelf;

    private void OnEnable() => equipment.EquipmentChanged += OnEquipmentChanged;

    private void OnDisable() => equipment.EquipmentChanged -= OnEquipmentChanged;

    private void Start()
    {
        BuildSlots();
        SetOpen(false);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard[toggleKey].wasPressedThisFrame)
            SetOpen(!IsOpen);
    }

    public void SetOpen(bool open) => panel.SetActive(open);

    private void BuildSlots()
    {
        foreach (Transform child in slotContainer)
            Destroy(child.gameObject);
        slots.Clear();

        foreach (CosmeticType type in Enum.GetValues(typeof(CosmeticType)))
        {
            var slot = slotViewFactory.Create();
            slot.transform.SetParent(slotContainer, false);
            slot.Setup(type, slotType => equipment.Unequip(slotType));
            slot.Refresh(equipment.GetEquipped(type));
            slots[type] = slot;
        }
    }

    private void OnEquipmentChanged(CosmeticType type)
    {
        if (slots.TryGetValue(type, out var slot))
            slot.Refresh(equipment.GetEquipped(type));
    }
}
