using System.Collections.Generic;

namespace PotionWright.Items
{
    public class ItemInstance
    {
        public ItemDefinition Definition { get; }
        public IReadOnlyList<AttributeValue> Attributes { get; }
        public ItemInstance(ItemDefinition definition, IReadOnlyList<AttributeValue> attributes)
        {
            Definition = definition;
            Attributes = new List<AttributeValue>(attributes);
        }
    }
}
