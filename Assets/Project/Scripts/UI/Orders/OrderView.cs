using PotionWright.Items;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class OrderView : MonoBehaviour, IOrderView
    {
        [SerializeField] private ShopItemView orderPrefab;
        [SerializeField] private Transform orderContainer;
        [SerializeField] private TMP_Text feedbackText;

        public event Action OnSkipRequested;

        private void Awake()
        {
            if (orderPrefab == null)
                throw new NullReferenceException("itemPrefab is not assigned in the inspector.");
            if (orderContainer == null)
                throw new NullReferenceException("orderContainer is not assigned in the inspector.");
            if (feedbackText == null)
                throw new NullReferenceException("feedbackText is not assigned in the inspector.");
        }

        public void ShowOrder(OrderViewData data)
        {
        }

        private void HandleSkipRequested()
        {
            OnSkipRequested?.Invoke();
        }

        public void ShowDeliveryResult(bool success)
        {
            feedbackText.text = success
                ? "Delivery successful!"
                : "Wrong item!";
        }
    }
}