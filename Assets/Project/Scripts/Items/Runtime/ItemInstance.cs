using System;
using System.Collections.Generic;

namespace PotionWright.Items
{
    public class ItemInstance
    {
        public ItemDefinition Definition { get; }
        public IReadOnlyList<AttributeValue> Attributes { get; }
        public ItemInstance(ItemDefinition definition, IReadOnlyList<AttributeValue> attributes = null)
        {
            Definition = definition;
            Attributes = attributes != null
                ? new List<AttributeValue>(attributes)
                : Array.Empty<AttributeValue>();
        }
    }
}
