// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchResultMusicScoreListSelectView
{
    public SearchResultMusicScoreListSelectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>..ctor);
    }

    public UniTask FadeInHeaderAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 1164 bytes, 67 blocks, 28 conditional branches.
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1176 bytes total.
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

    public UniTask FadeOutHeaderAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 1164 bytes, 67 blocks, 28 conditional branches.
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1176 bytes total.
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

    private void OnDestroy()
    {
        TailCall(Unresolved);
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
        // Async MoveNext: 1808 bytes, 117 blocks, 49 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectHeaderView.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectView.RefreshRankingFilterTabGroup x1
        // Async call: Sekai.UIPartsFilterButton.set_Filter x1
        // Generated implementations: 2, 1820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshHeader()
    {
        if (x9 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectHeaderView.Setup);

    B3:
        UnresolvedCall();
    }

    public UniTask RefreshListAsync()
    {
        // Async MoveNext: 980 bytes, 61 blocks, 26 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListView.Refresh x1
        // Generated implementations: 2, 992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshRankingFilterTabGroup()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B8;
        UI.UIPartsTabGroup.Show(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsTabGroup.Hide);

    B8:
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

    public void ResetListScrollPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.ResetScrollContentPosition);

    B4:
        UnresolvedCall();
    }

    public UniTask SetupAsync(Action<int> onSelectMusicScore, Action<int> onSelectRankingFilter, Action<SortOrderBy> onChangeSortOrder, Action onClickFilterButton, Action onClickSearchCondition)
    {
        // Async MoveNext: 1272 bytes, 88 blocks, 34 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectView.SetupFilterButtonIcon x1
        // Async call: Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.Setup x1
        // Async call: Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate x1
        // Async call: Sekai.UIPartsFilterButton.SetCallback x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1284 bytes total.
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
