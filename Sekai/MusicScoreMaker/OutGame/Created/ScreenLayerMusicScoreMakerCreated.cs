// Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreated
namespace Sekai.MusicScoreMaker.OutGame.Created;

class ScreenLayerMusicScoreMakerCreated
{
    public ScreenLayerMusicScoreMakerCreated()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    private UniTask InitializeAsync()
    {
        // Async MoveNext: 2824 bytes, 202 blocks, 82 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ApplyCategoryAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ApplyCategoryWithMusicScoreAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.PlayInAnimationAsync x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ResumeAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.SetupCategoryTab x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x5
        // Generated implementations: 2, 2836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B5:
        UnresolvedCall();

    B6:
        ScreenLayer.ShowComponentRoot(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.DisableTapScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
        goto B6;

    B13:
        UnresolvedCall();
        goto B28;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogException(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.ForceBackUIScreen(/* … */);
        return;

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.OnWillExit(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private UniTaskVoid PauseAndExitAsync()
    {
        // Async MoveNext: 1364 bytes, 78 blocks, 30 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask SetupPresenterAsync()
    {
        // Async MoveNext: 556 bytes, 33 blocks, 13 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreated.get_IsForwardInsert x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.Dispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.Setup x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool get_IsForwardInsert()
    {
        // cmp w8, #0
        return Result();
    }

}
