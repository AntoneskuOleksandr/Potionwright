using System.Collections.Generic;
using static UnityEngine.EventSystems.EventTrigger;

namespace PotionWright.Items
{
    public class PotionAttributeCalculator
    {
        public IReadOnlyList<AttributeValue> CalculateAttributes(IReadOnlyList<ItemInstance> items)
        {
            Dictionary<AttributeDefinition, float> attributes = new Dictionary<AttributeDefinition, float>();

            foreach (var item in items)
            {
                foreach (var attributeValue in item.AttributeValues)
                {
                    if (attributes.TryGetValue(attributeValue.AttributeDefinition, out float value))
                        attributes[attributeValue.AttributeDefinition] = value + attributeValue.Value;
                    else
                        attributes.Add(attributeValue.AttributeDefinition, attributeValue.Value);
                }
            }

            List<AttributeValue> result = new List<AttributeValue>();

            foreach(var attribute in attributes)
            {
                result.Add(new AttributeValue(attribute.Key, attribute.Value));
            }

            return result;
        }
    }
}