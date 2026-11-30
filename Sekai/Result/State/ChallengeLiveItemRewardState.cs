// Sekai.Result.State.ChallengeLiveItemRewardState
namespace Sekai.Result.State;

class ChallengeLiveItemRewardState
{
    public ChallengeLiveItemRewardState(ScreenLayerChallengeLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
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
        ScreenLayerLiveResultBase.SetActiveScreenShotButton(/* … */);
        TailCall(Sekai.Result.State.ChallengeLiveResultBaseState.OnEnter);

    B5:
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
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B8;
        Result.LiveReward.PlayEndAnimation(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Result.SoloLiveMusicInfo.PlayEndAnimation);

    B8:
        UnresolvedCall();
    }

    private UniTask OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1248 bytes, 79 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowRankUpSubWindow x1
        // Generated implementations: 2, 1260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnNextProgress()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Result.ScreenLayerChallengeLiveResult.ChangeStateTo);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1080 bytes, 68 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Result.LiveReward.PlayStartAnimation x1
        // Async call: Sekai.Result.ResultCharacter3D.MovePosition x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1092 bytes total.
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
