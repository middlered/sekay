// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectHeaderView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchResultMusicScoreListSelectHeaderView
{
    public SearchResultMusicScoreListSelectHeaderView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask FadeInAsync(float duration = 0.2, CancellationToken ct)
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

    public UniTask FadeOutAsync(float duration = 0.2, CancellationToken ct)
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

    private string GetSearchCategoryText(SearchDetailDefines.SortCategoryType categoryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.GT) goto B8;
        if (w19 == 0) goto B14;
        // cmp w19, #1
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.WordingManager.Get);

    B8:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #3
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.WordingManager.Get);

    B13:
        return Result();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.WordingManager.Get);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(Sekai.WordingManager.Get);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B3:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;
        goto B4;
    }

    public void Setup(MusicScoreSearchCondition condition, Action onClickSearchCondition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B39;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x22 == 0) goto B39;
        if (x0 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B39;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmn w8, #1
        if (ArmCondition.EQ) goto B23;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterCustomMusicScoreTag(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B39;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Setup(/* … */);
        if (x0 == 0) goto B39;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Show(/* … */);
        if (w1 != 0) goto B26;

    B18:
        if (x0 == 0) goto B39;
        UIPartsMusicDifficultyLabel.Hide(/* … */);
        goto B29;

    B20:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmn w8, #1
        if (ArmCondition.NE) goto B13;

    B23:

    B24:
        if (x0 == 0) goto B39;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Hide(/* … */);
        if (w1 == 0) goto B18;

    B26:
        if (x0 == 0) goto B39;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        if (x0 == 0) goto B39;
        UIPartsMusicDifficultyLabel.Show(/* … */);

    B29:
        MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectHeaderView.GetSearchCategoryText(/* … */);
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B39;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B36:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

}
