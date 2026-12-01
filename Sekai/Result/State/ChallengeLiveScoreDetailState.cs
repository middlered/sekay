// Sekai.Result.State.ChallengeLiveScoreDetailState
namespace Sekai.Result.State;

class ChallengeLiveScoreDetailState
{
    public ChallengeLiveScoreDetailState(ScreenLayerChallengeLiveResult result)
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
        TailCall(Sekai.Result.State.ChallengeLiveResultBaseState.OnEnter);

    B3:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B6;
        Result.ChallengeLiveScoreResult.PlayEndAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    private UniTask OnFinishStartAnimationAsync()
    {
        // Async MoveNext: 5296 bytes, 370 blocks, 153 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ScreenLayerChallengeLiveResult.CheckChallengeLivePlayDayReward x1
        // Async call: Sekai.Result.ScreenLayerChallengeLiveResult.ShowChallengeStampDialog x1
        // Async call: Sekai.Result.ScreenLayerChallengeLiveResult.ShowCharacterRankExpDialog x1
        // Async call: Sekai.Result.ScreenLayerChallengeLiveResult.ShowCharacterRankUpDialog x1
        // Async call: Sekai.Result.ScreenLayerChallengeLiveResult.ShowCharacterRankUpRewardDialog x1
        // Async call: Sekai.Result.ScreenLayerChallengeLiveResult.ShowStageUpDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveScreenShotButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowNewMusicAchievementsDialog x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowUnlockChallengeLiveDialog x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Generated implementations: 2, 5308 bytes total.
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.Result.ScreenLayerChallengeLiveResult.ChangeStateTo);

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTask PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 3536 bytes, 239 blocks, 79 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Result.ChallengeLiveScoreResult.PlayColorfulPassAnimation x1
        // Async call: Sekai.Result.ChallengeLiveScoreResult.PlayGaugeCountUpFirst x1
        // Async call: Sekai.Result.ChallengeLiveScoreResult.PlayGaugeCountUpForColorfulPass x1
        // Async call: Sekai.Result.ChallengeLiveScoreResult.PlayStartAnimation x1
        // Async call: Sekai.Result.ResultCharacter3D.MovePosition x1
        // Async call: Sekai.Result.ResultCharacter3D.Play x1
        // Async call: Sekai.Result.SoloLiveMusicInfo.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.get_ResultTitle x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x3
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 3548 bytes total.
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
