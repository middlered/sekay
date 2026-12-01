// Sekai.Result.State.SoloExpRewardState
namespace Sekai.Result.State;

class SoloExpRewardState
{
    public SoloExpRewardState(ScreenLayerFreeLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if (x0 == 0) goto B4;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B4;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B4;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x0 == 0) goto B4;
        Result.ScreenLayerFreeLiveResult.SetActiveMusicScoreReviewButton(/* … */);
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B4:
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
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Result.ExpReward.PlayEndAnimation);

    B5:
        UnresolvedCall();
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1868 bytes, 128 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AutoLiveUtility.IsRunningConsecutiveAutoLive x1
        // Async call: Sekai.AutoLiveUtility.IsWaitingAutoLive x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicScoreReviewButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicSelectButton x2
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x2
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowBondsRankUpDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowDifficultyUnlockSubWindow x1
        // Async call: Sekai.ScreenLayerLiveResultBase.UpdateProgressButtonText x2
        // Generated implementations: 2, 1880 bytes total.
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
        TailCall(Sekai.Result.ScreenLayerFreeLiveResult.OnRewardEnd);

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1788 bytes, 121 blocks, 56 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ExpReward.PlayStartAnimation x1
        // Async call: Sekai.Result.ResultCharacter3D.MovePosition x2
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1800 bytes total.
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
