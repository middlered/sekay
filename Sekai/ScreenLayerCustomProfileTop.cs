// Sekai.ScreenLayerCustomProfileTop
namespace Sekai;

class ScreenLayerCustomProfileTop
{
    public ScreenLayerCustomProfileTop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenBootDone(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void OnClickBasicProfile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        UnresolvedCall();
    }

    private void OnClickCustomProfile()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B85;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B5:
        if (x20 == 0) goto B76;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x20 == 0) goto B78;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B80;
        // cmp w10, w9
        if (ArmCondition.LO) goto B74;
        // cmp x8, x1
        if (ArmCondition.NE) goto B74;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (x20 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B109:
        if (x9 == 0) goto B110;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B110:
        UnresolvedCall();
        goto B111;

    B33:

    B111:
        CallIndirect(x9);

    B35:
        if (x20 != 0) goto B86;
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B85;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B39:
        if (x20 == 0) goto B77;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x20 == 0) goto B81;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        if (x0 == 0) goto B83;
        // cmp w10, w9
        if (ArmCondition.LO) goto B75;
        // cmp x8, x1
        if (ArmCondition.NE) goto B75;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (x20 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B39;

    B61:
        UnresolvedCall();
        if (x0 == 0) goto B69;

    B112:
        if (x9 == 0) goto B113;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B113:
        UnresolvedCall();
        goto B114;

    B67:

    B114:
        CallIndirect(x9);

    B69:
        if (x20 != 0) goto B86;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B72;
        if (w23 != 0) goto B73;

    B72:
        ScreenLayerCustomProfileTop.SetGotoPlayerFrameSettingButton(/* … */);

    B73:
        return;

    B74:
        UnresolvedCall();
        goto B84;

    B75:
        UnresolvedCall();
        goto B84;

    B76:
        UnresolvedCall();
        goto B84;

    B77:
        UnresolvedCall();
        goto B84;

    B78:
        UnresolvedCall();
        goto B84;

    B79:
        UnresolvedCall();
        goto B84;

    B80:
        UnresolvedCall();
        goto B84;

    B81:
        UnresolvedCall();
        goto B84;

    B82:
        UnresolvedCall();
        goto B84;

    B83:
        UnresolvedCall();

    B84:

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        goto B100;
        goto B100;
        goto B104;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B112;
        goto B69;

    B103:
        UnresolvedCall();
        goto B108;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B109;
        goto B35;

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B5:
        UnresolvedCall();
    }

    private void SetGotoPlayerFrameSettingButton()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetUserPlayerFrame(/* … */);
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x20 == 0) goto B14;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (x21 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = PlayerFrameModel.IsSetting;
        if (x19 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

}
