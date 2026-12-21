using System;

namespace PotionWright.UI
{
    public interface IOrderView
    {
        event Action OnSkipRequested;
        event Action OnDeliverRequested;

        void ShowOrder(OrderViewData data);

        void ShowSelection(string itemName);

        void ShowDeliveryResult(bool success);
    }
}