// Sekai.Core.Streaming.ScreenLayerStreamingLiveFrontView
namespace Sekai.Core.Streaming;

class ScreenLayerStreamingLiveFrontView
{
    public ScreenLayerStreamingLiveFrontView()
    {
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView..ctor);
    }

    private void CancelFocus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (x8 == 0) goto B15;
        UnresolvedCall();
        if (x9 == 0) goto B19;
        if (x8 == 0) goto B19;
        goto B11;

    B10:
        if (x8 == 0) goto B19;

    B11:
        // cmp x20, x9
        if (ArmCondition.GE) goto B16;
        // cmp x20, x21
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B19;
        UI.PenlightTalkButton.OnCancel(/* … */);
        goto B10;

    B15:
        return;

    B16:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    private void ClearPenlightTalkButtonEvents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B7;

    B5:

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B19;

    B7:
        if (x19 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B14:
        if (x20 == 0) goto B20;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B5;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);
        goto B6;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void CloseAllPenlightTalkButton()
    {
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B3;
        goto B5;

    B3:
        goto B5;

    B4:
        if (x8 == 0) goto B10;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B9;
        // cmp x21, x20
        if (ArmCondition.GE) goto B4;
        if (x0 == 0) goto B10;
        UI.PenlightTalkButton.CloseButton(/* … */);
        goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void HidePenlightTalkSelector()
    {
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B3;
        goto B5;

    B3:
        goto B5;

    B4:
        if (x8 == 0) goto B12;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B9;
        // cmp x21, x20
        if (ArmCondition.GE) goto B4;
        if (x0 == 0) goto B12;
        UI.PenlightTalkButton.CloseButton(/* … */);
        goto B4;

    B9:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    private Color MulAlphaColor(Color color, float alpha)
    {
        return Result();
    }

    private void OnFocusButton(PenlightTalkButton focusButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        Core.Streaming.ScreenLayerStreamingLiveFrontView.CancelFocus(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B14;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerVirtualLiveFrontView.OnInitComponent(/* … */);
        if (x22 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x20 == 0) goto B10;
        UI.PenlightTalkButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B7:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnSelectButton(int colorID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B7;
        goto B10;

    B7:
        goto B10;

    B8:
        UI.PenlightTalkButton.CloseButton(/* … */);

    B9:
        if (x8 == 0) goto B30;

    B10:
        // cmp x22, x9
        if (ArmCondition.GE) goto B14;
        // cmp x22, x21
        if (ArmCondition.GE) goto B9;
        if (x0 != 0) goto B8;
        goto B30;

    B14:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        if (x0 == 0) goto B30;
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (x0 == 0) goto B30;
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B28;
        // cmp w11, w10
        if (ArmCondition.LO) goto B28;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B29;

    B28:
        return;

    B29:
        CallIndirect(x9);
        Core.Streaming.StampView.PlaySetupAsPenlightTalk(/* … */);
        CallIndirect(x9);
        return;

    B30:
        UnresolvedCall();
    }

    public void SetTapBalloon(GestureManager gestureManager, StreamingLiveCheerMessageCanvas messageCanvas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B7;
        UnresolvedCall();

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void SetVisibleActionButton(bool visible)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public override void SetupGestureManager(GestureManager gestureManager, Action resetParentGestureMgr)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerVirtualLiveFrontView.SetupGestureManager(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B7;
        UnresolvedCall();

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B9;
        // cmp x9, x1
        if (ArmCondition.NE) goto B11;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void SetupPenlightTalkButtonEvent(UIBehaviour button, VirtualLiveJoystick joystick, bool isJoystickEvent)
    {
        // Generated implementations: 6, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.AddEventTrigger);

    B4:
        UnresolvedCall();
    }

    public void ShowPenlightTalkSelector(OperationNoticePenlightTalkPayload data)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        if (x20 == 0) goto B53;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B54;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B50;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B52;
        // cmp w21, #2
        if (ArmCondition.NE) goto B53;
        if (x24 == 0) goto B53;

    B21:
        Core.Streaming.ScreenLayerStreamingLiveFrontView.ClearPenlightTalkButtonEvents(/* … */);
        ScreenLayerVirtualLiveFrontView.GetJoystick(/* … */);
        if (x9 == 0) goto B54;
        if (x10 == 0) goto B54;
        if (x8 == 0) goto B54;

    B25:
        // cmp x25, x9
        if (ArmCondition.GE) goto B46;
        // cmp x25, x28
        if (ArmCondition.GE) goto B43;
        if (x8 == 0) goto B54;
        // cmp x25, x9
        if (ArmCondition.HS) goto B55;
        // cmp x25, x9
        if (ArmCondition.HS) goto B55;
        if ((w27 & (1UL << 31)) != 0) goto B43;
        // cmp w27, w26
        if (ArmCondition.GE) goto B43;
        // cmp w27, w9
        if (ArmCondition.GE) goto B43;
        if (x9 == 0) goto B54;
        // cmp w27, w10
        if (ArmCondition.HS) goto B55;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        Core.Streaming.ScreenLayerStreamingLiveFrontView.SetupPenlightTalkButtonEvent(/* … */);
        if (x8 == 0) goto B54;
        // cmp w27, w9
        if (ArmCondition.HS) goto B55;
        if (x9 == 0) goto B54;
        // cmp w27, w10
        if (ArmCondition.HS) goto B55;
        if (x22 == 0) goto B54;
        UI.PenlightTalkButton.OpenButton(/* … */);
        if (x8 != 0) goto B25;
        goto B54;

    B43:
        if (x22 == 0) goto B54;
        UI.PenlightTalkButton.HideButton(/* … */);
        if (x8 != 0) goto B25;
        goto B54;

    B46:
        if (x0 == 0) goto B54;
        UI.PenlightTalkImageView.Play(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        TailCall(UnityEngine.GameObject.SetActive);

    B50:
        if (x24 != 0) goto B21;
        goto B53;

    B52:
        if (x24 != 0) goto B21;

    B53:
        return;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    public void StartAutoPenlightControl()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B15;
        VirtualLivePenlightSelector.Close(/* … */);
        if (x0 == 0) goto B15;
        VirtualLivePenlightSelector.Close(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        _ = VirtualLivePenlightSelector.CurrentCharacterColorData;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = VirtualLivePenlightSelector.CurrentCharacterColorData;
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    public void StopAutoPenlightControl()
    {
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (x0 == 0) goto B9;
        VirtualLivePenlightSelector.SetColor(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void add_OnPenlightTalkSelected(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    protected override bool get_IsDisplayAllItem()
    {
        return Result();
    }

    public void remove_OnPenlightTalkSelected(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

}
