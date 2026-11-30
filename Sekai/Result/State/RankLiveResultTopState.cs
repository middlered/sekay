// Sekai.Result.State.RankLiveResultTopState
namespace Sekai.Result.State;

class RankLiveResultTopState
{
    public RankLiveResultTopState(ScreenLayerRankLiveResult result)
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x0 == 0) goto B9;
        RankLive.Result.ScreenLayerRankLiveResult.SetActiveToRankTopButton(/* … */);
        if (x0 == 0) goto B9;
        RankLive.Result.ScreenLayerRankLiveResult.SetActiveGoToEventButton(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerLiveResultBase.HideResultTitle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Result.State.RankLiveResultBaseState.OnEnter);

    B9:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 772 bytes, 44 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.ChangeStateTo x1
        // Async call: Sekai.Result.RankLiveResultTop.PlayEndAnimation x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 784 bytes total.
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
        // Async MoveNext: 2068 bytes, 130 blocks, 58 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.RankLiveResultTop.PlayStartAnimation x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2080 bytes total.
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

    private UniTask WaitForEnableTap()
    {
        // Async MoveNext: 1080 bytes, 66 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
