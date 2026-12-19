using PotionWright.Items;
using UnityEngine;

namespace PotionWright.UI
{
    public struct ShopItemViewData
    {
        public ItemDefinition Definition;
        public string Name;
        public string Description;
        public Sprite Icon;
        public int Price;
        public string Attributes;
    }
}