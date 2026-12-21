using System;
using System.Collections.Generic;

namespace PotionWright.UI
{
    public interface IRecipeGuideView
    {
        event Action OnOpenRequested;
        event Action OnCloseRequested;

        void ShowItems(IReadOnlyList<RecipeGuideItemViewData> items);
        void SetVisible(bool visible);
    }
}
