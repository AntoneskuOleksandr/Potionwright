using PotionWright.Items;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class ShopView : MonoBehaviour, IShopView
    {
        [SerializeField] private ShopItemView itemPrefab;
        [SerializeField] private Transform itemsContainer;
        [SerializeField] private TMP_Text feedbackText;

        public event Action<ItemDefinition> OnPurchaseRequested;

        private void Awake()
        {
            if (itemPrefab == null)
                throw new NullReferenceException("itemPrefab is not assigned in the inspector.");
            if (itemsContainer == null)
                throw new NullReferenceException("itemsContainer is not assigned in the inspector.");
            if (feedbackText == null)
                throw new NullReferenceException("feedbackText is not assigned in the inspector.");
        }

        public void ShowItems(IReadOnlyList<ShopItemViewData> items)
        {
            foreach (var item in items)
            {
                var itemView = Instantiate(itemPrefab, itemsContainer);
                itemView.Bind(item);
                itemView.OnPurchaseRequested += HandlePurchaseRequested;
            }
        }

        private void HandlePurchaseRequested(ItemDefinition itemDefinition)
        {
            OnPurchaseRequested?.Invoke(itemDefinition);
        }

        public void ShowPurchaseResult(bool success)
        {
            feedbackText.text = success
                ? "Purchase successful!"
                : "Not enough gold!";
        }
    }
}