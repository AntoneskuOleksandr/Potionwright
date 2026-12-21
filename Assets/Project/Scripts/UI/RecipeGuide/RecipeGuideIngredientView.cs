using System;
using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class RecipeGuideIngredientView : MonoBehaviour
    {
        [SerializeField] private ItemIconView itemIconView;
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text quantityText;
        [SerializeField] private GameObject separator;

        private void Awake()
        {
            if (itemIconView == null)
                throw new NullReferenceException("itemIconView is not assigned in the inspector.");
            if (itemNameText == null)
                throw new NullReferenceException("itemNameText is not assigned in the inspector.");
            if (quantityText == null)
                throw new NullReferenceException("quantityText is not assigned in the inspector.");
            if (separator == null)
                throw new NullReferenceException("separator is not assigned in the inspector.");
        }

        public void Bind(RecipeGuideIngredientViewData data, bool showSeparator)
        {
            itemNameText.text = data.Name;
            quantityText.text = $"x{data.Quantity}";
            itemIconView.Bind(data.Icon, data.Name);
            separator.SetActive(showSeparator);
        }
    }
}
