using UnityEngine;

namespace PotionWright.UI
{
    [CreateAssetMenu(fileName = "ItemIconPalette", menuName = "PotionWright/UI/Item Icon Palette")]
    public class ItemIconPalette : ScriptableObject
    {
        [SerializeField] private Color iconColor;
        [SerializeField] private Color fallbackColor;

        public Color IconColor => iconColor;
        public Color FallbackColor => fallbackColor;
    }
}
