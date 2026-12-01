// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class NewArrivalMusicScoreListSelectView
{
    public NewArrivalMusicScoreListSelectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>..ctor);
    }

    public UniTask FadeInListAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 984 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.FadeInAsync x1
        // Generated implementations: 2, 996 bytes total.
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

    public UniTask FadeInListContentAsync(float duration = 0.2, CancellationToken ct)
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

    public UniTask FadeOutListAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 984 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.FadeOutAsync x1
        // Generated implementations: 2, 996 bytes total.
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

    public UniTask FadeOutListContentAsync(float duration = 0.2, CancellationToken ct)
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

    public override UniTask RefreshAsync()
    {
        // Async MoveNext: 1644 bytes, 109 blocks, 45 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView.<>n__0 x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView.RefreshFilterTab x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView.SetupFilterButtonIcon x1
        // Async call: Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListView.Refresh x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.ResetScrollContentPosition x1
        // Generated implementations: 2, 1656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshFilterTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.GenericTabList<object, object>.Refresh);

    B4:
        UnresolvedCall();
    }

    public void RefreshList()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListView.Refresh);

    B3:
        UnresolvedCall();
    }

    public void RefreshVisibleCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.RefreshVisibleCells);

    B4:
        UnresolvedCall();
    }

    public UniTask SetupAsync(Action<int> onSelectMusicScore, Action<int> onSelectFilter, Action onClickFilterButton, Action<SortOrderBy> onChangeSortOrder)
    {
        // Async MoveNext: 1164 bytes, 74 blocks, 30 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView.SetupFilterButtonIcon x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.Setup x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Setup x1
        // Async call: Sekai.UIPartsFilterButton.SetCallback x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupFilterButtonIcon(bool isFiltered)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B2:
        UnresolvedCall();
    }

    public void UpdateCellBookmarkState(string musicScoreId, bool isBookmarked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateCellBookmarkState);

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
