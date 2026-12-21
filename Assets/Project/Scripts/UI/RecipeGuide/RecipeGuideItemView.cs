using System;
using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class RecipeGuideItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text potionNameText;
        [SerializeField] private TMP_Text potionDescriptionText;
        [SerializeField] private ItemIconView potionIconView;
        [SerializeField] private Transform ingredientsContainer;
        [SerializeField] private RecipeGuideIngredientView ingredientPrefab;

        private void Awake()
        {
            if (potionNameText == null)
                throw new NullReferenceException("potionNameText is not assigned in the inspector.");
            if (potionDescriptionText == null)
                throw new NullReferenceException("potionDescriptionText is not assigned in the inspector.");
            if (potionIconView == null)
                throw new NullReferenceException("potionIconView is not assigned in the inspector.");
            if (ingredientsContainer == null)
                throw new NullReferenceException("ingredientsContainer is not assigned in the inspector.");
            if (ingredientPrefab == null)
                throw new NullReferenceException("ingredientPrefab is not assigned in the inspector.");
        }

        public void Bind(RecipeGuideItemViewData data)
        {
            potionNameText.text = data.Name;
            potionDescriptionText.text = data.Description;
            potionIconView.Bind(data.Icon, data.Name);

            RenderIngredients(data);
        }

        private void RenderIngredients(RecipeGuideItemViewData data)
        {
            foreach (Transform child in ingredientsContainer)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }

            for (int i = 0; i < data.Ingredients.Count; i++)
            {
                var ingredientView = Instantiate(ingredientPrefab, ingredientsContainer);
                ingredientView.Bind(data.Ingredients[i], i > 0);
            }
        }
    }
}
