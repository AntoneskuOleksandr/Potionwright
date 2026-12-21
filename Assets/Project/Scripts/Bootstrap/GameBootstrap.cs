using PotionWright.Brewing;
using PotionWright.Economy;
using PotionWright.Items;
using PotionWright.Items.Catalog;
using PotionWright.Orders;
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
        [SerializeField] private RecipeCatalog recipeCatalog;
        [SerializeField] private OrderCatalog orderCatalog;

        [Header("UI References")]
        [SerializeField] private WalletView walletView;
        [SerializeField] private InventoryView inventoryView;
        [SerializeField] private ShopView shopView;
        [SerializeField] private BrewingView brewingView;
        [SerializeField] private OrderView orderView;
        [SerializeField] private RecipeGuideView recipeGuideView;

        private Inventory _inventory;
        private InventoryPresenter _inventoryPresenter;
        private ItemInstanceFactory _itemInstanceFactory;
        private Wallet _wallet;
        private WalletPresenter _walletPresenter;
        private ShopService _shopService;
        private ShopPresenter _shopPresenter;
        private BrewingService _brewingService;
        private BrewingPresenter _brewingPresenter;
        private OrderService _orderService;
        private OrderPresenter _orderPresenter;
        private RecipeGuidePresenter _recipeGuidePresenter;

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

            if (brewingView == null)
            {
                throw new InvalidOperationException("Brewing view reference is not set in the inspector.");
            }

            _brewingService = new BrewingService(
                new RecipeMatcher(recipeCatalog),
                new PotionAttributeCalculator(),
                _itemInstanceFactory,
                _inventory);

            _brewingPresenter = new BrewingPresenter(_inventory, _brewingService, brewingView);

            if (orderView == null)
            {
                throw new InvalidOperationException("Order view reference is not set in the inspector.");
            }

            _orderService = new OrderService(_wallet, _inventory, orderCatalog);
            _orderPresenter = new OrderPresenter(_orderService, orderView);

            if (recipeGuideView == null)
            {
                throw new InvalidOperationException("Recipe guide view reference is not set in the inspector.");
            }

            _recipeGuidePresenter = new RecipeGuidePresenter(recipeCatalog, recipeGuideView);
        }

        private void Start()
        {
            _walletPresenter.Initialize();
            _shopPresenter.Initialize();
            _inventoryPresenter.Initialize();
            _brewingPresenter.Initialize();
            _orderPresenter.Initialize();
            _recipeGuidePresenter.Initialize();

            inventoryView.OnIngredientAddRequested += _brewingPresenter.AddIngredient;
            inventoryView.OnItemDeliveryRequested += _orderPresenter.DeliverPotion;
        }

        private void OnDestroy()
        {
            _walletPresenter?.Dispose();
            _inventoryPresenter?.Dispose();
            _shopPresenter?.Dispose();
            _recipeGuidePresenter?.Dispose();

            if (_brewingPresenter != null)
            {
                inventoryView.OnIngredientAddRequested -= _brewingPresenter.AddIngredient;
                _brewingPresenter.Dispose();
            }

            if(_orderPresenter != null)
            {
                inventoryView.OnItemDeliveryRequested -= _orderPresenter.DeliverPotion;
                _orderPresenter.Dispose();
            }
        }
    }
}
