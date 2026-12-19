using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Items.Catalog
{
    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "PotionWright/Items/Item Catalog")]
    public class ItemCatalog : ScriptableObject
    {
        [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

        public IReadOnlyList<ItemDefinition> Items => items;
    }
}
