using PotionWright.Items;
using PotionWright.Orders;
using System;

namespace PotionWright.UI
{
    public class OrderPresenter : IDisposable
    {
        private readonly OrderService _orderService;
        private readonly IOrderView _orderView;

        public OrderPresenter(OrderService orderService, IOrderView view)
        {
            _orderService = orderService;
            _orderView = view;
        }

        public void Initialize()
        {
            _orderView.OnSkipRequested += OnSkipRequested;
            _orderService.OnOrderChanged += RenderOrder;

            _orderService.GenerateOrder();
        }

        public void DeliverPotion(ItemInstance item)
        {
            bool result = _orderService.TryCompleteOrder(item);
            _orderView.ShowDeliveryResult(result);
        }

        private void RenderOrder(OrderDefinition order)
        {
            OrderViewData orderViewData = MapToViewData(order);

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
            _orderService.OnOrderChanged -= RenderOrder;
        }
    }
}