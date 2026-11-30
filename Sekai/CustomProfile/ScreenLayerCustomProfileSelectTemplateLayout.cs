// Sekai.CustomProfile.ScreenLayerCustomProfileSelectTemplateLayout
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileSelectTemplateLayout
{
    public ScreenLayerCustomProfileSelectTemplateLayout()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private Texture GetTemplateLayoutTexture(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        // cmp w9, w19
        if (ArmCondition.LE) goto B6;
        if (ArmCondition.LS) goto B13;
        return Result();

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        CP.Base64Utility.Decode(/* … */);
        UnityEngine.ImageConversion.LoadImage(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 264 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B67;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B67;

    B6:
        if (x8 == 0) goto B11;
        // cmp w12, w10
        if (ArmCondition.HS) goto B52;
        // cmp w12, w10
        if (ArmCondition.LO) goto B53;

    B9:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B54;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B54;

    B12:
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B67;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x22 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelectTemplateLayout.GetTemplateLayoutTexture(/* … */);
        if (x22 == 0) goto B67;
        CustomProfile.TemplateLayoutButton.Refresh(/* … */);
        if (x8 == 0) goto B67;

    B27:
        if (x8 == 0) goto B67;
        // cmp w27, w8
        if (ArmCondition.GE) goto B40;
        if (x23 == 0) goto B67;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x22 == 0) goto B67;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelectTemplateLayout.GetTemplateLayoutTexture(/* … */);
        if (x24 == 0) goto B67;
        CustomProfile.TemplateLayoutButton.Refresh(/* … */);
        if (x8 != 0) goto B27;
        goto B67;

    B40:
        if (x22 == 0) goto B67;

    B42:
        // cmp w21, w8
        if (ArmCondition.GE) goto B49;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B67;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x22 != 0) goto B42;
        goto B67;

    B49:
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B62;

    B52:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B9;

    B53:
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B54:
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B64;

    B56:
        if (w8 == 0) goto B65;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        CP.LogUtility.LogError(/* … */);

    B62:
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B64:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B67:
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B10;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B9:
        return;

    B10:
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
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x8c
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x19 == 0) goto B16;
        TailCall(Sekai.ScreenLayerHeader.set_EnableMenuButton);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B8:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x8c
        if (ArmCondition.EQ) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x20 == 0) goto B17;
        ScreenLayerHeader.set_EnableMenuButton(/* … */);

    B16:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B17:
        UnresolvedCall();
    }

}
