using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.UI
{
    public struct RecipeGuideItemViewData
    {
        public string Name;
        public Sprite Icon;
        public string Description;
        public IReadOnlyList<RecipeGuideIngredientViewData> Ingredients;
    }
}
