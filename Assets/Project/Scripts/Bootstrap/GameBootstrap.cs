using PotionWright.Economy;
using PotionWright.Items;
using PotionWright.Items.Catalog;
using PotionWright.Shop;
using UnityEngine;

namespace PotionWright.Bootstrap
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private int startingBalance = 100;
        [SerializeField] private ItemCatalog itemCatalog;

        private Inventory _inventory;
        private Wallet _wallet;
        private ShopService _shopService;
        private ItemInstanceFactory _itemInstanceFactory;

        private void Awake()
        {
            _inventory = new Inventory(new DefaultItemComparer());
            _wallet = new Wallet(startingBalance);
            _itemInstanceFactory = new ItemInstanceFactory();
            _shopService = new ShopService(_wallet, _inventory, itemCatalog, _itemInstanceFactory);
        }
    }
}
