using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using PotionWright.Items;

namespace PotionWright.UI
{
    public class ShopItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text itemDescriptionText;
        [SerializeField] private ItemIconView itemIconView;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text itemPriceText;
        [SerializeField] private TMP_Text itemAttributesText;

        public event Action<ItemDefinition> OnPurchaseRequested;

        private ItemDefinition _itemDefinition;

        private void Awake()
        {
            if (itemNameText == null)
                throw new NullReferenceException("itemNameText is not assigned in the inspector.");
            if (itemDescriptionText == null)
                throw new NullReferenceException("itemDescriptionText is not assigned in the inspector.");
            if (itemIconView == null)
                throw new NullReferenceException("itemIconView is not assigned in the inspector.");
            if (buyButton == null)
                throw new NullReferenceException("buyButton is not assigned in the inspector.");
            if (itemPriceText == null)
                throw new NullReferenceException("itemPriceText is not assigned in the inspector.");
            if (itemAttributesText == null)
                throw new NullReferenceException("itemAttributesText is not assigned in the inspector.");

            buyButton.onClick.AddListener(OnBuyButtonClicked);
        }

        public void Bind(ShopItemViewData data)
        {
            _itemDefinition = data.Definition;

            BindText(data);
            itemIconView.Bind(data.Icon, data.Name);
        }

        private void BindText(ShopItemViewData data)
        {
            itemNameText.text = data.Name;
            itemDescriptionText.text = data.Description;
            itemPriceText.text = $"Price: {data.Price}";
            itemAttributesText.text = $"Attributes: {data.Attributes}";
        }

        private void OnBuyButtonClicked()
        {
            OnPurchaseRequested?.Invoke(_itemDefinition);
        }

        private void OnDestroy()
        {
            buyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }
    }
}