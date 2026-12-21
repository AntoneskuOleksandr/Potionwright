using PotionWright.Economy;
using PotionWright.Items;
using System;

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
            if (_orderCatalog == null || _orderCatalog.Orders.Count == 0)
                throw new NullReferenceException();

            int index = UnityEngine.Random.Range(0, _orderCatalog.Orders.Count);

            if (_orderCatalog.Orders[index] == null)
                throw new NullReferenceException();

            CurrentOrder = _orderCatalog.Orders[index];
            OnOrderChanged?.Invoke(CurrentOrder);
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