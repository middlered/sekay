// Sekai.Result.State.RankLiveScoreResultState
namespace Sekai.Result.State;

class RankLiveScoreResultState
{
    public RankLiveScoreResultState(ScreenLayerRankLiveResult result)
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
        TailCall(Sekai.Result.State.RankLiveResultBaseState.OnEnter);
    }

    public override void OnExit()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 660 bytes, 32 blocks, 10 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.ChangeStateTo x1
        // Generated implementations: 2, 672 bytes total.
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
        return;
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1952 bytes, 135 blocks, 60 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.RankLiveScoreResult.PlayCountUp x1
        // Async call: Sekai.Result.RankLiveScoreResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1964 bytes total.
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
