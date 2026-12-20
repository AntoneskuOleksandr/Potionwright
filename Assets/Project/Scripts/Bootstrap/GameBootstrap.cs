using PotionWright.Economy;
using PotionWright.Items;
using PotionWright.Items.Catalog;
using PotionWright.Shop;
using PotionWright.UI;
using System;
using UnityEngine;

namespace PotionWright.Bootstrap
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private int startingBalance = 100;
        [SerializeField] private ItemCatalog itemCatalog;

        [Header("UI References")]
        [SerializeField] private WalletView walletView;
        [SerializeField] private InventoryView inventoryView;
        [SerializeField] private ShopView shopView;

        private Inventory _inventory;
        private InventoryPresenter _inventoryPresenter;
        private ItemInstanceFactory _itemInstanceFactory;
        private Wallet _wallet;
        private WalletPresenter _walletPresenter;
        private ShopService _shopService;
        private ShopPresenter _shopPresenter;

        private void Awake()
        {
            _inventory = new Inventory(new DefaultItemComparer());

            if (inventoryView == null)
            {
                throw new InvalidOperationException("Inventory view reference is not set in the inspector.");
            }

            _inventoryPresenter = new InventoryPresenter(_inventory, inventoryView);
            _itemInstanceFactory = new ItemInstanceFactory();

            _wallet = new Wallet(startingBalance);

            if (walletView == null)
            {
                throw new InvalidOperationException("Wallet view reference is not set in the inspector.");
            }

            _walletPresenter = new WalletPresenter(_wallet, walletView);

            _shopService = new ShopService(_wallet, _inventory, itemCatalog, _itemInstanceFactory);

            if (shopView == null)
            {
                throw new InvalidOperationException("Shop view reference is not set in the inspector.");
            }

            _shopPresenter = new ShopPresenter(_shopService, itemCatalog, shopView);
        }

        private void Start()
        {
            _shopPresenter.Initialize();
            _inventoryPresenter.Initialize();
        }

        private void OnDestroy()
        {
            _walletPresenter?.Dispose();
            _inventoryPresenter?.Dispose();
            _shopPresenter?.Dispose();
        }
    }
}
