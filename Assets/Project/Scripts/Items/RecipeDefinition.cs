using System.Collections.Generic;
using UnityEngine;

namespace PotionWright.Items
{
    [CreateAssetMenu(fileName = "New Recipe Definition", menuName = "PotionWright/Items/Recipe Definition")]
    public class RecipeDefinition : ItemDefinition
    {
        [SerializeField] private List<RecipeIngredient> ingredients;
    }
}