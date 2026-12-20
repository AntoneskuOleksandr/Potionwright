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
        [SerializeField] private ItemIconView itemIconView;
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

            itemIconView.Bind(data.Icon, data.Name);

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