using PotionWright.Items;
using System;
using System.Collections.Generic;

namespace PotionWright.UI
{
    public interface IInventoryView
    {
        event Action<ItemInstance> OnIngredientAddRequested;
        event Action<ItemInstance> OnItemDeliveryRequested;

        void ShowItems(IReadOnlyList<InventoryItemViewData> items);
    }
}