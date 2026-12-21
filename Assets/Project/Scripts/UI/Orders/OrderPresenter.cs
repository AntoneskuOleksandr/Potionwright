using PotionWright.Items;
using PotionWright.Orders;
using System;

namespace PotionWright.UI
{
    public class OrderPresenter : IDisposable
    {
        private readonly OrderService _orderService;
        private readonly IOrderView _orderView;

        private ItemInstance _selectedPotion;

        public OrderPresenter(OrderService orderService, IOrderView view)
        {
            _orderService = orderService;
            _orderView = view;
        }

        public void Initialize()
        {
            _orderView.OnSkipRequested += OnSkipRequested;
            _orderView.OnDeliverRequested += DeliverPotion;
            _orderService.OnOrderChanged += RenderOrder;

            _orderService.GenerateOrder();
        }

        public void SelectPotion(ItemInstance item)
        {
            if (item?.Definition is not PotionDefinition)
                return;

            _selectedPotion = item;
            _orderView.ShowSelection(item.Definition.DisplayName);
        }

        private void DeliverPotion()
        {
            bool result = _orderService.TryCompleteOrder(_selectedPotion);
            _orderView.ShowDeliveryResult(result);
        }

        private void RenderOrder(OrderDefinition order)
        {
            OrderViewData orderViewData = MapToViewData(order);

            _selectedPotion = null;
            _orderView.ShowOrder(orderViewData);
            _orderView.ShowSelection(null);
        }

        private OrderViewData MapToViewData(OrderDefinition definition)
        {
            return new OrderViewData
            {
                CustomerName = string.IsNullOrEmpty(definition.CustomerName) ? definition.DisplayName : definition.CustomerName,
                CustomerIcon = definition.Icon,
                Description = definition.Description,
                RequiredItemName = definition.RequiredPotion.DisplayName,
                RequiredItemIcon = definition.RequiredPotion.Icon,
                Reward = definition.Reward
            };
        }

        private void OnSkipRequested()
        {
            _orderService.SkipOrder();
        }

        public void Dispose()
        {
            _orderView.OnSkipRequested -= OnSkipRequested;
            _orderView.OnDeliverRequested -= DeliverPotion;
            _orderService.OnOrderChanged -= RenderOrder;
        }
    }
}