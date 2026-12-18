using UnityEngine;

namespace PotionWright.Core
{
    public abstract class Definition : ScriptableObject
    {
        [SerializeField] private string displayName;
        public string DisplayName => displayName;
        [SerializeField] private string description;
        public string Description => description;
        [SerializeField] private Sprite icon;
        public Sprite Icon => icon;
    }
}