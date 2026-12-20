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
        [SerializeField] private Image itemIcon;
        [SerializeField] private TMP_Text itemIconFallback;
        [SerializeField] private TMP_Text itemAttributesText;
        [SerializeField] private Button addIngredientButton;

        public event Action<ItemInstance> OnIngredientAddRequested;

        private ItemInstance _item;

        private void Awake()
        {
            if (itemNameText == null)
                throw new NullReferenceException("itemNameText is not assigned in the inspector.");
            if (itemQuantityText == null)
                throw new NullReferenceException("itemQuantityText is not assigned in the inspector.");
            if (itemIcon == null)
                throw new NullReferenceException("itemIcon is not assigned in the inspector.");
            if (itemIconFallback == null)
                throw new NullReferenceException("itemIconFallback is not assigned in the inspector.");
            if (itemAttributesText == null)
                throw new NullReferenceException("itemAttributesText is not assigned in the inspector.");
            if(addIngredientButton == null)
                throw new NullReferenceException("addIngredientButton is not assigned in the inspector.");

            addIngredientButton.onClick.AddListener(HandleIngredientAddRequested);
        }

        public void Bind(InventoryItemViewData data)
        {
            itemNameText.text = data.Name;
            itemQuantityText.text = data.Quantity.ToString();
            _item = data.Item;
            itemIcon.sprite = data.Icon;
            bool hasIcon = data.Icon != null;
            itemIcon.color = hasIcon ? Color.white : (Color)new Color32(57, 75, 58, 255);
            itemIconFallback.text = string.IsNullOrEmpty(data.Name)
                ? "?"
                : data.Name.Substring(0, 1).ToUpperInvariant();
            itemIconFallback.gameObject.SetActive(!hasIcon);
            itemAttributesText.text = $"Attributes: {data.Attributes}";

            bool isIngredient = _item?.Definition is IngredientDefinition;

            addIngredientButton.gameObject.SetActive(isIngredient);
            addIngredientButton.interactable = isIngredient && data.Quantity > 0;
        }

        private void HandleIngredientAddRequested()
        {
            OnIngredientAddRequested?.Invoke(_item);
        }

        private void OnDestroy()
        {
            addIngredientButton.onClick.RemoveListener(HandleIngredientAddRequested);
        }
    }
}