// Sekai.ScreenLayerRateChoiceGachaCardSelect
namespace Sekai;

class ScreenLayerRateChoiceGachaCardSelect
{
    public ScreenLayerRateChoiceGachaCardSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;

    B15:
        if (x2 == 0) goto B4;
        if (x0 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B19:
        ScreenLayerRateChoiceGachaCardSelectPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B20:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.EnableRenderArea(/* … */);
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B11;
        ScreenLayerRateChoiceGachaCardSelectView.Dispose(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectModel.Dispose);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenManager.EnableRenderArea);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ForceBackUIScreen);

    B11:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenLayerRateChoiceGachaCardSelectPresenter.IsSelectedCards(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x20 == 0) goto B9;
        TailJumpIndirect(x2);

    B7:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B8:
        TailCall(Sekai.ScreenLayerRateChoiceGachaCardSelectPresenter.ShowUndecidedConfirmDialog);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
