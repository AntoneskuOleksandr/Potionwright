using System;

namespace PotionWright.Items
{
    [Serializable]
    public struct AttributeValue
    {
        public AttributeDefinition AttributeDefinition;
        public float Value;
    }
}
