// Sekai.Result.State.SoloEventResultState
namespace Sekai.Result.State;

class SoloEventResultState
{
    public SoloEventResultState(ScreenLayerFreeLiveResult result)
    {
        TailCall(Sekai.Result.State.SoloResultBaseState..ctor);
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
        if (w8 == 0) goto B15;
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
        if (w8 == 0) goto B18;
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B18:
        if (x0 == 0) goto B8;
        Result.ScreenLayerFreeLiveResult.ShowEventBreakTimeGauge(/* … */);
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B8:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        TailCall(Sekai.Result.State.SoloResultBaseState.OnExit);
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1732 bytes, 119 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicSelectButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveToEventTopButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.ShowDialogIfEventBreakPointMaxed x1
        // Async call: Sekai.Result.State.SoloResultBaseState.OnFinishStartAnimationAsync x1
        // Async call: Sekai.Result.State.SoloResultBaseState.get_IsDisplayableInfo x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowInheritLimitStartDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRewardDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x1
        // Generated implementations: 2, 1744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnNextProgress()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Result.ScreenLayerFreeLiveResult.OnEventResultEnd);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1316 bytes, 87 blocks, 39 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.EventResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1328 bytes total.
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

    // Generated implementations without a unique parent method: 1.
}
