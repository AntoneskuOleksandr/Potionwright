using System;
using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Items
{
    [CreateAssetMenu(fileName = "New Ingredient Definition", menuName = "PotionWright/Items/Ingredient Definition")]
    public class IngredientDefinition : ItemDefinition
    {
        [SerializeField] private AttributeValue[] attributes = Array.Empty<AttributeValue>();
        public IReadOnlyList<AttributeValue> Attributes => attributes;
    }
}