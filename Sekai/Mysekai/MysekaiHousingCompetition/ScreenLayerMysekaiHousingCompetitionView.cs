// Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ScreenLayerMysekaiHousingCompetitionView
{
    public ScreenLayerMysekaiHousingCompetitionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySubmitEnable(bool enable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.ApplySubmitEnable);

    B3:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        AssetManager.DisposeImmediate(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureView.Dispose);

    B8:
        UnresolvedCall();
    }

    public ScreenshotCaptureView GetScreenshotCaptureView()
    {
        return Result();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 712 bytes, 39 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask HideLotteryResultAsync()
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

    public UniTask PlayInAnimationAsync()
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

    public UniTask PlayOutAnimationAsync()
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
        if (x9 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.UIPartsTabGroup.SetupReuseOrCreate(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void RefreshCurrentCompetition()
    {
        if (x9 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate);

    B4:
        UnresolvedCall();
    }

    public void RefreshForceLotteryButton()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.RefreshForceLotteryButton);

    B3:
        UnresolvedCall();
    }

    public void RefreshLotteryResult()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void Setup(MysekaiHousingCompetitionViewData viewData, Action<int> onTabIndexChanged, Action onSearchSubmitCallback, Action<int> onLotteryResultTabIndexChanged, Action onClickForceLottery, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked, Action onSubmitSelected, Action onShowSubmittedInfo, bool enableSubmitButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView.Setup(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public UniTask ShowAsync()
    {
        // Async MoveNext: 728 bytes, 42 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowLotteryResultAsync()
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

}
