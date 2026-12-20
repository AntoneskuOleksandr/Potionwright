using System;
using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Items
{
    [CreateAssetMenu(fileName = "New Potion Definition", menuName = "PotionWright/Items/Potion Definition")]
    public class PotionDefinition : ItemDefinition, IDefaultAttributeSource
    {
        private AttributeValue[] attributes = Array.Empty<AttributeValue>();
        public IReadOnlyList<AttributeValue> DefaultAttributes => attributes;
    }
}