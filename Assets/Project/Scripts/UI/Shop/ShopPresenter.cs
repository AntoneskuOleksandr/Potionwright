using PotionWright.Items.Catalog;
using PotionWright.Shop;
using System;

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
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}