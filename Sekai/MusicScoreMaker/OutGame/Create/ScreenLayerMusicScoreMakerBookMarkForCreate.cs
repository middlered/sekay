// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreate
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerBookMarkForCreate
{
    public ScreenLayerMusicScoreMakerBookMarkForCreate()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B5:
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B9:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x8 == 0) goto B2;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B4;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.Dispose(/* … */);
        TailCall(Unresolved);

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
        if (w8 == 0) goto B4;
        HeaderUtility.HideMenuButton(/* … */);
        HeaderUtility.HidePlayerInfo(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B4:
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask PauseAndExitAsync()
    {
        // Async MoveNext: 1132 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1144 bytes total.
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
