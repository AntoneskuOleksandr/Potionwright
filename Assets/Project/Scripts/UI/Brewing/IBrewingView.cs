using System;
using System.Collections.Generic;
using PotionWright.Items;

namespace PotionWright.UI
{
    public interface IBrewingView
    {
        event Action<ItemInstance> OnIngredientRemoveRequested;
        event Action OnClearRequested;
        event Action OnBrewRequested;

        void ShowSelectedIngredients(IReadOnlyList<BrewingIngredientViewData> ingredients);

        void ShowPreview(PotionPreviewViewData preview);
        void ClearPreview();
        void ShowFeedback(string message);
    }
}