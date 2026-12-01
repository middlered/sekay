// Sekai.Result.State.SoloScoreDetailState
namespace Sekai.Result.State;

class SoloScoreDetailState
{
    public SoloScoreDetailState(ScreenLayerFreeLiveResult result)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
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
        // Async MoveNext: 1832 bytes, 131 blocks, 51 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AutoLiveUtility.IsRunningConsecutiveAutoLive x1
        // Async call: Sekai.AutoLiveUtility.IsWaitingAutoLive x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetActiveMusicScoreReviewButton x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.UpdateProgressButtonText x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.get_UsedCustomMusicScore x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveScreenShotButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowNewMusicAchievementsDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowUnlockChallengeLiveDialog x1
        // Generated implementations: 2, 1844 bytes total.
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
        // Async MoveNext: 2716 bytes, 194 blocks, 79 conditional branches.
        // Async call: CP.LogUtility.WriteLog x2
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
        // Generated implementations: 2, 2728 bytes total.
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
