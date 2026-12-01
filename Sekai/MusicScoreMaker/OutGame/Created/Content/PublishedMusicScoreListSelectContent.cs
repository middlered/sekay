// Sekai.MusicScoreMaker.OutGame.Created.Content.PublishedMusicScoreListSelectContent
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class PublishedMusicScoreListSelectContent
{
    public PublishedMusicScoreListSelectContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private void ApplySelectedMusicScore(int dataIndex)
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySelectedMusicScore(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.ApplySelectedMusicScore);

    B7:
        UnresolvedCall();
    }

    private void ApplySortOrder(SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySortOrder(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.Dispose);

    B4:
        UnresolvedCall();
    }

    private UniTask ExecuteDeleteMusicScoreAsync()
    {
        // Async MoveNext: 2692 bytes, 175 blocks, 71 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.RebuildMusicScoreListData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.ApplySelectedMusicScore x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ConfirmMusicScoreDeleteAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowMusicScoreDeleteCompleted x1
        // Async call: Sekai.Service.MusicScorePublishedDeleteService..ctor x1
        // Async call: Sekai.Service.MusicScorePublishedDeleteService.ExecuteAsync x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickDeleteButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterDialog.Show);

    B5:
        UnresolvedCall();
    }

    private void OnDecideButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B13;
        _ = MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.AppliedMusicScoreData;
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B14;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.TransitionForPlay(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFiltered(MusicScoreFilterData filterData)
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyFilter(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.ApplySelectedMusicScore);

    B8:
        UnresolvedCall();
    }

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.OnPause(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnPause);

    B5:
        UnresolvedCall();
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1556 bytes, 79 blocks, 32 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyContentType x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.Setup x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask OnPostExitAsync(CancellationToken ct)
    {
        // Async MoveNext: 1052 bytes, 64 blocks, 27 conditional branches.
        // Generated implementations: 2, 1064 bytes total.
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
        // Async MoveNext: 1780 bytes, 109 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1792 bytes total.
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
        // Async MoveNext: 1780 bytes, 109 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1792 bytes total.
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
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.OnResume);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.CancelPrepareSyncPlayback);

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
