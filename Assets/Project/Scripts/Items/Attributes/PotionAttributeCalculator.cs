using System.Collections.Generic;

namespace PotionWright.Items
{
    public class PotionAttributeCalculator
    {
        public Dictionary<AttributeValue, float> CalculateAttributes(List<ItemInstance> items)
        {
            Dictionary<AttributeValue, float> attributes = new Dictionary<AttributeValue, float>();

            foreach (var item in items)
            {
                foreach (var attribute in item.Attributes)
                {
                    if (attributes.TryGetValue(attribute, out float value))
                        attributes[attribute] = value + attribute.Value;
                    else
                        attributes.Add(attribute, attribute.Value);
                }
            }

            return attributes;
        }
    }
}