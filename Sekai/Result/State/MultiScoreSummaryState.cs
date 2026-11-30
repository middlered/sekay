// Sekai.Result.State.MultiScoreSummaryState
namespace Sekai.Result.State;

class MultiScoreSummaryState
{
    public MultiScoreSummaryState(ScreenLayerMultiLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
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
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Result.State.MultiResultBaseState.OnEnter);

    B6:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Result.MultiLiveScoreSummary.EndTotalScoreIncreaseAnimation(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Result.MultiLiveScoreSummary.EndGaugeAnimation(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Result.MultiLiveScoreSummary.PlayEndAnimation(/* … */);
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B9:
        UnresolvedCall();
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 408 bytes, 16 blocks, 5 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 420 bytes total.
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
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.ChangeStateTo);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTaskVoid PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 2180 bytes, 151 blocks, 64 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.MultiLiveScoreSummary.PlayGaugeAnimation x1
        // Async call: Sekai.Result.MultiLiveScoreSummary.PlayResultSummaryAnimation x1
        // Async call: Sekai.Result.MultiLiveScoreSummary.PlayTotalScoreIncreaseAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2192 bytes total.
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
