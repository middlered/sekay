// Sekai.Result.State.SoloScoreDetailState
namespace Sekai.Result.State;

class SoloScoreDetailState
{
    public SoloScoreDetailState(ScreenLayerFreeLiveResult result)
    {
        TailCall(Sekai.Result.State.SoloResultBaseState..ctor);
    }

    public override void OnEnter()
    {
        if (x0 == 0) goto B3;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B3;
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        TailCall(Sekai.Result.State.SoloResultBaseState.OnEnter);

    B3:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        Result.State.SoloResultBaseState.OnExit(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B6;
        Result.SoloLiveScoreResult.PlayEndAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    protected override UniTaskVoid OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 1728 bytes, 128 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicScoreReviewButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.UpdateProgressButtonText x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.get_UsedCustomMusicScore x1
        // Async call: Sekai.Result.State.SoloResultBaseState.OnFinishStartAnimationAsync x1
        // Async call: Sekai.Result.State.SoloResultBaseState.get_IsDisplayableInfo x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveScreenShotButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowNewMusicAchievementsDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowUnlockChallengeLiveDialog x1
        // Generated implementations: 2, 1740 bytes total.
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
        TailCall(Sekai.Result.ScreenLayerFreeLiveResult.OnScoreSummaryDetailEnd);

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 2820 bytes, 198 blocks, 96 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ResultCharacter3D.MovePosition x1
        // Async call: Sekai.Result.ResultCharacter3D.Play x1
        // Async call: Sekai.Result.SoloLiveMusicInfo.PlayStartAnimation x1
        // Async call: Sekai.Result.SoloLiveScoreResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.get_ResultTitle x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 2832 bytes total.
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
