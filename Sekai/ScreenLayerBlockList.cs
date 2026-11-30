// Sekai.ScreenLayerBlockList
namespace Sekai;

class ScreenLayerBlockList
{
    public ScreenLayerBlockList()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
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
        return;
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
        goto B35;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        if (x20 == 0) goto B35;
        // cmp w0, #0x53
        BlockList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B31;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.AddScreen(/* … */);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B27:
        if (x19 == 0) goto B35;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.set_EnableScreenShot);

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B30:
        return;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B35:
        UnresolvedCall();
    }

    private void OnOpenProfile(BlockUserViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B9:
        return;

    B10:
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
