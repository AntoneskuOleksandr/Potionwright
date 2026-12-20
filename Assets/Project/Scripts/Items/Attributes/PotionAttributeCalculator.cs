using System.Collections.Generic;

namespace PotionWright.Items
{
    public class PotionAttributeCalculator
    {
        public List<AttributeValue> CalculateAttributes(List<IngredientDefinition> ingredients)
        {
            List<AttributeValue> attributes = new List<AttributeValue>();

            foreach(var ingredient in ingredients)
            {
                ingredient.DefaultAttributes
            }

            return attributes;
        }
    }
}