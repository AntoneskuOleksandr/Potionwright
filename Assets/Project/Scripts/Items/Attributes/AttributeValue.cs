using System;
using UnityEngine;

namespace PotionWright.Items
{
    [Serializable]
    public struct AttributeValue
    {
        [SerializeField] private AttributeDefinition attributeDefinition;
        [SerializeField] private float value;

        public AttributeDefinition AttributeDefinition => attributeDefinition;
        public float Value => value;

        public AttributeValue(AttributeDefinition definition, float value)
        {
            attributeDefinition = definition;
            this.value = value;
        }
    }
}
