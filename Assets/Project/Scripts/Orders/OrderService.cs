using PotionWright.Economy;
using PotionWright.Items;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PotionWright.Orders
{
    public class OrderService
    {
        public OrderDefinition CurrentOrder { get; private set; }
        public event Action<OrderDefinition> OnOrderChanged;

        private readonly Wallet _wallet;
        private readonly Inventory _inventory;
        private readonly OrderCatalog _orderCatalog;

        public OrderService(Wallet wallet, Inventory inventory, OrderCatalog orderCatalog)
        {
            if (orderCatalog == null)
                throw new ArgumentNullException(nameof(orderCatalog));

            _wallet = wallet;
            _inventory = inventory;
            _orderCatalog = orderCatalog;
        }

        public void GenerateOrder()
        {
            if (_orderCatalog.Orders.Count == 0)
                throw new InvalidOperationException("Order catalog is empty.");

            int index = UnityEngine.Random.Range(0, _orderCatalog.Orders.Count);

            if (_orderCatalog.Orders[index] == null)
                throw new InvalidOperationException("Order definition is missing.");

            CurrentOrder = _orderCatalog.Orders[index];
            OnOrderChanged?.Invoke(CurrentOrder);
        }

        public void SkipOrder()
        {
            GenerateOrder();
        }

        public bool TryCompleteOrder(ItemInstance item)
        {
            if (item.Definition != CurrentOrder.RequiredPotion)
                return false;

            Dictionary<ItemInstance, int> requiredPotion = new()
            {
                { item, 1 }
            };

            if (_inventory.TryRemoveItems(requiredPotion))
            {
                _wallet.Add(CurrentOrder.Reward);
                GenerateOrder();
                return true;
            }

            return false;
        }
    }
}