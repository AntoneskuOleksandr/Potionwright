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
            List<InventoryItemViewData> ingredients = new List<InventoryItemViewData>();
            List<InventoryItemViewData> otherItems = new List<InventoryItemViewData>();

            foreach (var entry in _inventory.Entries)
            {
                if (entry.ItemInstance.Definition is IngredientDefinition)
                    ingredients.Add(MapToViewData(entry));
                else
                    otherItems.Add(MapToViewData(entry));
            }

            ingredients.AddRange(otherItems);

            _inventoryView.ShowItems(ingredients);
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