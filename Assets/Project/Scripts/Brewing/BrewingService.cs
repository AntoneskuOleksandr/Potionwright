using PotionWright.Items;
using System.Collections.Generic;

namespace PotionWright.Brewing
{
    public class BrewingService
    {
        private readonly RecipeMatcher _recipeMatcher;
        public BrewingService(RecipeMatcher recipeMatcher)
        {
            _recipeMatcher = recipeMatcher;
        }

        public ItemInstance GetPreview(IReadOnlyList<ItemInstance> selectedItems)
        {
            Dictionary<IngredientDefinition, int> ingredients = new Dictionary<IngredientDefinition, int>();

            foreach (var item in selectedItems)
            {
                if (item?.Definition is not IngredientDefinition ingredient)
                    return null;

                if (ingredients.TryGetValue(ingredient, out int quantity))
                    ingredients[ingredient] = quantity + 1;
                else
                    ingredients.Add(ingredient, 1);
            }

            RecipeDefinition recipe = _recipeMatcher.FindMatch(ingredients);



            return null;
        }
    }
}