using NUnit.Framework;
using PotionWright.Items;
using PotionWright.Items.Catalog;
using PotionWright.Shop;
using System;
using System.Linq;

namespace PotionWright.UI
{
    public class ShopPresenter : IDisposable
    {
        private readonly ShopService _shopService;
        private readonly ItemCatalog _itemCatalog;
        private readonly IShopView _view;

        public ShopPresenter(ShopService shopService, ItemCatalog itemCatalog, IShopView view)
        {
            _shopService = shopService;
            _itemCatalog = itemCatalog;
            _view = view;

            var items = _itemCatalog.Items.Select(MapToViewData).ToList();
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
            if(definition.Attributes == null || definition.Attributes.Count == 0)
                return "None";)
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}