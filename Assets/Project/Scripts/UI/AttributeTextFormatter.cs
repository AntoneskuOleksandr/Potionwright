using PotionWright.Items;
using System.Collections.Generic;

namespace PotionWright.UI
{
    public static class AttributeTextFormatter
    {
        public static string FormatAttributes(IReadOnlyList<AttributeValue> attributes)
        {
            var attributesStrings = new List<string>();

            foreach (var attribute in attributes)
            {
                attributesStrings.Add($"{attribute.AttributeDefinition.DisplayName}: {attribute.Value}");
            }

            return attributesStrings.Count > 0 ? string.Join(", ", attributesStrings) : "None";
        }

        public static string FormatAttributes(ItemDefinition definition)
        {
            return definition is IDefaultAttributeSource source
                ? FormatAttributes(source.DefaultAttributes)
                : "None";
        }
    }
}