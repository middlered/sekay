// Sekai.ScreenLayerCollectionGachaResale
namespace Sekai;

class ScreenLayerCollectionGachaResale
{
    public ScreenLayerCollectionGachaResale()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B31;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;

    B6:
        if (x1 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B9:
        if (x8 == 0) goto B16;

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        ScreenLayerCollectionGachaResalePresenter.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B16:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B18:
        if (w8 == 0) goto B29;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B31:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetNextUIScreenType(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        // cmp w20, #0xca
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #0xd3
        if (ArmCondition.NE) goto B13;

    B12:
        return;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader);

    B15:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x0 == 0) goto B12;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToCollectionGachaResaleShopHeader);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        ScreenLayerCollectionGachaResaleModel.GetCurrentTabIndex(/* … */);
        if (x21 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xca
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerCollectionGachaSpinAnimation.BootData>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B13:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B14:
        UnresolvedCall();
    }

}
