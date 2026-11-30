// Sekai.Result.State.CheerfulEventResultState
namespace Sekai.Result.State;

class CheerfulEventResultState
{
    public CheerfulEventResultState(ScreenLayerCheerfulCarnivalLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void Dispose()
    {
        return;
    }

    public override void OnEnter()
    {
        if (x0 == 0) goto B10;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B10;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.HideStamp(/* … */);
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B13;
        DialogUtility.ShowLiveResultEventMaintenanceDialog(/* … */);
        if (x0 == 0) goto B10;

    B13:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.ShowEventBreakTimeGauge(/* … */);
        TailCall(Sekai.Result.State.CheerfulResultBaseState.OnEnter);

    B10:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1844 bytes, 124 blocks, 51 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetActivePublicRoomOnceAgainButton x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetActiveToEventTopButton x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.ShowDialogIfEventBreakPointMaxed x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowInheritLimitStartDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRewardDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x1
        // Generated implementations: 2, 1856 bytes total.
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
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.OnEventResultEnd);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTaskVoid PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1188 bytes, 78 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.EventResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
