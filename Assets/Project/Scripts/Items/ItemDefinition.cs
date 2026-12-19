using PotionWright.Core;
using UnityEngine;

namespace PotionWright.Items
{
    public abstract class ItemDefinition : Definition
    {
        [SerializeField, Min(0)] private int basePrice;
        public int BasePrice => basePrice;
        [SerializeField] private bool isStackable;
        public bool IsStackable => isStackable;
    }
}
