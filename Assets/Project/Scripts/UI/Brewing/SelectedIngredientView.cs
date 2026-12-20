using System;
using PotionWright.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class SelectedIngredientView : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text quantityText;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text iconFallback;
        [SerializeField] private Button removeButton;

        public event Action<ItemInstance> OnRemoveRequested;

        private ItemInstance _item;

        private void Awake()
        {
            removeButton.onClick.AddListener(HandleRemoveRequested);
        }

        public void Bind(BrewingIngredientViewData data)
        {
            _item = data.Item;

            nameText.text = data.Name;
            quantityText.text = data.Quantity.ToString();

            bool hasIcon = data.Icon != null;

            icon.sprite = data.Icon;
            icon.color = hasIcon
                ? Color.white
                : (Color)new Color32(57, 75, 58, 255);

            iconFallback.text = string.IsNullOrEmpty(data.Name)
                ? "?"
                : data.Name.Substring(0, 1).ToUpperInvariant();

            iconFallback.gameObject.SetActive(!hasIcon);

            removeButton.interactable = true;
        }

        private void HandleRemoveRequested()
        {
            OnRemoveRequested?.Invoke(_item);
        }

        private void OnDestroy()
        {
            removeButton.onClick.RemoveListener(HandleRemoveRequested);
        }
    }
}