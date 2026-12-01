// Sekai.Result.State.SoloEventResultState
namespace Sekai.Result.State;

class SoloEventResultState
{
    public SoloEventResultState(ScreenLayerFreeLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B8;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if (w0 == 0) goto B14;
        AutoLiveUtility.ShowConsecutiveAutoLiveEventMaintenanceDialog(/* … */);
        goto B15;

    B14:
        DialogUtility.ShowLiveResultEventMaintenanceDialog(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B8;
        Result.ScreenLayerFreeLiveResult.ShowEventBreakTimeGauge(/* … */);

    B23:
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B8:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1796 bytes, 120 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AutoLiveUtility.IsRunningConsecutiveAutoLive x1
        // Async call: Sekai.AutoLiveUtility.IsWaitingAutoLive x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicScoreReviewButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicSelectButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveToEventTopButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.ShowDialogIfEventBreakPointMaxed x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowInheritLimitStartDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRewardDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x1
        // Generated implementations: 2, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnNextProgress()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Result.ScreenLayerFreeLiveResult.OnEventResultEnd);

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1280 bytes, 84 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.EventResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
