// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreate
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerDifficultySelectForCreate
{
    public ScreenLayerMusicScoreMakerDifficultySelectForCreate()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B8;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreatePresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B8:
        goto B6;

    B9:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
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
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
