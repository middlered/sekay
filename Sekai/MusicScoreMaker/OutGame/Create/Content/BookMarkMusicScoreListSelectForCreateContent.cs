// Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class BookMarkMusicScoreListSelectForCreateContent
{
    public BookMarkMusicScoreListSelectForCreateContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private UniTask ApplyFilterAsync(int index, CancellationToken ct)
    {
        // Async MoveNext: 2580 bytes, 180 blocks, 71 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyFilter x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.FadeInListAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.FadeOutListAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.RefreshFilterTab x1
        // Generated implementations: 2, 2592 bytes total.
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

    private UniTask ExecuteCreateMusicScoreAsync()
    {
        // Async MoveNext: 3268 bytes, 185 blocks, 72 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.HandleMusicScoreDeletedAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.TakeIngameBGMPlayer x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Async call: Sekai.SoundManager.AddUnloadIgnoreSoundBundle x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 3, 3464 bytes total.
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
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySortOrder(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
    }

    private void OnDecide()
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

    private void OnFiltered(MusicScoreFilterData filterData)
    {
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyFilter(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B7:
        UnresolvedCall();
    }

    private void OnMusicScoreDeleted(string id)
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.RemoveMusicScore(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B5:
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
        // Async MoveNext: 3768 bytes, 222 blocks, 86 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.FadeInListContentAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.PlayCellStaggerFadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.SetupAsync x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 3780 bytes total.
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
        // Async MoveNext: 968 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent.<>n__1 x1
        // Generated implementations: 2, 980 bytes total.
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
        // Async MoveNext: 1996 bytes, 118 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.InitializeLoading x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent.<>n__0 x1
        // Generated implementations: 2, 2008 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>.OnResume(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x20 == 0) goto B8;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.PlayCellStaggerFadeInAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnResume);

    B8:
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

    private void UpdateSelectedMusicScore(int dataIndex)
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
