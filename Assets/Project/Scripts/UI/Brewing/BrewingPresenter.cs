using System;
using System.Collections.Generic;
using PotionWright.Brewing;
using PotionWright.Items;

namespace PotionWright.UI
{
    public class BrewingPresenter : IDisposable
    {
        private readonly Inventory _inventory;
        private readonly BrewingService _brewingService;
        private readonly IBrewingView _view;

        private readonly List<ItemInstance> _selectedIngredients = new();

        private bool _isBrewing;

        public BrewingPresenter(Inventory inventory, BrewingService brewingService, IBrewingView view)
        {
            _inventory = inventory;
            _brewingService = brewingService;
            _view = view;
        }

        public void Initialize()
        {
            _view.OnIngredientRemoveRequested += RemoveIngredient;
            _view.OnClearRequested += ClearSelection;
            _view.OnBrewRequested += Brew;
            _inventory.OnChanged += OnInventoryChanged;

            Refresh();
        }

        public void AddIngredient(ItemInstance item)
        {
            if (item?.Definition is not IngredientDefinition)
                return;

            if (GetSelectedQuantity(item) >= _inventory.GetStackQuantity(item))
            {
                _view.ShowFeedback("Not enough ingredients!");
                return;
            }

            _selectedIngredients.Add(item);

            Refresh();
        }

        private void RemoveIngredient(ItemInstance item)
        {
            if (_selectedIngredients.Remove(item))
                Refresh();
        }

        private void ClearSelection()
        {
            _selectedIngredients.Clear();

            Refresh();
        }

        private void Brew()
        {
            if (_isBrewing)
                return;

            _isBrewing = true;

            bool success;

            try
            {
                success = _brewingService.TryBrew(_selectedIngredients);
            }
            finally
            {
                _isBrewing = false;
            }

            if (success)
                _selectedIngredients.Clear();

            OnInventoryChanged();

            _view.ShowFeedback(success ? "Potion brewed successfully!" : "Unable to brew potion!");
        }

        private int GetSelectedQuantity(ItemInstance item)
        {
            int quantity = 0;

            foreach (var selected in _selectedIngredients)
            {
                if (ReferenceEquals(selected, item))
                    quantity++;
            }

            return quantity;
        }

        private void OnInventoryChanged()
        {
            if (_isBrewing)
                return;

            for (int i = _selectedIngredients.Count - 1; i >= 0; i--)
            {
                var item = _selectedIngredients[i];

                if (GetSelectedQuantity(item) > _inventory.GetStackQuantity(item))
                    _selectedIngredients.RemoveAt(i);
            }

            Refresh();
        }

        private void Refresh()
        {
            RenderSelectedIngredients();
            RenderPreview();
        }

        private void RenderSelectedIngredients()
        {
            List<BrewingIngredientViewData> ingredients = new();

            foreach (var entry in _inventory.Entries)
            {
                int quantity = GetSelectedQuantity(entry.ItemInstance);

                if (quantity == 0)
                    continue;

                ingredients.Add(MapToViewData(entry, quantity));
            }

            _view.ShowSelectedIngredients(ingredients);
        }

        private BrewingIngredientViewData MapToViewData(InventoryEntry entry, int quantity)
        {
            return new BrewingIngredientViewData
            {
                Item = entry.ItemInstance,
                Name = entry.ItemInstance.Definition.DisplayName,
                Icon = entry.ItemInstance.Definition.Icon,
                Quantity = quantity
            };
        }

        private void RenderPreview()
        {
            if (_selectedIngredients.Count == 0)
            {
                _view.ClearPreview();
                _view.ShowFeedback("Select ingredients");
                return;
            }

            ItemInstance preview = _brewingService.GetPreview(_selectedIngredients);

            if (preview == null)
            {
                _view.ClearPreview();
                _view.ShowFeedback("No matching recipe");
                return;
            }

            _view.ShowPreview(new PotionPreviewViewData
            {
                Name = preview.Definition.DisplayName,
                Icon = preview.Definition.Icon,
                Attributes = AttributeTextFormatter.FormatAttributes(preview.AttributeValues)
            });

            _view.ShowFeedback("Recipe matched!");
        }

        public void Dispose()
        {
            _view.OnIngredientRemoveRequested -= RemoveIngredient;
            _view.OnClearRequested -= ClearSelection;
            _view.OnBrewRequested -= Brew;
            _inventory.OnChanged -= OnInventoryChanged;
        }
    }
}