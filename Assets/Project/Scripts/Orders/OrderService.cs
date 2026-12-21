using PotionWright.Economy;
using PotionWright.Items;
using System;
using System.Collections.Generic;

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

            var alternatives = new List<OrderDefinition>();

            foreach (var order in _orderCatalog.Orders)
            {
                if (order == null || order.RequiredPotion == null)
                    throw new InvalidOperationException("Order definition or required potion is missing.");

                if (CurrentOrder == null || order.RequiredPotion != CurrentOrder.RequiredPotion)
                    alternatives.Add(order);
            }

            // If all orders request the same potion, keep the catalog playable.
            var candidates = alternatives.Count > 0
                ? (IReadOnlyList<OrderDefinition>)alternatives
                : _orderCatalog.Orders;

            int index = UnityEngine.Random.Range(0, candidates.Count);
            OrderDefinition newOrder = candidates[index];

            CurrentOrder = newOrder;
            OnOrderChanged?.Invoke(CurrentOrder);
        }

        public void SkipOrder()
        {
            GenerateOrder();
        }

        public bool TryCompleteOrder(ItemInstance item)
        {
            if (CurrentOrder == null || item == null)
                return false;

            if (item.Definition != CurrentOrder.RequiredPotion)
                return false;

            Dictionary<ItemInstance, int> requiredPotion = new()
            {
                { item, 1 }
            };

            if (!_inventory.TryRemoveItems(requiredPotion))
                return false;

            _wallet.Add(CurrentOrder.Reward);
            GenerateOrder();

            return true;
        }
    }
}