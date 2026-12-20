using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.UI
{

    public class InventoryView : MonoBehaviour, IInventoryView
    {
        [SerializeField] private Transform _itemsContainer;
        [SerializeField] private InventoryItemView _itemPrefab;
        [SerializeField] private GameObject _emptyState;

        public void ShowItems(IReadOnlyList<InventoryItemViewData> items)
        {
            foreach (Transform child in _itemsContainer)
                Destroy(child.gameObject);

            foreach (var item in items)
            {
                var itemView = Instantiate(_itemPrefab, _itemsContainer);
                itemView.Bind(item);
            }

            _emptyState.SetActive(items.Count == 0);
        }
    }
}