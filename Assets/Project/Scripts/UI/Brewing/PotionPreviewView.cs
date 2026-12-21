using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class PotionPreviewView : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text attributesText;
        [SerializeField] private ItemIconView itemIconView;

        public void Bind(PotionPreviewViewData data)
        {
            nameText.text = data.Name;
            attributesText.text = data.Attributes;

            itemIconView.Bind(data.Icon, data.Name);
        }

        public void Clear()
        {
            nameText.text = "No matching potion";
            attributesText.text = "Select a recipe combination";

            itemIconView.Bind(null);
        }
    }
}
