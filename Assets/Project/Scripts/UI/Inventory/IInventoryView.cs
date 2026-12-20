using System.Collections.Generic;

namespace PotionWright.UI
{
    public interface IInventoryView
    {
        void ShowItems(IReadOnlyList<InventoryItemViewData> items);
    }
}