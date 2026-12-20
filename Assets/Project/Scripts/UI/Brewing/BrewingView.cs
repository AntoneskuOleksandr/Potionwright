using System;
using System.Collections.Generic;
using PotionWright.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class BrewingView : MonoBehaviour, IBrewingView
    {
        [SerializeField] private Transform ingredientsContainer;
        [SerializeField] private SelectedIngredientView ingredientPrefab;
        [SerializeField] private PotionPreviewView potionPreviewView;
        [SerializeField] private GameObject emptyState;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private Button clearButton;
        [SerializeField] private Button brewButton;

        public event Action<ItemInstance> OnIngredientRemoveRequested;
        public event Action OnClearRequested;
        public event Action OnBrewRequested;

        private void Awake()
        {
            clearButton.onClick.AddListener(HandleClearRequested);
            brewButton.onClick.AddListener(HandleBrewRequested);

            brewButton.interactable = false;
        }

        public void ShowSelectedIngredients(
            IReadOnlyList<BrewingIngredientViewData> ingredients)
        {
            foreach (Transform child in ingredientsContainer)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }

            foreach (var ingredient in ingredients)
            {
                var view = Instantiate(ingredientPrefab, ingredientsContainer);

                view.Bind(ingredient);
                view.OnRemoveRequested += HandleRemoveRequested;
            }

            emptyState.SetActive(ingredients.Count == 0);
            clearButton.interactable = ingredients.Count > 0;
        }

        public void ShowPreview(PotionPreviewViewData preview)
        {
            potionPreviewView.Bind(preview);
            brewButton.interactable = true;
        }

        public void ClearPreview()
        {
            potionPreviewView.Clear();
            brewButton.interactable = false;
        }

        public void ShowFeedback(string message)
        {
            feedbackText.text = message;
        }

        private void HandleRemoveRequested(ItemInstance item)
        {
            OnIngredientRemoveRequested?.Invoke(item);
        }

        private void HandleClearRequested()
        {
            OnClearRequested?.Invoke();
        }

        private void HandleBrewRequested()
        {
            OnBrewRequested?.Invoke();
        }

        private void OnDestroy()
        {
            clearButton.onClick.RemoveListener(HandleClearRequested);
            brewButton.onClick.RemoveListener(HandleBrewRequested);
        }
    }
}