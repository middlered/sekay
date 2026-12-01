// Sekai.MusicScoreMaker.OutGame.Create.Content.MyMusicScoreSelectForCreateContent
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class MyMusicScoreSelectForCreateContent
{
    public MyMusicScoreSelectForCreateContent()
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

    private UniTask ExecuteCreateMusicScoreAsync()
    {
        // Async MoveNext: 1608 bytes, 91 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.TakeIngameBGMPlayer x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame x1
        // Async call: Sekai.SoundManager.AddUnloadIgnoreSoundBundle x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 3, 1804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    private void OnDecide()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ExecuteWithPublishLimitConfirmation);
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
        // Async MoveNext: 2156 bytes, 128 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyContentType x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.PlayCellStaggerFadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.Setup x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2168 bytes total.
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
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.OnResume(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.PlayCellStaggerFadeInAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
