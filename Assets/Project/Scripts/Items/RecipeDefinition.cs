using PotionWright.Core;
using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Items
{
    [CreateAssetMenu(fileName = "New Recipe Definition", menuName = "PotionWright/Items/Recipe Definition")]
    public class RecipeDefinition : Definition
    {
        [SerializeField] private List<RecipeIngredient> ingredients;
        [SerializeField] private PotionDefinition potionDefinition;

        public IReadOnlyList<RecipeIngredient> Ingredients => ingredients;
        public PotionDefinition PotionDefinition => potionDefinition;
    }
}