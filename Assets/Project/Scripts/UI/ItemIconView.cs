using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class ItemIconView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text iconFallback;
        [SerializeField] private ItemIconPalette palette;

        private void Awake()
        {
            if (icon == null)
                throw new NullReferenceException("icon is not assigned in the inspector.");
            if (iconFallback == null)
                throw new NullReferenceException("iconFallback is not assigned in the inspector.");
            if (palette == null)
                throw new NullReferenceException("palette is not assigned in the inspector.");
        }

        public void Bind(Sprite sprite, string itemName = null)
        {
            bool hasIcon = sprite != null;

            icon.sprite = sprite;
            icon.color = hasIcon ? palette.IconColor : palette.FallbackColor;
            iconFallback.text = string.IsNullOrEmpty(itemName)
                ? "?"
                : itemName.Substring(0, 1).ToUpperInvariant();
            iconFallback.gameObject.SetActive(!hasIcon);
        }
    }
}
