// Sekai.Result.State.MultiItemRewardState
namespace Sekai.Result.State;

class MultiItemRewardState
{
    public MultiItemRewardState(ScreenLayerMultiLiveResult result)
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
        if (x0 == 0) goto B5;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B5;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B5;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x0 == 0) goto B5;
        Result.ScreenLayerMultiLiveResult.SetActiveMusicScoreReviewButton(/* … */);
        if (x0 == 0) goto B5;
        ScreenLayerLiveResultBase.SetActiveScreenShotButton(/* … */);
        TailCall(Sekai.Result.State.MultiResultBaseState.OnEnter);

    B5:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B8;
        Result.LiveReward.PlayEndAnimation(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Result.MultiLiveMusicInfo.PlayEndAnimation);

    B8:
        UnresolvedCall();
    }

    private UniTask OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1216 bytes, 81 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ScreenLayerMultiLiveResult.SetActiveMusicScoreReviewButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRankUpSubWindow x1
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnNextProgress()
    {
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTaskVoid PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1112 bytes, 77 blocks, 29 conditional branches.
        // Async call: Sekai.Result.LiveReward.PlayStartAnimation x1
        // Async call: Sekai.Result.ResultCharacter3D.MovePosition x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1124 bytes total.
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
