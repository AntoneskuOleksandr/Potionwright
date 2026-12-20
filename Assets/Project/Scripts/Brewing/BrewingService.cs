using PotionWright.Items;
using System.Collections.Generic;

namespace PotionWright.Brewing
{
    public class BrewingService
    {
        private readonly RecipeMatcher _recipeMatcher;
        private readonly PotionAttributeCalculator _potionAttributeCalculator;
        private readonly ItemInstanceFactory _itemInstanceFactory;

        public BrewingService(RecipeMatcher recipeMatcher,
            PotionAttributeCalculator potionAttributeCalculator,
            ItemInstanceFactory itemInstanceFactory)
        {
            _recipeMatcher = recipeMatcher;
            _potionAttributeCalculator = potionAttributeCalculator;
            _itemInstanceFactory = itemInstanceFactory;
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

            if (recipe == null)
                return null;

            IReadOnlyList<AttributeValue> attributes = _potionAttributeCalculator.CalculateAttributes(selectedItems);

            ItemInstance previewItem = _itemInstanceFactory.CreateItemInstance(recipe.PotionDefinition, attributes);

            return previewItem;
        }
    }
}