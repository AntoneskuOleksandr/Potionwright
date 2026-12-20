using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PotionWright.UI
{
    public class PotionPreviewView : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text attributesText;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text iconFallback;

        public void Bind(PotionPreviewViewData data)
        {
            nameText.text = data.Name;
            attributesText.text = $"Attributes: {data.Attributes}";

            SetIcon(data.Icon);
        }

        public void Clear()
        {
            nameText.text = "No matching potion";
            attributesText.text = "Attributes: —";

            SetIcon(null);
        }

        private void SetIcon(Sprite sprite)
        {
            bool hasIcon = sprite != null;

            icon.sprite = sprite;
            icon.color = hasIcon
                ? Color.white
                : new Color32(57, 75, 58, 255);

            iconFallback.gameObject.SetActive(!hasIcon);
        }
    }
}