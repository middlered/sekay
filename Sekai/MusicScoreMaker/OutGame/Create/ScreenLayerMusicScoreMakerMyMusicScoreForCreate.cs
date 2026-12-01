// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreate
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerMyMusicScoreForCreate
{
    public ScreenLayerMusicScoreMakerMyMusicScoreForCreate()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize(/* … */);
        if (x8 == 0) goto B7;
        Extensions.CanvasGroupExtensions.ShowImmediate(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B18;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogException(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenManager.ForceBackUIScreen);

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter.SetOnBackUIScreenOverride(/* … */);
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter.SetupCategoryTab(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B2;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreatePresenter.ClearBackUIScreenOverride(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B2:
        UnresolvedCall();
    }

}
