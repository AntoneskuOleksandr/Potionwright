using PotionWright.Economy;
using PotionWright.Items;
using PotionWright.Items.Catalog;
using System;
using System.Linq;

namespace PotionWright.Shop
{
    public class ShopService
    {
        private readonly Wallet _wallet;
        private readonly Inventory _inventory;
        private readonly ItemCatalog _itemCatalog;
        private readonly ItemInstanceFactory _itemInstanceFactory;

        public ShopService(Wallet wallet, Inventory inventory, ItemCatalog itemCatalog, ItemInstanceFactory itemInstanceFactory)
        {
            _wallet = wallet;
            _inventory = inventory;
            _itemCatalog = itemCatalog;
            _itemInstanceFactory = itemInstanceFactory;
        }

        public bool TryPurchaseItem(ItemDefinition itemDefinition, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
            }
            if (itemDefinition == null)
            {
                throw new ArgumentNullException(nameof(itemDefinition), "Item definition cannot be null.");
            }
            if (!_itemCatalog.Items.Contains(itemDefinition))
            {
                throw new InvalidOperationException("Item definition is not part of the item catalog.");
            }

            int itemPrice = itemDefinition.BasePrice;

            int totalPrice = itemPrice * quantity;

            if (_wallet.Balance < totalPrice)
                return false;

            ItemInstance instance = _itemInstanceFactory.CreateItemInstance(itemDefinition);

            if (!_wallet.TrySpend(totalPrice))
                return false;

            _inventory.AddItem(instance, quantity);

            return true;
        }
    }
}