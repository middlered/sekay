// Sekai.Result.State.CheerfulScoreDetailState
namespace Sekai.Result.State;

class CheerfulScoreDetailState
{
    public CheerfulScoreDetailState(ScreenLayerCheerfulCarnivalLiveResult result)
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
        ScreenLayerLiveResultBase.SetActiveOverlayButton(/* … */);
        if (x0 == 0) goto B5;
        ScreenLayerLiveResultBase.SetActiveProgressButton(/* … */);
        if (x0 == 0) goto B5;
        ScreenLayerLiveResultBase.SetActiveMusicAchievementButton(/* … */);
        if (x0 == 0) goto B5;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetupStamp(/* … */);
        TailCall(Sekai.Result.State.CheerfulResultBaseState.OnEnter);

    B5:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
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
        // Async MoveNext: 1152 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveScreenShotButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.ShowNewMusicAchievementsDialog x1
        // Generated implementations: 2, 1164 bytes total.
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
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.ChangeStateTo);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    protected override UniTaskVoid PlayStartAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1860 bytes, 130 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.Result.ResultCharacter3D.MovePosition x2
        // Async call: Sekai.Result.ResultCharacter3D.Play x1
        // Async call: Sekai.Result.SoloLiveScoreResult.PlayStartAnimation x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Generated implementations: 2, 1872 bytes total.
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
