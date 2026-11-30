// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultListView
{
    public LotteryResultListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySubmitEnable(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.ApplySubmitEnable);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 672 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayInAnimationAsync()
    {
        // Async MoveNext: 1008 bytes, 63 blocks, 28 conditional branches.
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 1008 bytes, 63 blocks, 28 conditional branches.
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStampAnimationIfNeededAsync()
    {
        // Async MoveNext: 1000 bytes, 63 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.PlayStampAnimationIfNeededAsync x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void RefreshForceLotteryButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.RefreshForceLotteryButton);

    B2:
        UnresolvedCall();
    }

    public void RefreshTabGroup()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate);

    B3:
        UnresolvedCall();
    }

    public void Setup(AssetBundleLoader assetBundleLoader, MysekaiHousingCompetitionViewData viewData, Action<int> onTabIndexChanged, Action onSearchSubmitCallback, Action<int> onLotteryResultTabIndexChanged, Action onClickForceLottery, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked, Action onSubmitSelected, Action onShowSubmittedInfo, bool enableSubmitButton)
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x26 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.Setup(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate);

    B6:
        UnresolvedCall();
    }

    private void SetupTabGroup(Action<int> onTabIndexChanged)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public UniTask ShowAsync()
    {
        // Async MoveNext: 688 bytes, 41 blocks, 14 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 700 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
