// Sekai.ScreenLayerOtherProfile
namespace Sekai;

class ScreenLayerOtherProfile
{
    public ScreenLayerOtherProfile()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private bool IsHideMenuButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        // cmp w8, #7
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        // cmp w8, #0
        // ccmp w8, #9, #4, ne
        return Result();

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #5
        if (ArmCondition.NE) goto B14;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.AddScreen(/* … */);
        goto B20;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.ShowBackground(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #7
        if (ArmCondition.NE) goto B27;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #0
        ScreenManager.AddScreen(/* … */);

    B27:
        TailCall(Sekai.ScreenLayerOtherProfileBase.OnBoot);

    B28:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B21;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;

    B6:
        ScreenManager.IsExistInScreenMap(/* … */);
        if (w0 == 0) goto B23;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B20;

    B19:
        HeaderUtility.HideMenuButton(/* … */);

    B20:
        TailCall(Sekai.ScreenLayerOtherProfileBase.OnInitComponent);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B14:
        if (x20 == 0) goto B21;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.set_EnableScreenShot(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B21:
        UnresolvedCall();
    }

    protected override void OnWillExitProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x19 == 0) goto B20;
        ScreenLayerHeader.UpdateExp(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        // cmp w8, #7
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

}
