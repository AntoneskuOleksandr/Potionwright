using PotionWright.Items;
using UnityEngine;

namespace PotionWright.UI
{
    public struct InventoryItemViewData
    {
        public string Name;
        public Sprite Icon;
        public int Quantity;
        public ItemInstance Item;
        public string Attributes;
    }
}