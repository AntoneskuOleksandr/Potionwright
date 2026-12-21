using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class OrderView : MonoBehaviour, IOrderView
    {
        [SerializeField] private TMP_Text orderNameText;
        [SerializeField] private ItemIconView customerIconView;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text selectionText;
        [SerializeField] private Button deliverButton;
        [SerializeField] private TMP_Text requiredItemNameText;
        [SerializeField] private ItemIconView requiredItemIconView;
        [SerializeField] private Button skipButton;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private TMP_Text feedbackText;

        public event Action OnSkipRequested;
        public event Action OnDeliverRequested;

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

            if (customerIconView == null || descriptionText == null || selectionText == null || deliverButton == null)
                throw new NullReferenceException("Customer portrait, description, selection or delivery button is missing.");

            skipButton.onClick.AddListener(HandleSkipRequested);
            deliverButton.onClick.AddListener(HandleDeliverRequested);
            deliverButton.interactable = false;
        }

        public void ShowOrder(OrderViewData data)
        {
            orderNameText.text = data.CustomerName;
            customerIconView.Bind(data.CustomerIcon, data.CustomerName);
            descriptionText.text = data.Description;
            feedbackText.text = string.Empty;
            requiredItemNameText.text = data.RequiredItemName;
            requiredItemIconView.Bind(data.RequiredItemIcon, data.RequiredItemName);
            rewardText.text = $"{data.Reward} gold";
        }

        private void HandleSkipRequested()
        {
            OnSkipRequested?.Invoke();
        }

        private void HandleDeliverRequested()
        {
            OnDeliverRequested?.Invoke();
        }

        public void ShowSelection(string itemName)
        {
            bool hasSelection = !string.IsNullOrEmpty(itemName);
            selectionText.text = hasSelection ? $"Selected: {itemName}" : "Select a potion from your inventory.";
            deliverButton.interactable = hasSelection;
            feedbackText.text = string.Empty;
        }

        public void ShowDeliveryResult(bool success)
        {
            feedbackText.text = success
                ? "Delivered! Gold earned."
                : "That potion does not match the request.";
        }

        private void OnDestroy()
        {
            skipButton.onClick.RemoveListener(HandleSkipRequested);
            deliverButton.onClick.RemoveListener(HandleDeliverRequested);
        }
    }
}