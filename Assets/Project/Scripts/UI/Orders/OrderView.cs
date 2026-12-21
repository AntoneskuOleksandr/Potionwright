using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class OrderView : MonoBehaviour, IOrderView
    {
        [SerializeField] private TMP_Text orderNameText;
        [SerializeField] private TMP_Text requiredItemNameText;
        [SerializeField] private ItemIconView requiredItemIconView;
        [SerializeField] private Button skipButton;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private TMP_Text feedbackText;

        public event Action OnSkipRequested;

        private void Awake()
        {
            if (orderNameText == null)
                throw new NullReferenceException("orderNameText is not assigned in the inspector.");
            if (requiredItemNameText == null)
                throw new NullReferenceException("requiredItemNameText is not assigned in the inspector.");
            if (requiredItemIconView == null)
                throw new NullReferenceException("requiredItemIconView is not assigned in the inspector.");
            if (skipButton == null)
                throw new NullReferenceException("skipButton is not assigned in the inspector.");
            if (rewardText == null)
                throw new NullReferenceException("rewardText is not assigned in the inspector.");
            if (feedbackText == null)
                throw new NullReferenceException("feedbackText is not assigned in the inspector.");

            skipButton.onClick.AddListener(HandleSkipRequested);
        }

        public void ShowOrder(OrderViewData data)
        {
            orderNameText.text = data.OrderName;
            requiredItemNameText.text = data.RequiredItemName;
            requiredItemIconView.Bind(data.RequiredItemIcon, data.RequiredItemName);
            rewardText.text = data.Reward.ToString();
        }

        private void HandleSkipRequested()
        {
            OnSkipRequested?.Invoke();
        }

        public void ShowDeliveryResult(bool success)
        {
            feedbackText.text = success
                ? "Delivery successful!"
                : "Delivery failed!";
        }

        private void OnDestroy()
        {
            skipButton.onClick.RemoveListener(HandleSkipRequested);
        }
    }
}