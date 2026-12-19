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
        [SerializeField] private Image itemIcon;
        [SerializeField] private TMP_Text itemIconFallback;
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
            if (itemIcon == null)
                throw new NullReferenceException("itemIcon is not assigned in the inspector.");
            if (itemIconFallback == null)
                throw new NullReferenceException("itemIconFallback is not assigned in the inspector.");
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
            itemNameText.text = data.Name;
            itemDescriptionText.text = data.Description;
            itemIcon.sprite = data.Icon;
            bool hasIcon = data.Icon != null;
            itemIcon.color = hasIcon ? Color.white : (Color)new Color32(57, 75, 58, 255);
            itemIconFallback.text = string.IsNullOrEmpty(data.Name)
                ? "?"
                : data.Name.Substring(0, 1).ToUpperInvariant();
            itemIconFallback.gameObject.SetActive(!hasIcon);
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