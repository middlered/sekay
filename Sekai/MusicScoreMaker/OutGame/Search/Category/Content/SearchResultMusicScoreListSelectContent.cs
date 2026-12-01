// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchResultMusicScoreListSelectContent
{
    public SearchResultMusicScoreListSelectContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private UniTask ApplyRankingFilterAsync(int index, CancellationToken ct)
    {
        // Async MoveNext: 3780 bytes, 236 blocks, 94 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.ExecuteWithLoadingAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 4008 bytes total.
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

    private void ApplySortOrder(SortOrderBy sortOrder)
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySortOrder(/* … */);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        UnresolvedCall();
    }

    public override IContentBootData CreateDefaultBootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.Dispose(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.Dispose);

    B5:
        UnresolvedCall();
    }

    private UniTask ExecuteWithLoadingAsync(Func<CancellationToken, UniTask> modelOperation, CancellationToken ct)
    {
        // Async MoveNext: 1756 bytes, 107 blocks, 39 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.PlayLoadingLoopAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeInAsync(float duration, CancellationToken ct)
    {
        // Async MoveNext: 1496 bytes, 84 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Generated implementations: 2, 1508 bytes total.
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

    private UniTask FadeOutAsync(float duration, CancellationToken ct)
    {
        // Async MoveNext: 1496 bytes, 84 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Generated implementations: 2, 1508 bytes total.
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

    private void OnBookMarkButtonClicked(string id, bool isBookmarked)
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectView.UpdateCellBookmarkState);

    B7:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterDialog.Show);

    B4:
        UnresolvedCall();
    }

    private void OnClickSearchCondition()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.RequestBackContent);
    }

    private void OnDecideButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfo.AppliedMusicScoreData;
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.TransitionForPlay(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnFiltered(MusicScoreFilterData filterData)
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplyFilter(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B5:
        UnresolvedCall();
    }

    private void OnMusicScoreDeleted(string id)
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.RemoveMusicScore(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B5:
        UnresolvedCall();
    }

    private void OnMusicScoreReviewed(string id)
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectView.RefreshVisibleCells);

    B7:
        UnresolvedCall();
    }

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPause(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnPause);

    B4:
        UnresolvedCall();
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 3616 bytes, 209 blocks, 82 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PlayMusicScorePreviewInAnimation x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.ExecuteWithLoadingAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 3808 bytes total.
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

    protected override UniTask OnPostExitAsync(CancellationToken ct)
    {
        // Async MoveNext: 972 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.<>n__1 x1
        // Generated implementations: 2, 984 bytes total.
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

    private UniTask OnPostExitDetailAsync(CancellationToken ct)
    {
        // Async MoveNext: 2148 bytes, 120 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2160 bytes total.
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

    protected override UniTask OnPostSetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 1288 bytes, 64 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectView.SetupAsync x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x3
        // Generated implementations: 2, 1300 bytes total.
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
        // Async MoveNext: 2284 bytes, 151 blocks, 64 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.InitializeLoading x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.<>n__0 x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.ResetScrollContentPosition x1
        // Generated implementations: 2, 2296 bytes total.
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

    private UniTask OnPreEnterDetailAsync(CancellationToken ct)
    {
        // Async MoveNext: 2148 bytes, 120 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2160 bytes total.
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

    protected override void OnResume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnResume(/* … */);
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.SyncBookmarkStatus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnResume(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnSelectRankingFilter(int index)
    {
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnToCreatorButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfo.AppliedMusicScoreData;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopBootData>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.PushContentWithTapGuard);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.CancelPrepareSyncPlayback);

    B2:
        UnresolvedCall();
    }

    private UniTask RefreshViewAsync()
    {
        // Async MoveNext: 1092 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RequestBackContent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        _ = System.Threading.CancellationToken.None;
        if (x19 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B12;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.None;
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:

    B12:
        CallIndirect(x8);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private void UpdateSelectedMusicScore(int dataIndex)
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.ApplySelectedMusicScore(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
