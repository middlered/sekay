// Sekai.Result.State.MultiEventResultState
namespace Sekai.Result.State;

class MultiEventResultState
{
    public MultiEventResultState(ScreenLayerMultiLiveResult result)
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
        if (x0 == 0) goto B7;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x0 == 0) goto B7;
        Result.ScreenLayerMultiLiveResult.SetActiveMusicScoreReviewButton(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B25;
        DialogUtility.ShowLiveResultEventMaintenanceDialog(/* … */);
        if (x8 == 0) goto B7;

    B25:
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        EventBreakTimeController.ShowGaugeWithRefresh(/* … */);
        TailCall(Sekai.Result.State.MultiResultBaseState.OnEnter);

    B7:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1720 bytes, 113 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowDialogIfEventBreakPointMaxed x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowInheritLimitStartDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRewardDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x1
        // Async call: Sekai.UI.CustomButton.SetActive x1
        // Generated implementations: 2, 1732 bytes total.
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
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.CheckPrivateRoom);

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTaskVoid PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1152 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.EventResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
