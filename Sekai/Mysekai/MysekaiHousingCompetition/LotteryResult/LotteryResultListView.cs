// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultListView
{
    public LotteryResultListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySubmitEnable(bool enable, bool coverInteractable = true)
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView.SetEnable);

    B8:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayInAnimationAsync()
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStampAnimationIfNeededAsync()
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void RefreshForceLotteryButton()
    {
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetEnabled);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetDisabled);

    B13:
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
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
