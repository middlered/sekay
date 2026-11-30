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
        if (x0 == 0) goto B8;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B6;
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if (w0 == 0) goto B7;
        AutoLiveUtility.ShowConsecutiveAutoLiveEventMaintenanceDialog(/* … */);

    B6:
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B7:
        DialogUtility.ShowLiveResultEventMaintenanceDialog(/* … */);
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
        // Async MoveNext: 1792 bytes, 118 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AutoLiveUtility.IsRunningConsecutiveAutoLive x1
        // Async call: Sekai.AutoLiveUtility.IsWaitingAutoLive x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicSelectButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveToEventTopButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowInheritLimitStartDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRewardDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x1
        // Generated implementations: 2, 1804 bytes total.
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
