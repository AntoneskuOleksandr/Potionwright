using System;

namespace PotionWright.Items
{
    [Serializable]
    public struct RecipeIngredient
    {
        private IngredientDefinition ingredient;
        private int quantity;
    }
}