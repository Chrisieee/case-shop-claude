using UnityEngine;
using Zenject;

/// <summary>
/// Binds the player's wallet, inventory and equipment plus the item view factories for the shop scene.
/// Starting gems and starting items are configured here.
/// </summary>
public class ShopInstaller : MonoInstaller
{
    [SerializeField] private PlayerWallet.Settings walletSettings = new();
    [SerializeField] private PlayerInventory.Settings inventorySettings = new();

    [Header("Prefabs")]
    [SerializeField] private ShopItemView shopItemViewPrefab;
    [SerializeField] private InventoryItemView inventoryItemViewPrefab;
    [SerializeField] private EquipmentSlotView equipmentSlotViewPrefab;

    public override void InstallBindings()
    {
        Container.BindInstance(walletSettings);
        Container.BindInstance(inventorySettings);

        Container.Bind<PlayerWallet>().AsSingle();
        Container.Bind<PlayerInventory>().AsSingle();
        Container.Bind<PlayerEquipment>().AsSingle().NonLazy();
        Container.Bind<PurchaseHistory>().AsSingle();

        Container.BindFactory<ShopItemView, ShopItemView.Factory>().FromComponentInNewPrefab(shopItemViewPrefab);
        Container.BindFactory<InventoryItemView, InventoryItemView.Factory>().FromComponentInNewPrefab(inventoryItemViewPrefab);
        Container.BindFactory<EquipmentSlotView, EquipmentSlotView.Factory>().FromComponentInNewPrefab(equipmentSlotViewPrefab);
    }
}
