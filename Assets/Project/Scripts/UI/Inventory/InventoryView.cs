using PotionWright.Items;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.UI
{

    public class InventoryView : MonoBehaviour, IInventoryView
    {
        [SerializeField] private Transform _itemsContainer;
        [SerializeField] private InventoryItemView _itemPrefab;
        [SerializeField] private GameObject _emptyState;

        public event Action<ItemInstance> OnIngredientAddRequested;
        public event Action<ItemInstance> OnPotionSelected;

        public void ShowItems(IReadOnlyList<InventoryItemViewData> items)
        {
            foreach (Transform child in _itemsContainer)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }

            foreach (var item in items)
            {
                var itemView = Instantiate(_itemPrefab, _itemsContainer);
                itemView.Bind(item);
                itemView.OnIngredientAddRequested += HandleIngredientAddRequested;
                itemView.OnPotionSelected += HandlePotionSelected;
            }

            _emptyState.SetActive(items.Count == 0);
        }

        private void HandleIngredientAddRequested(ItemInstance item)
        {
            OnIngredientAddRequested?.Invoke(item);
        }

        private void HandlePotionSelected(ItemInstance item)
        {
            OnPotionSelected?.Invoke(item);
        }
    }
}