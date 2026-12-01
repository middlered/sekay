// Sekai.Result.State.SoloScoreSummaryState
namespace Sekai.Result.State;

class SoloScoreSummaryState
{
    public SoloScoreSummaryState(ScreenLayerFreeLiveResult result)
    {
        CallConstructor<Result.State.SoloResultBaseState>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B6;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B6;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x0 == 0) goto B6;
        Result.ScreenLayerFreeLiveResult.SetActiveMusicScoreReviewButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B6:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Result.State.SoloResultBaseState.OnExit(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B6;
        Result.SoloLiveScoreSummary.PlayEndAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 300 bytes, 14 blocks, 4 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.State.SoloResultBaseState.OnFinishStartAnimationAsync x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 312 bytes total.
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
        TailCall(Sekai.Result.ScreenLayerFreeLiveResult.ChangeStateTo);

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 2100 bytes, 142 blocks, 58 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.SoloLiveScoreSummary.PlayGaugeAnimation x1
        // Async call: Sekai.Result.SoloLiveScoreSummary.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2112 bytes total.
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
