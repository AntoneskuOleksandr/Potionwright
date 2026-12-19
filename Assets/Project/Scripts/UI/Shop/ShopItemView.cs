using UnityEngine;
using TMPro;
using System;

public class ShopItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescriptionText;
    [SerializeField] private Sprite itemIcon;
    [SerializeField] private TMP_Text itemPriceText;
    [SerializeField] private TMP_Text itemAttributesText;

    private void Awake()
    {
        if (itemNameText == null)
            throw new NullReferenceException("itemNameText is not assigned in the inspector.");
        if (itemDescriptionText == null)
            throw new NullReferenceException("itemDescriptionText is not assigned in the inspector.");
        if (itemIcon == null)
            throw new NullReferenceException("itemIcon is not assigned in the inspector.");
        if (itemPriceText == null)
            throw new NullReferenceException("itemPriceText is not assigned in the inspector.");
        if (itemAttributesText == null)
            throw new NullReferenceException("itemAttributesText is not assigned in the inspector.");
    }
}
