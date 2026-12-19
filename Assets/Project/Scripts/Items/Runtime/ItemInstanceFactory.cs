using System.Collections.Generic;

namespace PotionWright.Items
{
    public class ItemInstanceFactory
    {
        public ItemInstance CreateItemInstance(ItemDefinition definition)
        {
            var attributes = (definition as IDefaultAttributeSource)?.DefaultAttributes;

            return new ItemInstance(definition, attributes);
        }

        public ItemInstance CreateItemInstance(ItemDefinition definition, IReadOnlyList<AttributeValue> attributes)
        {
            return new ItemInstance(definition, attributes);
        }
    }
}
