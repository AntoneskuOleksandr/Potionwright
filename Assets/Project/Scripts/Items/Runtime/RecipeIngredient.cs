using System;
using UnityEngine;

namespace PotionWright.Items
{
    [Serializable]
    public struct RecipeIngredient
    {
        [SerializeField] private IngredientDefinition ingredient;
        [SerializeField, Min(1)] private int quantity;

        public IngredientDefinition Ingredient => ingredient;
        public int Quantity => quantity;
    }
}