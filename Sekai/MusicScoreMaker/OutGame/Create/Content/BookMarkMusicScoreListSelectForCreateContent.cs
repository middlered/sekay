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
        // Async MoveNext: 2892 bytes, 187 blocks, 75 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyFilter x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Generated implementations: 2, 2904 bytes total.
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
        // Async MoveNext: 3264 bytes, 185 blocks, 72 conditional branches.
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
        // Generated implementations: 3, 3460 bytes total.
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
        if (x8 == 0) goto B4;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySortOrderToCellDataArray(/* … */);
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
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray(/* … */);
        MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore(/* … */);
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
        // Async MoveNext: 4000 bytes, 228 blocks, 89 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplyMusicScoreCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.ApplySelectedMusicScore x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.CreateFilterTabs x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.CreateMusicScoreDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateModel.GetSelectedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateView.SetupAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 4012 bytes total.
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
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x21 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B8;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync(/* … */);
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
