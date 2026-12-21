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
        public event Action<ItemInstance> OnItemDeliveryRequested;

        public void ShowItems(IReadOnlyList<InventoryItemViewData> items)
        {
            foreach (Transform child in _itemsContainer)
                Destroy(child.gameObject);

            foreach (var item in items)
            {
                var itemView = Instantiate(_itemPrefab, _itemsContainer);
                itemView.Bind(item);
                itemView.OnIngredientAddRequested += HandleIngredientAddRequested;
                itemView.OnItemDeliveryRequested += HandleItemDeliveryRequested;
            }

            _emptyState.SetActive(items.Count == 0);
        }

        private void HandleIngredientAddRequested(ItemInstance item)
        {
            OnIngredientAddRequested?.Invoke(item);
        }

        private void HandleItemDeliveryRequested(ItemInstance item)
        {
            OnItemDeliveryRequested?.Invoke(item);
        }
    }
}