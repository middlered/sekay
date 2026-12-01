// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchDetailContent
{
    public SearchDetailContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private void OnApplyFilteredMusicElement(int index)
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ApplyFilteredMusicElement(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.ApplyFilteredMusic);

    B3:
        UnresolvedCall();
    }

    private void OnApplyMusicFilterFreeWord(string word)
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ApplyMusicFilterFreeWord(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.ApplyFilteredMusics);

    B3:
        UnresolvedCall();
    }

    private void OnClearMusicFilter()
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ClearMusicFilter(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.ClearMusicFilter);

    B3:
        UnresolvedCall();
    }

    private void OnClearTagFilter()
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ClearFilteredTag(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.RefreshTagFilter);

    B3:
        UnresolvedCall();
    }

    private void OnDecidedSearch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B5;
        _ = MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.SelectedMusicId;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectBootData>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.PushContentWithTapGuard);

    B5:
        UnresolvedCall();
    }

    private void OnFilterTag()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterDialog.Show);

    B4:
        UnresolvedCall();
    }

    private void OnFocusMusicFilter()
    {
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ClearMusicFilter(/* … */);
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ApplyMusicFilterFreeWord(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.ApplyFilteredMusics);

    B6:
        UnresolvedCall();
    }

    private void OnFoundMusicScoreData(MusicScoreData musicScoreData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoBootData>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.PushContentWithTapGuard);

    B4:
        UnresolvedCall();
    }

    private void OnMusicScoreIdSearchButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.MusicScoreMaker.MusicScoreMakerMusicScoreIdSearchDialog.Show);
    }

    protected override UniTask OnPostSetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 1896 bytes, 79 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.DifficultyBackgroundChangeEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PreviewBackgroundVisibilityChangeEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailView.Setup x1
        // Async call: Sekai.OutGameEventDispatcher.Publish<__Il2CppFullySharedGenericType> x2
        // Async call: System.Action..ctor x6
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x5
        // Generated implementations: 2, 1908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask OnPreBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnSelectedMusicDifficulty(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.SetMusicDifficulty);

    B2:
        UnresolvedCall();
    }

    private void OnSelectedSortCategory(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel.ApplySortCategory);

    B2:
        UnresolvedCall();
    }

    protected override UniTask PlayBootAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1344 bytes, 85 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent.<>n__0 x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask PlayPostResumeAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1344 bytes, 85 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent.<>n__1 x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 2.
}
