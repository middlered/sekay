// Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectContent
namespace Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content;

class BookMarkMusicScoreListSelectContent
{
    public BookMarkMusicScoreListSelectContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private UniTask ApplyFilterAsync(int index, CancellationToken ct)
    {
        // Async MoveNext: 3748 bytes, 240 blocks, 96 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectContent.ExecuteWithLoadingAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 3976 bytes total.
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

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.Dispose);

    B4:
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

    private void OnBookMarkButtonClicked(string id, bool isBookmarked)
    {
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateCellBookmarkState);

    B12:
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

    private void OnClickSortOrderButton(SortOrderBy sortOrderBy)
    {
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.ApplySortOrderToCellDataArray(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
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
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.ApplyMusicScoreCellDataArray(/* … */);
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.ApplySelectedMusicScore(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B7:
        UnresolvedCall();
    }

    private void OnMusicScoreDeleted(string id)
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.RemoveMusicScore(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B5:
        UnresolvedCall();
    }

    private void OnMusicScoreReviewed(string id)
    {
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.RefreshVisibleCells);

    B12:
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
        // Async MoveNext: 4740 bytes, 267 blocks, 105 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectContent.ExecuteWithLoadingAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectView.SetupAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Setup x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 4752 bytes total.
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
        // Async MoveNext: 1064 bytes, 67 blocks, 28 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose x1
        // Generated implementations: 2, 1076 bytes total.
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
        // Async MoveNext: 2112 bytes, 124 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2124 bytes total.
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

    protected override UniTask OnPreBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1956 bytes, 123 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.InitializeLoading x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Generated implementations: 2, 1968 bytes total.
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
        // Async MoveNext: 2112 bytes, 124 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2124 bytes total.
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
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.SyncBookmarkStatus(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.CloseMusicScoreInfo(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x20 == 0) goto B12;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnResume(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnSelectFilterTab(int index)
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

    private void UpdateSelectedMusicScore(int dataIndex)
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.ApplySelectedMusicScore(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
