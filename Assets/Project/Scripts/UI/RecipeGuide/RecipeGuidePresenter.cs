using PotionWright.Items;
using PotionWright.Items.Catalog;
using System;
using System.Collections.Generic;

namespace PotionWright.UI
{
    public class RecipeGuidePresenter : IDisposable
    {
        private readonly RecipeCatalog _recipeCatalog;
        private readonly IRecipeGuideView _view;

        public RecipeGuidePresenter(RecipeCatalog recipeCatalog, IRecipeGuideView view)
        {
            _recipeCatalog = recipeCatalog;
            _view = view;
        }

        public void Initialize()
        {
            _view.OnOpenRequested += OpenGuide;
            _view.OnCloseRequested += CloseGuide;

            RenderItems();
            _view.SetVisible(false);
        }

        private void RenderItems()
        {
            var items = new List<RecipeGuideItemViewData>();

            foreach (var recipe in _recipeCatalog.Recipes)
            {
                items.Add(MapToViewData(recipe));
            }

            _view.ShowItems(items);
        }

        private RecipeGuideItemViewData MapToViewData(RecipeDefinition recipe)
        {
            var potion = recipe.PotionDefinition;
            var ingredients = new List<RecipeGuideIngredientViewData>();

            foreach (var requirement in recipe.RecipeIngredients)
            {
                ingredients.Add(MapIngredientToViewData(requirement));
            }

            return new RecipeGuideItemViewData
            {
                Name = potion.DisplayName,
                Icon = potion.Icon,
                Description = potion.Description,
                Ingredients = ingredients
            };
        }

        private RecipeGuideIngredientViewData MapIngredientToViewData(RecipeIngredient requirement)
        {
            return new RecipeGuideIngredientViewData
            {
                Name = requirement.Ingredient.DisplayName,
                Icon = requirement.Ingredient.Icon,
                Quantity = requirement.Quantity
            };
        }

        private void OpenGuide()
        {
            _view.SetVisible(true);
        }

        private void CloseGuide()
        {
            _view.SetVisible(false);
        }

        public void Dispose()
        {
            _view.OnOpenRequested -= OpenGuide;
            _view.OnCloseRequested -= CloseGuide;
        }
    }
}
