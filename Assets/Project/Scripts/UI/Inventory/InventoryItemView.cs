using PotionWright.Items;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class InventoryItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text itemQuantityText;
        [SerializeField] private ItemIconView itemIconView;
        [SerializeField] private TMP_Text itemAttributesText;
        [SerializeField] private Button addIngredientButton;
        [SerializeField] private Button deliverItemButton;

        public event Action<ItemInstance> OnIngredientAddRequested;
        public event Action<ItemInstance> OnItemDeliveryRequested;

        private ItemInstance _item;

        private void Awake()
        {
            if (itemNameText == null)
                throw new NullReferenceException("itemNameText is not assigned in the inspector.");
            if (itemQuantityText == null)
                throw new NullReferenceException("itemQuantityText is not assigned in the inspector.");
            if (itemIconView == null)
                throw new NullReferenceException("itemIconView is not assigned in the inspector.");
            if (itemAttributesText == null)
                throw new NullReferenceException("itemAttributesText is not assigned in the inspector.");
            if (addIngredientButton == null)
                throw new NullReferenceException("addIngredientButton is not assigned in the inspector.");
            if (deliverItemButton == null)
                throw new NullReferenceException("deliverItemButton is not assigned in the inspector.");

            addIngredientButton.onClick.AddListener(HandleIngredientAddRequested);
            deliverItemButton.onClick.AddListener(HandleItemDeliveryRequested);
        }

        public void Bind(InventoryItemViewData data)
        {
            _item = data.Item;

            BindText(data);
            itemIconView.Bind(data.Icon, data.Name);
            UpdateButtons(data.Quantity);
        }

        private void BindText(InventoryItemViewData data)
        {
            itemNameText.text = data.Name;
            itemQuantityText.text = data.Quantity.ToString();
            itemAttributesText.text = $"Attributes: {data.Attributes}";
        }

        private void UpdateButtons(int quantity)
        {
            bool isIngredient = _item?.Definition is IngredientDefinition;

            addIngredientButton.gameObject.SetActive(isIngredient);
            addIngredientButton.interactable = isIngredient && quantity > 0;

            bool isPotion = _item?.Definition is PotionDefinition;

            deliverItemButton.gameObject.SetActive(isPotion);
            deliverItemButton.interactable = isPotion && quantity > 0;
        }

        private void HandleIngredientAddRequested()
        {
            OnIngredientAddRequested?.Invoke(_item);
        }

        private void HandleItemDeliveryRequested()
        {
            OnItemDeliveryRequested?.Invoke(_item);
        }

        private void OnDestroy()
        {
            addIngredientButton.onClick.RemoveListener(HandleIngredientAddRequested);
            deliverItemButton.onClick.RemoveListener(HandleItemDeliveryRequested);
        }
    }
}