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
            Dictionary<IngredientDefinition, int> ingredients;

            foreach(var item in selectedItems)
            {
                if(item.Definition is IngredientDefinition)
                {
                    ingredients.Add(item.Definition, 1);
                }
            }

            _recipeMatcher.FindMatch(ingredients);

            return null;
        }
    }
}