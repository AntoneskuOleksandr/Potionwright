using Microsoft.Extensions.DependencyInjection;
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
        [SerializeField] private ShopItemView shopItemViewPrefab;

        public event Action<ItemDefinition> OnPurchaseRequested;

        private void Awake()
        {
            if (itemPrefab == null)
                throw new NullReferenceException("itemPrefab is not assigned in the inspector.");
            if (itemsContainer == null)
                throw new NullReferenceException("itemsContainer is not assigned in the inspector.");
            if (feedbackText == null)
                throw new NullReferenceException("feedbackText is not assigned in the inspector.");
            if (shopItemViewPrefab == null)
                throw new NullReferenceException("shopItemViewPrefab is not assigned in the inspector.");
        }

        public void ShowItems(IReadOnlyList<ShopItemViewData> items)
        {
            throw new NotImplementedException();
        }

        public void ShowPurchaseResult(bool success)
        {
            throw new NotImplementedException();
        }
    }
}