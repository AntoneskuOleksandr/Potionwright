using PotionWright.Core;
using PotionWright.Items;
using UnityEngine;

namespace PotionWright.Orders
{
    [CreateAssetMenu(fileName = "New Order Definition", menuName = "PotionWright/Orders/Order Definition")]
    public class OrderDefinition : Definition
    {
        [SerializeField] private string customerName;
        [SerializeField] private PotionDefinition requiredPotion;
        [SerializeField, Min(0)] private int reward;


        public string CustomerName => customerName;
        public PotionDefinition RequiredPotion => requiredPotion;
        public int Reward => reward;
    }
}