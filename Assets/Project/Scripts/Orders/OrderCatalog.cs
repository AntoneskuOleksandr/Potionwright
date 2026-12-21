using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Orders
{
    [CreateAssetMenu(fileName = "OrderCatalog", menuName = "PotionWright/Orders/Order Catalog")]
    public class OrderCatalog : ScriptableObject
    {
        [SerializeField] private List<OrderDefinition> orders = new List<OrderDefinition>();

        public IReadOnlyList<OrderDefinition> Orders => orders;
    }
}
