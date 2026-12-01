// Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetail
namespace Sekai.MusicScoreMaker.OutGame;

class ScreenLayerMusicScoreDetail
{
    public ScreenLayerMusicScoreDetail()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B22;

    B5:
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        goto B8;

    B7:

    B8:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        goto B11;

    B22:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B23:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x8 == 0) goto B5;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Dispose(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.InitializeInAnimation(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Refresh(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh);

    B8:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Update()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter.OnUpdate);

    B2:
        UnresolvedCall();
    }

}
