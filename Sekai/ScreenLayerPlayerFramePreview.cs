// Sekai.ScreenLayerPlayerFramePreview
namespace Sekai;

class ScreenLayerPlayerFramePreview
{
    public ScreenLayerPlayerFramePreview()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B24;

    B21:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B25;
        goto B18;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B24:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B25:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B31;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B29:
        if (x21 == 0) goto B18;
        _ = ScreenLayerHeader.IsMenuButtonShown;

    B31:
        if (x19 == 0) goto B18;
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 == 0) goto B35;
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B35:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        ScreenLayerPlayerFramePreviewPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B18:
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
        if (x8 == 0) goto B4;
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        FriendListItem.Dispose(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B4:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.EnableBlurByScreenLayer(/* … */);
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B10;
        if (x20 == 0) goto B11;

    B8:
        if (x19 == 0) goto B14;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B9;

    B14:
        UnresolvedCall();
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
        if (x0 != 0) goto B11;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.RemoveBlurByScreenLayer(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        ScreenLayerHeader.ShowMenuButton(/* … */);

    B17:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B10:
        UnresolvedCall();
    }

}
