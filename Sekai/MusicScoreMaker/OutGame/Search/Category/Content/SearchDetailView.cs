// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchDetailView
{
    public SearchDetailView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>..ctor);
    }

    public void ApplyFilteredMusic()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilteredMusicElement);

    B2:
        UnresolvedCall();
    }

    public void ApplyFilteredMusics()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilteredMusicElements);

    B2:
        UnresolvedCall();
    }

    public void ClearMusicFilter()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.Clear);

    B2:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.Dispose(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.Dispose);

    B4:
        UnresolvedCall();
    }

    public override UniTask RefreshAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterView.Refresh(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void RefreshTagFilter()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterView.Refresh);

    B2:
        UnresolvedCall();
    }

    public void Setup(Action onFocusMusicFilter, Action<string> onValueChangedMusicFilter, Action<string> onSubmitEditMusicFilter, Action<int> onFilteredMusic, Action onClearMusicFilter, Action onFilterTag, Action onClearTag, Action<int> onSelectedMusicDifficulty, Action<int> onSelectedSortCategory, Action onDecidedSearch, Action onMusicScoreIdSearchButtonClicked)
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x26 == 0) goto B9;
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.SetupMusicDifficultyLabels);

    B9:
        UnresolvedCall();
    }

    private void SetupMusicDifficultyLabels()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B5:
        if (w8 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 == 0) goto B20;
        if (x20 != 0) goto B24;
        goto B21;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w10 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B49;
        if (x0 == 0) goto B49;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B35;

    B30:
        if (x8 == 0) goto B49;
        // cmp w22, w9
        if (ArmCondition.HS) goto B51;
        // cmp w22, w9
        if (ArmCondition.HS) goto B51;
        if (x0 == 0) goto B49;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        // cmp w24, w22
        if (ArmCondition.NE) goto B30;

    B35:
        if (x8 == 0) goto B49;
        goto B39;

    B37:
        UnityEngine.GameObject.SetActive(/* … */);

    B38:
        if (x8 == 0) goto B49;

    B39:
        // cmp x10, w9, sxtw
        if (ArmCondition.GE) goto B50;
        // cmp w20, w9
        if (ArmCondition.HS) goto B51;
        if (w8 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;
        goto B45;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B45:
        if (x8 == 0) goto B49;
        // cmp w20, w9
        if (ArmCondition.HS) goto B51;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B37;

    B49:
        UnresolvedCall();

    B50:
        return;

    B51:
        UnresolvedCall();
    }

}
