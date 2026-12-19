using PotionWright.Items;
using PotionWright.Items.Catalog;
using PotionWright.Shop;
using System;
using System.Collections.Generic;

namespace PotionWright.UI
{
    public class ShopPresenter : IDisposable
    {
        private readonly ShopService _shopService;
        private readonly ItemCatalog _itemCatalog;
        private readonly IShopView _shopView;

        public ShopPresenter(ShopService shopService, ItemCatalog itemCatalog, IShopView view)
        {
            _shopService = shopService;
            _itemCatalog = itemCatalog;
            _shopView = view;
        }

        public void Initialize()
        {
            _shopView.OnPurchaseRequested += OnPurchaseRequested;
            RenderItems();
        }

        private void RenderItems()
        {
            var items = new List<ShopItemViewData>();

            foreach (var definition in _itemCatalog.Items)
            {
                items.Add(MapToViewData(definition));
            }

            _shopView.ShowItems(items);
        }

        private ShopItemViewData MapToViewData(ItemDefinition definition)
        {
            return new ShopItemViewData
            {
                Definition = definition,
                Name = definition.DisplayName,
                Description = definition.Description,
                Icon = definition.Icon,
                Price = definition.BasePrice,
                Attributes = FormatAttributes(definition)
            };
        }

        private string FormatAttributes(ItemDefinition definition)
        {
            if (definition is not IDefaultAttributeSource source)
                return "None";

            var attributes = new List<string>();

            foreach (var attribute in source.DefaultAttributes)
            {
                attributes.Add($"{attribute.AttributeDefinition.DisplayName}: {attribute.Value}");
            }

            return attributes.Count > 0 ? string.Join(", ", attributes) : "None";
        }

        private void OnPurchaseRequested(ItemDefinition definition)
        {
            bool success = _shopService.TryPurchaseItem(definition, 1);

            _shopView.ShowPurchaseResult(success);
        }

        public void Dispose()
        {
            _shopView.OnPurchaseRequested -= OnPurchaseRequested;
        }
    }
}