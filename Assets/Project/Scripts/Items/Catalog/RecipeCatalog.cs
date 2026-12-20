using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Items.Catalog
{
    [CreateAssetMenu(fileName = "RecipeCatalog", menuName = "PotionWright/Items/Recipe Catalog")]
    public class RecipeCatalog : ScriptableObject
    {
        [SerializeField] private List<RecipeDefinition> recipes = new List<RecipeDefinition>();

        public IReadOnlyList<RecipeDefinition> Recipes => recipes;
    }
}
