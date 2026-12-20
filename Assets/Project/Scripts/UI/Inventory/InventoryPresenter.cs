using PotionWright.Items;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PotionWright.UI
{
    public class InventoryPresenter : IDisposable
    {
        private readonly Inventory _inventory;
        private readonly IInventoryView _inventoryView;

        public InventoryPresenter(Inventory inventory, IInventoryView view)
        {
            _inventory = inventory;
            _inventoryView = view;
        }

        public void Initialize()
        {
            _inventory.OnChanged += OnInventoryChanged;
            RenderItems();
        }

        private void OnInventoryChanged()
        {
            RenderItems();
        }

        private void RenderItems()
        {
            var items = new List<InventoryItemViewData>();

            foreach (var entry in _inventory.Entries)
            {
                items.Add(MapToViewData(entry));
            }

            _inventoryView.ShowItems(items.OrderBy(item => item.Name).ToList());
        }

        private InventoryItemViewData MapToViewData(InventoryEntry entry)
        {
            ItemDefinition definition = entry.ItemInstance.Definition;
            return new InventoryItemViewData
            {
                Name = definition.DisplayName,
                Icon = definition.Icon,
                Quantity = entry.Quantity,
                Item = entry.ItemInstance,
                Attributes = AttributeTextFormatter.FormatAttributes(entry.ItemInstance.AttributeValues)
            };
        }

        public void Dispose()
        {
            _inventory.OnChanged -= OnInventoryChanged;
        }
    }
}