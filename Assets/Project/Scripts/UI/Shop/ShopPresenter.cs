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
                Attributes = AttributeTextFormatter.FormatAttributes(definition)
            };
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