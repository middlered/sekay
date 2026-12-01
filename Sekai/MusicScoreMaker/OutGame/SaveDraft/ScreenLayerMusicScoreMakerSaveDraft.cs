// Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraft
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class ScreenLayerMusicScoreMakerSaveDraft
{
    public ScreenLayerMusicScoreMakerSaveDraft()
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

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B4:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenManager.ForceBackUIScreen);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        goto B7;

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B20:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ResetSelectedSlot(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshSlotSelected);

    B6:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftView.Dispose);

    B3:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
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

}
