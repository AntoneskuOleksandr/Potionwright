using PotionWright.Items;
using System.Collections.Generic;
using System.Linq;

namespace PotionWright.Brewing
{
    public class BrewingService
    {
        private readonly RecipeMatcher _recipeMatcher;
        private readonly PotionAttributeCalculator _potionAttributeCalculator;
        private readonly ItemInstanceFactory _itemInstanceFactory;
        private readonly Inventory _inventory;

        public BrewingService(
            RecipeMatcher recipeMatcher,
            PotionAttributeCalculator potionAttributeCalculator,
            ItemInstanceFactory itemInstanceFactory,
            Inventory inventory)
        {
            _recipeMatcher = recipeMatcher;
            _potionAttributeCalculator = potionAttributeCalculator;
            _itemInstanceFactory = itemInstanceFactory;
            _inventory = inventory;
        }

        public ItemInstance GetPreview(IReadOnlyList<ItemInstance> selectedItems)
        {
            if (selectedItems == null || selectedItems.Count == 0)
                return null;

            var ingredients = new Dictionary<IngredientDefinition, int>();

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

            if (recipe == null || recipe.PotionDefinition == null)
                return null;

            var attributes = _potionAttributeCalculator.CalculateAttributes(selectedItems);

            return _itemInstanceFactory.CreateItemInstance(recipe.PotionDefinition, attributes);
        }

        public bool TryBrew(IReadOnlyList<ItemInstance> selectedItems)
        {
            ItemInstance potion = GetPreview(selectedItems);

            if (potion == null)
                return false;

            Dictionary<ItemInstance, int> requiredIngredients = new();

            foreach (var item in selectedItems)
            {
                if (requiredIngredients.TryGetValue(item, out int quantity))
                    requiredIngredients[item] = quantity + 1;
                else
                    requiredIngredients.Add(item, 1);
            }

            foreach (var pair in requiredIngredients)
            {
                bool hasEnough = _inventory.Entries.Any(entry =>
                    ReferenceEquals(entry.ItemInstance, pair.Key) &&
                    entry.Quantity >= pair.Value);

                if (!hasEnough)
                    return false;
            }

            List<KeyValuePair<ItemInstance, int>> consumedIngredients = new List<KeyValuePair<ItemInstance, int>>();

            foreach (var pair in requiredIngredients)
            {
                if (!_inventory.TryRemoveItem(pair.Key, pair.Value))
                {
                    foreach (var consumed in consumedIngredients)
                        _inventory.AddItem(consumed.Key, consumed.Value);

                    return false;
                }

                consumedIngredients.Add(pair);
            }

            _inventory.AddItem(potion, 1);

            return true;
        }
    }
}