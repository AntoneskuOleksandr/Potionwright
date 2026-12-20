using PotionWright.Items;
using PotionWright.Items.Catalog;
using System.Collections.Generic;

namespace PotionWright.Brewing
{
    public class RecipeMatcher
    {
        public RecipeMatcher(RecipeCatalog recipeCatalog)
        {

        }

        public RecipeDefinition FindMatch(IReadOnlyDictionary<IngredientDefinition, int> selectedIngredients)
        {
            return null;
        }
    }
}
