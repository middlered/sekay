// Sekai.Result.State.RankLiveEventResultState
namespace Sekai.Result.State;

class RankLiveEventResultState
{
    public RankLiveEventResultState(ScreenLayerRankLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if (x0 == 0) goto B7;
        RankLive.Result.ScreenLayerRankLiveResult.HideStamp(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B7;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        DialogUtility.ShowLiveResultEventMaintenanceDialog(/* … */);
        if (x0 == 0) goto B7;

    B10:
        RankLive.Result.ScreenLayerRankLiveResult.ShowEventBreakTimeGauge(/* … */);
        TailCall(Sekai.Result.State.RankLiveResultBaseState.OnEnter);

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
        // Async MoveNext: 1732 bytes, 114 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.SetActiveGoToEventButton x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.SetActiveToRankTopButton x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.ShowDialogIfEventBreakPointMaxed x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowInheritLimitStartDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRewardDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x1
        // Generated implementations: 2, 1744 bytes total.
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
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.OnEventResultEnd);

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
