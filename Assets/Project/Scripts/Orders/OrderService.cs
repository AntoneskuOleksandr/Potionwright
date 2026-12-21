using PotionWright.Economy;
using PotionWright.Items;
using System;
using UnityEngine;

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
            _wallet = wallet;
            _inventory = inventory;
            _orderCatalog = orderCatalog;
        }

        public void GenerateOrder()
        {
            // random order
        }

        public void SkipOrder()
        {
            // GenerateOrder() + no reward
        }

        public void TryCompleteOrder(ItemInstance item)
        {

        }
    }
}