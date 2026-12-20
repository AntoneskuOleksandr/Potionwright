using PotionWright.Items;
using PotionWright.Items.Catalog;
using System.Collections.Generic;

namespace PotionWright.Brewing
{
    public class RecipeMatcher
    {
        private readonly RecipeCatalog _recipeCatalog;
        public RecipeMatcher(RecipeCatalog recipeCatalog)
        {
            _recipeCatalog = recipeCatalog;
        }

        public RecipeDefinition FindMatch(IReadOnlyDictionary<IngredientDefinition, int> selectedIngredients)
        {
            foreach (var recipe in _recipeCatalog.Recipes)
            {
                if (recipe.RecipeIngredients.Count != selectedIngredients.Count)
                    continue;

                bool isMatch = true;

                foreach (var recipeIngredient in recipe.RecipeIngredients)
                {
                    if (!selectedIngredients.TryGetValue(recipeIngredient.Ingredient, out int quantity)
                        || quantity != recipeIngredient.Quantity)
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                    return recipe;
            }

            return null;
        }
    }
}
