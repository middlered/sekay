// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreCreatorTopContent
{
    public MusicScoreCreatorTopContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    public override IContentBootData CreateDefaultBootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.Dispose(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose);

    B4:
        UnresolvedCall();
    }

    private UniTask ExecuteWithLoadingAsync(Func<CancellationToken, UniTask> modelOperation, CancellationToken ct)
    {
        // Async MoveNext: 1396 bytes, 89 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.FinishLoading x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.PlayLoadingLoopAsync x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1408 bytes total.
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

    private UniTask HideAsync(float duration = 0.2, CancellationToken ct)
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

    private void MoveProfileScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp x20, x9
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x20 == 0) goto B19;
        goto B15;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B19;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B19:
        UnresolvedCall();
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

    private void OnClickProfileButton()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent.MoveProfileScreen);
    }

    private void OnClickSortOrderButton(SortOrderBy sortOrderBy)
    {
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySortOrderToCellDataArray(/* … */);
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
        goto B15;

    B10:

    B15:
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
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplyFilter(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B5:
        UnresolvedCall();
    }

    private void OnMusicScoreDeleted(string id)
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.RemoveMusicScore(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.GetSelectedMusicScoreData(/* … */);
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
        MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnPause(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPause);

    B4:
        UnresolvedCall();
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 3244 bytes, 172 blocks, 66 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowMusicScoreDeletedError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent.ExecuteWithLoadingAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 3664 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPause(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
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

    protected override UniTask OnPreBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1720 bytes, 104 blocks, 44 conditional branches.
        // Generated implementations: 2, 1732 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnResume(/* … */);
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        Utility.UserDataUtility.GetResolvedDisplayUserName(/* … */);
        if (x20 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (x20 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B17;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.RefreshVisibleCells(/* … */);
        if (x0 == 0) goto B17;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnResume(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x20 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B17;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B17:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.CancelPrepareSyncPlayback);

    B2:
        UnresolvedCall();
    }

    private UniTask SetupAsync(long creatorId, CancellationToken token)
    {
        // Async MoveNext: 2476 bytes, 147 blocks, 60 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopView.SetupAsync x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 2488 bytes total.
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

    private UniTask ShowAsync(float duration = 0.2, CancellationToken ct)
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

    private void UpdateSelectedMusicScore(int dataIndex)
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.UpdateSelectedMusicScore(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
