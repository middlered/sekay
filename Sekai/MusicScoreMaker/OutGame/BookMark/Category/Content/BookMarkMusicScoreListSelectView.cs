// Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectView
namespace Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content;

class BookMarkMusicScoreListSelectView
{
    public BookMarkMusicScoreListSelectView()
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
        // Async MoveNext: 2188 bytes, 144 blocks, 61 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListView.Refresh x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.ResetScrollContentPosition x1
        // Async call: Sekai.UI.CustomTextMesh.SetWordingText x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Async call: Sekai.UIPartsFilterButton.set_Filter x1
        // Generated implementations: 2, 2200 bytes total.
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
        // Async MoveNext: 1184 bytes, 77 blocks, 31 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectView.SetupFilterButtonIcon x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.Setup x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Setup x1
        // Async call: Sekai.UIPartsFilterButton.SetCallback x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Generated implementations: 2, 1196 bytes total.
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
