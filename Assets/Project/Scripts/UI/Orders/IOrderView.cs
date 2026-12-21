using System;

namespace PotionWright.UI
{
    public interface IOrderView
    {
        event Action OnSkipRequested;

        void ShowOrder(OrderViewData data);

        void ShowDeliveryResult(bool success);
    }
}