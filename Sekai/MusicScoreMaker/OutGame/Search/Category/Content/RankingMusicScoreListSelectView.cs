// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class RankingMusicScoreListSelectView
{
    public RankingMusicScoreListSelectView()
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
        // Async MoveNext: 1868 bytes, 122 blocks, 51 conditional branches.
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Async call: Sekai.UI.UIPartsTabGroup.SetSelectedIndexWithoutCallback x1
        // Async call: Sekai.UIPartsFilterButton.set_Filter x1
        // Generated implementations: 2, 1880 bytes total.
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

    public UniTask RefreshListAsync()
    {
        // Async MoveNext: 1028 bytes, 64 blocks, 27 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.ResetScrollContentPosition x1
        // Async call: Sekai.MusicScoreMaker.Outgame.RankingMusicScoreListView.Refresh x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    public UniTask SetupAsync(Action<int> onSelectMusicScore, Action<int> onSelectFilter, Action<int> onSelectRankingFilter, Action onClickFilterButton, Action<SortOrderBy> onChangeSortOrder)
    {
        // Async MoveNext: 1320 bytes, 91 blocks, 36 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.Setup x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Setup x1
        // Async call: Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate x1
        // Async call: Sekai.UIPartsFilterButton.SetCallback x1
        // Async call: Sekai.UIPartsFilterButton.set_Filter x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1332 bytes total.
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
