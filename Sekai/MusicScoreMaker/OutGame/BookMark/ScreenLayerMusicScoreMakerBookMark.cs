// Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark
namespace Sekai.MusicScoreMaker.OutGame.BookMark;

class ScreenLayerMusicScoreMakerBookMark
{
    public ScreenLayerMusicScoreMakerBookMark()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask InitComponentAsync()
    {
        // Async MoveNext: 2852 bytes, 171 blocks, 69 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.ApplyCategoryWithMusicScoreAsync x1
        // Async call: Sekai.ScreenManager.ForceBackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x4
        // Generated implementations: 2, 2864 bytes total.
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

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B5:

    B6:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark.SetupPresenter);

    B7:
        goto B6;
    }

    protected override void OnExitScene()
    {
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.Dispose(/* … */);

    B15:
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.Dispose(/* … */);

    B22:
        TailCall(Unresolved);

    B23:
        return;

    B24:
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
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B6;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.ClearBackUIScreenOverride(/* … */);

    B6:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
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

    private void SetupPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B36;
        if (x21 != 0) goto B9;
        goto B7;

    B36:
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        CallIndirect(x9);
        if (x0 == 0) goto B41;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.Setup(/* … */);

    B9:
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B41:
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B22;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool get_IsForwardInsert()
    {
        // cmp w8, #0
        return Result();
    }

}
