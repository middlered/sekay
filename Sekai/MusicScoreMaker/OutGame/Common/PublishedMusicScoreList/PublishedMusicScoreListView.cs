// Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView
namespace Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList;

class PublishedMusicScoreListView
{
    public PublishedMusicScoreListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySelectedMusicScore(MusicScoreData musicScoreData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyMusicScoreData);

    B2:
        UnresolvedCall();
    }

    public void CancelPrepareSyncPlayback()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.CancelPrepareSyncPlayback);

    B2:
        UnresolvedCall();
    }

    public UniTask CloseMusicScoreInfo()
    {
        // Async MoveNext: 956 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.CloseMusicScoreInfo x1
        // Generated implementations: 2, 968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private UniTask FadeInListContentAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 664 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 676 bytes total.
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

    private UniTask FadeOutListContentAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 664 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 676 bytes total.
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
        if (x23 == 0) goto B24;
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B24;

    B4:
        // cmp x22, x9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B24;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        if (x8 == 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 != 0) goto B4;
        goto B24;

    B10:

    B11:
        if (x21 == 0) goto B24;
        // cmp w22, w8
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x22 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B24;

    B19:
        // cmp x21, x9
        if (ArmCondition.GE) goto B25;
        if (x0 == 0) goto B24;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        if (x8 == 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x8 != 0) goto B19;

    B24:
        UnresolvedCall();

    B25:

    B26:
        if (x19 == 0) goto B24;
        TailCall(Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListView.Refresh);

    B28:
        UnresolvedCall();
    }

    public void OnPause()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPause);

    B2:
        UnresolvedCall();
    }

    private UniTask OnPostExitDetailAsync(CancellationToken ct)
    {
        // Async MoveNext: 1988 bytes, 115 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2000 bytes total.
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
        // Async MoveNext: 1988 bytes, 115 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2000 bytes total.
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

    public void OnResume()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnResume);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayCellStaggerFadeInAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.PlayCellStaggerFadeInAsync);

    B4:
        UnresolvedCall();
    }

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 1208 bytes, 83 blocks, 38 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListView.Refresh x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListCellData.get_MusicScoreId x1
        // Async call: Sekai.UIPartsFilterButton.set_Filter x1
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(PublishedMusicScoreListViewData viewData, Action<SortOrderBy> onChangeSortOrder, Action<int> onSelectMusicScore, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action onDecideButtonClicked, Action onClickDeleteButton, Action onClickFilterButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.Setup(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UIPartsSortOrder.Setup(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B17;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.Setup(/* … */);
        if (x0 == 0) goto B17;
        UIPartsFilterButton.SetCallback(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w9 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B12:
        return;

    B13:
        UnresolvedCall();
        if (w9 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B15:
        if (x0 == 0) goto B17;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B17:
        UnresolvedCall();
    }

    private void SetupFilterButtonIcon(bool isFiltered)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B8:
        UnresolvedCall();
    }

    public IngameBGMPlayer TakeIngameBGMPlayer()
    {
        if (x0 == 0) goto B11;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.TakeIngameBGMPlayer);

    B11:
        UnresolvedCall();
    }

    public MusicScoreData get_AppliedMusicScoreData()
    {
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.get_AppliedMusicScoreData);

    B3:
        return Result();
    }

}
