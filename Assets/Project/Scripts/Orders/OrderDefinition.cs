using PotionWright.Core;
using PotionWright.Items;
using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Orders
{
    [CreateAssetMenu(fileName = "New Order Definition", menuName = "PotionWright/Orders/Order Definition")]
    public class OrderDefinition : Definition
    {
        [SerializeField] private PotionDefinition requiredPotion;
        [SerializeField] private float reward;

        public PotionDefinition RequiredPotion => requiredPotion;
        public float Reward => reward;
    }
}