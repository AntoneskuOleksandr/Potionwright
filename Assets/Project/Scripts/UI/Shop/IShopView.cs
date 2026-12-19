using PotionWright.Items;
using System;
using System.Collections.Generic;

namespace PotionWright.UI
{
    public interface IShopView
    {
        event Action<ItemDefinition> OnPurchaseRequested;

        void ShowItems(IReadOnlyList<ShopItemViewData> items);

        void ShowPurchaseResult(bool success);
    }
}