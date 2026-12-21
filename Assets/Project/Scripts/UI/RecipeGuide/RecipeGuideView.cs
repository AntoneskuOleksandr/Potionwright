using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class RecipeGuideView : MonoBehaviour, IRecipeGuideView
    {
        [SerializeField] private RecipeGuideItemView itemPrefab;
        [SerializeField] private Transform itemsContainer;
        [SerializeField] private GameObject guidePanel;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;

        public event Action OnOpenRequested;
        public event Action OnCloseRequested;

        private void Awake()
        {
            if (itemPrefab == null)
                throw new NullReferenceException("itemPrefab is not assigned in the inspector.");
            if (itemsContainer == null)
                throw new NullReferenceException("itemsContainer is not assigned in the inspector.");
            if (guidePanel == null)
                throw new NullReferenceException("guidePanel is not assigned in the inspector.");
            if (openButton == null)
                throw new NullReferenceException("openButton is not assigned in the inspector.");
            if (closeButton == null)
                throw new NullReferenceException("closeButton is not assigned in the inspector.");

            openButton.onClick.AddListener(HandleOpenRequested);
            closeButton.onClick.AddListener(HandleCloseRequested);
        }

        public void ShowItems(IReadOnlyList<RecipeGuideItemViewData> items)
        {
            foreach (Transform child in itemsContainer)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }

            foreach (var item in items)
            {
                var itemView = Instantiate(itemPrefab, itemsContainer);
                itemView.Bind(item);
            }
        }

        public void SetVisible(bool visible)
        {
            guidePanel.SetActive(visible);
        }

        private void HandleOpenRequested()
        {
            OnOpenRequested?.Invoke();
        }

        private void HandleCloseRequested()
        {
            OnCloseRequested?.Invoke();
        }

        private void OnDestroy()
        {
            if (openButton != null)
                openButton.onClick.RemoveListener(HandleOpenRequested);

            if (closeButton != null)
                closeButton.onClick.RemoveListener(HandleCloseRequested);
        }
    }
}
