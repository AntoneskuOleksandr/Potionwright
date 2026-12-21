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
            if (feedbackText == null)
                throw new NullReferenceException("feedbackText is not assigned in the inspector.");
        }

        public void ShowOrder(OrderViewData data)
        {
            orderNameText.text = data.OrderName;
            requiredItemNameText.text = data.RequiredItemName;
            requiredItemIconView.Bind(data.RequiredItemIcon, data.RequiredItemName);
            skipButton.onClick.AddListener(HandleSkipRequested);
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