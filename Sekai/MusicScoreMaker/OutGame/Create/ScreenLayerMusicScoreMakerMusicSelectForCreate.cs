// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreate
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerMusicSelectForCreate
{
    public ScreenLayerMusicScoreMakerMusicSelectForCreate()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter.RefreshMusicList(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B5:
        if (x20 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.LO) goto B8;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B11;

    B8:

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B11:
        goto B9;

    B12:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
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
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
