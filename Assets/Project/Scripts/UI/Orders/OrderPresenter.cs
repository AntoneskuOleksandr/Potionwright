using PotionWright.Orders;
using System;

namespace PotionWright.UI
{
    public class OrderPresenter : IDisposable
    {
        private readonly OrderService _orderService;
        private readonly OrderCatalog _orderCatalog;
        private readonly IOrderView _orderView;

        public OrderPresenter(OrderService orderService, OrderCatalog itemCatalog, IOrderView view)
        {
            _orderService = orderService;
            _orderCatalog = itemCatalog;
            _orderView = view;
        }

        public void Initialize()
        {
            _orderView.OnSkipRequested += OnSkipRequested;
            RenderOrder();
        }

        private void RenderOrder()
        {
            OrderViewData orderViewData = MapToViewData(_orderService.CurrentOrder);

            _orderView.ShowOrder(orderViewData);
        }

        private OrderViewData MapToViewData(OrderDefinition definition)
        {
            return new OrderViewData
            {
                OrderName = definition.DisplayName,
                RequiredItemName = definition.RequiredPotion.DisplayName,
                RequiredItemIcon = definition.RequiredPotion.Icon,
                Reward = definition.Reward
            };
        }

        private void OnSkipRequested()
        {
            _orderService.SkipOrder();

            _orderView.ShowDeliveryResult(false);
        }

        public void Dispose()
        {
            _orderView.OnSkipRequested -= OnSkipRequested;
        }
    }
}