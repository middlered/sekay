// Sekai.ScreenLayerVirtualLiveFrontView
namespace Sekai;

class ScreenLayerVirtualLiveFrontView
{
    public ScreenLayerVirtualLiveFrontView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected void AddEventTrigger(UIBehaviour ui, EventTriggerType triggerType, Action<BaseEventData> action)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.EventTrigger.Entry>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B15;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x22 == 0) goto B15;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    private void Close()
    {
        // Generated implementations: 3, 336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B11:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B9:
        UnresolvedCall();
    }

    private void ClosePreSelector()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B69;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B69;

    B6:
        if (x8 == 0) goto B62;
        if (w8 == 0) goto B39;

    B69:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B62;
        CallIndirect(x9);

    B14:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        goto B16;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        UnresolvedCall();
        if (x20 == 0) goto B62;
        UnresolvedCall();
        if (w0 == 0) goto B29;
        // cmp w2, #1
        if (ArmCondition.LT) goto B30;
        System.Array.Clear(/* … */);
        goto B30;

    B29:

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        SoundManager.PlaySEOneShot(/* … */);

    B32:
        if (x0 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        VirtualLivePenlightSelector.SetVisible(/* … */);

    B35:
        if (x0 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B73;
        VirtualLivePenlightSelector.SetVisible(/* … */);

    B73:
        return;

    B39:
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        goto B45;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B43:
        if (x0 == 0) goto B62;
        _ = Core.VirtualLive.GestureManager.IsSwingPenlightsDisable;
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B45:
        if (x0 == 0) goto B62;
        CallIndirect(x9);
        if (x0 == 0) goto B62;
        if (x9 == 0) goto B75;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B49;

    B75:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B77;
        goto B32;

    B76:
        CallIndirect(x9);
        if (x0 == 0) goto B32;

    B77:
        if (x9 == 0) goto B78;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B78:
        UnresolvedCall();
        goto B79;

    B59:

    B79:
        CallIndirect(x9);
        goto B32;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Vector2 GetDragVectorPenlight(Vector2 pointerPos, bool isLeft)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UIUtility.GetBelongedCanvas(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B7:
        // cmp x9, x8
        goto B10;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B9:

    B10:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B14;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    protected VirtualLiveJoystick GetJoystick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B9;
        // cmp w11, w13
        if (ArmCondition.LO) goto B6;
        // cmp x13, x12
        if (ArmCondition.EQ) goto B10;

    B6:
        // cmp w11, w12
        if (ArmCondition.LO) goto B8;

    B7:
        // cmp x9, x10
        if (ArmCondition.EQ) goto B12;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        // cmp w11, w12
        if (ArmCondition.LO) goto B8;
        goto B7;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private VirtualLiveAvatarMotionDialCell GetTouchAvatarMotionCell(Vector2 pointerPos)
    {
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w9 == 0) goto B51;

    B49:
        UIUtility.GetBelongedCanvas(/* … */);
        if (x0 != 0) goto B6;
        goto B47;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B49;

    B51:
        UnresolvedCall();
        UIUtility.GetBelongedCanvas(/* … */);
        if (x0 == 0) goto B47;

    B6:
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B8:
        // cmp x9, x8
        goto B11;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B10:

    B11:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B47;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B54;
        if (w8 == 0) goto B19;

    B16:
        if (x20 != 0) goto B55;
        goto B47;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        if (x20 == 0) goto B47;

    B55:
        VirtualLiveAvatarMotionLiveSelector.IsInDragArea(/* … */);
        if (w0 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B61;
        if ((w8 & (1UL << 0)) == 0) goto B62;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B59;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B59:
        // fcmp s13, #0.0
        if (x0 == 0) goto B47;
        _ = VirtualLiveAvatarMotionLiveSelector.ListViewItems;
        if (x0 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;

    B35:
        if (x0 == 0) goto B47;
        VirtualLiveAvatarMotionLiveSelector.CalcCellAngle(/* … */);
        if (x0 == 0) goto B47;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        _ = VirtualLiveAvatarMotionLiveSelector.ListViewInterval;
        // fcmp s12, s0
        if (ArmCondition.LS) goto B40;
        // fcmp s0, s9
        if (ArmCondition.MI) goto B35;
        goto B44;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B40:
        if (x0 == 0) goto B47;
        _ = VirtualLiveAvatarMotionLiveSelector.ListViewItems;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w12, w11
        if (ArmCondition.HS) goto B46;

    B44:

    B45:
        return Result();

    B46:
        // cmp x10, x9
        goto B45;

    B47:
        UnresolvedCall();
    }

    private VirtualLivePenlightColorDialCell GetTouchPenlightCell(Vector2 pointerPos, bool isLeft)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        // cmp w1, #0
        ScreenLayerVirtualLiveFrontView.GetDragVectorPenlight(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (w8 == 0) goto B7;

    B4:
        if (x19 != 0) goto B38;
        goto B32;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x19 == 0) goto B32;

    B38:
        VirtualLivePenlightSelector.IsInDragArea(/* … */);
        if (w0 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B42;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B42:
        // fcmp s13, #0.0
        _ = VirtualLivePenlightSelector.ListViewItems;
        if (x0 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B23;

    B22:
        // fcmp s0, s9
        if (ArmCondition.PL) goto B29;

    B23:
        _ = VirtualLivePenlightSelector.ListViewItems;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B22;
        VirtualLivePenlightSelector.CalcCellAngle(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        _ = VirtualLivePenlightSelector.ListViewInterval;
        // fcmp s12, s0
        if (ArmCondition.HI) goto B22;
        // cmp w11, w10
        if (ArmCondition.HS) goto B31;

    B29:

    B30:
        return Result();

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B31:
        // cmp x9, x8
        goto B30;

    B32:
        UnresolvedCall();
    }

    private void InitPenlightSelector(bool isLeft)
    {
        // Generated implementations: 21, 3988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B45;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();
        // cmp w20, #0
        UnresolvedCall();
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B43;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B14;
        // cmp w11, w13
        if (ArmCondition.LO) goto B11;
        // cmp x13, x12
        if (ArmCondition.EQ) goto B41;

    B11:
        // cmp w11, w12
        if (ArmCondition.LO) goto B49;

    B12:
        // cmp x9, x10
        if (ArmCondition.NE) goto B49;
        goto B49;

    B14:

    B49:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, #0
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if (x0 == 0) goto B43;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B43;
        UnresolvedCall();
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B43;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B43;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B43;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B43;
        TailCall(Unresolved);

    B41:
        // cmp w11, w12
        if (ArmCondition.LO) goto B49;
        goto B12;

    B43:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnChangeAppearanceCharacters(int[] characterIds)
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B5;
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (x0 == 0) goto B8;
        VirtualLiveStampLiveSelector.OnChangeAppearanceCharacters(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.VirtualLiveItemSelector.OnChangeAppearanceCharacters);

    B8:
        UnresolvedCall();
    }

    public void OnClickAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B7;
        CallIndirect(x8);
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.Close);

    B7:
        UnresolvedCall();
    }

    public void OnClickItem()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B4;
        CallIndirect(x8);
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.Close);

    B4:
        UnresolvedCall();
    }

    private void OnClickPenlightButton(bool isLeft)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B4:
        // cmp w22, #0
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        goto B28;

    B14:
        if (x20 == 0) goto B24;
        VirtualLivePenlightSelector.CloseUnitSelector(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        // cmp w22, #0
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);

    B28:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w22, w0
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B24;
        CallIndirect(x8);
        ScreenLayerVirtualLiveFrontView.Close(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B22:
        return;

    B23:
        TailCall(Sekai.VirtualLivePenlightSelector.SetVisible);

    B24:
        UnresolvedCall();
    }

    private void OnClickStamp(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x0 == 0) goto B5;
        Core.VirtualLive.StampViewBase.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void OnClickStamp()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B4;
        CallIndirect(x8);
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.Close);

    B4:
        UnresolvedCall();
    }

    private void OnClickTimeEvent(float time)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    public void OnCloseSelector()
    {
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.Open);
    }

    private void OnDestroy()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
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

    B33:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B13;
        if (x19 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        AssetManager.ForceDispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        AssetManager.ForceDispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetSubGameCharacterPenlightColors(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B17;

    B13:
        if (x19 == 0) goto B32;

    B15:
        return;

    B16:

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (w19 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B26;
        goto B27;

    B26:

    B27:
        // cmp x8, #0
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(/* … */);
        if (x20 == 0) goto B32;
        AssetManager.ForceDispose(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    public bool OnDragAction(Vector2 pointerPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        ScreenLayerVirtualLiveFrontView.GetTouchAvatarMotionCell(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B19;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B10:
        // cmn w1, #1
        if (ArmCondition.EQ) goto B19;
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        _ = VirtualLiveAvatarMotionLiveSelector.ListViewItems;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp w12, w11
        if (ArmCondition.LO) goto B42;
        // cmp x10, x9
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B42;
        UI.CustomButton.ResetScale(/* … */);

    B19:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B23;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B23:
        if (x20 == 0) goto B42;
        // cmp w8, w9
        if (ArmCondition.NE) goto B26;
        return Result();

    B26:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B35;
        if (x0 == 0) goto B42;
        _ = VirtualLiveAvatarMotionLiveSelector.ListViewItems;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp w12, w11
        if (ArmCondition.LO) goto B42;
        // cmp x10, x9
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B42;
        UI.CustomButton.ResetScale(/* … */);
        if (x0 == 0) goto B42;
        CallIndirect(x9);

    B35:
        if (x8 == 0) goto B42;
        if (x21 == 0) goto B38;
        _ = VirtualLiveAvatarMotionCell.MasterId;
        CallIndirect(x8);

    B38:
        if (x0 == 0) goto B42;
        UI.CustomButton.ScalePointerDown(/* … */);
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        SoundManager.PlaySEOneShot(/* … */);
        CP.NativePlugin.Haptic.Light(/* … */);
        return Result();

    B42:
        UnresolvedCall();
    }

    public void OnDragEndAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B12;
        _ = VirtualLiveAvatarMotionLiveSelector.ListViewItems;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.LO) goto B12;
        // cmp x10, x9
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomButton.ResetScale(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnDragEndPenlight(PointerEventData eventData, bool isLeft)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (x19 == 0) goto B17;
        // cmn w1, #1
        if (ArmCondition.EQ) goto B10;
        CallIndirect(x9);
        _ = VirtualLivePenlightSelector.ListViewItems;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.LO) goto B17;
        // cmp x10, x9
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomButton.ResetScale(/* … */);
        VirtualLivePenlightSelector.ResetSelectedIndex(/* … */);

    B10:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomButton.ResetScale(/* … */);
        _ = VirtualLivePenlightSelector.CurrentUnitSelector;
        if (x0 == 0) goto B17;
        return;

    B17:
        UnresolvedCall();
    }

    private bool OnDragPenlight(PointerEventData eventData, bool isLeft)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B69;
        // cmp w23, #0
        if (x22 == 0) goto B69;
        _ = VirtualLivePenlightSelector.CurrentUnitSelector;
        if (x0 == 0) goto B69;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        VirtualLivePenlightSelector.IsInDragAreaUnitListButton(/* … */);
        if (w0 == 0) goto B9;
        // cmp w23, #0
        if (x0 == 0) goto B69;
        VirtualLivePenlightSelector.OpenUnitSelector(/* … */);
        CP.NativePlugin.Haptic.Light(/* … */);
        goto B12;

    B9:
        _ = VirtualLivePenlightSelector.CurrentUnitSelector;
        if (x0 == 0) goto B69;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        ScreenLayerVirtualLiveFrontView.GetTouchPenlightCell(/* … */);
        VirtualLivePenlightSelector.IsInDragAreaOffButton(/* … */);
        // cmn w25, #1
        if (ArmCondition.EQ) goto B38;
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;

    B16:
        if (w8 == 0) goto B38;

    B17:
        _ = VirtualLivePenlightSelector.ListViewItems;
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B69;
        // cmp w12, w11
        if (ArmCondition.LO) goto B69;
        // cmp x10, x9
        if (ArmCondition.NE) goto B69;
        if (x0 == 0) goto B69;
        UI.CustomButton.ResetScale(/* … */);
        CallIndirect(x9);
        VirtualLivePenlightSelector.ResetSelectedIndex(/* … */);
        // cmp w8, w24
        if (ArmCondition.EQ) goto B39;

    B23:
        if (w24 == 0) goto B28;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (x0 == 0) goto B69;
        UI.CustomButton.ScalePointerDown(/* … */);
        goto B67;

    B28:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x0 == 0) goto B69;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B40;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        goto B41;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B36:
        if (x20 == 0) goto B69;
        // cmp w25, w8
        if (w8 != 0) goto B17;

    B38:
        // cmp w8, w24
        if (ArmCondition.NE) goto B23;

    B39:
        if (w8 == 0) goto B33;

    B40:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;

    B41:
        if (x20 == 0) goto B69;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;

    B79:
        goto B12;

    B43:
        // cmp w23, #0
        _ = VirtualLivePenlightColorDialCell.Color;
        if (x24 == 0) goto B69;
        CallIndirect(x9);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x26 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B53;

    B50:
        if (x26 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        AtlasImage.set_SpriteName(/* … */);

    B53:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (x0 == 0) goto B69;
        UI.CustomButton.ScalePointerDown(/* … */);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B67;
        _ = VirtualLivePenlightColorDialCell.Color;
        if (x25 == 0) goto B69;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if (x23 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B65;

    B62:
        if (x23 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        AtlasImage.set_SpriteName(/* … */);

    B65:
        if (x19 == 0) goto B69;
        VirtualLivePenlightSelector.SetOppositeUnitType(/* … */);
        CallIndirect(x9);

    B67:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        SoundManager.PlaySEOneShot(/* … */);
        CP.NativePlugin.Haptic.Light(/* … */);

    B12:
        return Result();

    B69:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B4;
        VirtualLiveStampSelector.Finish(/* … */);
        if (x0 == 0) goto B3;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 14, 2088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B8;
        goto B9;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B9;

    B8:
        // cmp w11, w10
        if (ArmCondition.HS) goto B11;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;
        goto B48;

    B11:
        // cmp x9, x8
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B21;
        // cmp w11, w13
        if (ArmCondition.LO) goto B18;
        // cmp x13, x12
        if (ArmCondition.EQ) goto B45;

    B18:
        // cmp w11, w12
        if (ArmCondition.LO) goto B22;

    B19:
        // cmp x9, x10
        if (ArmCondition.NE) goto B22;
        goto B22;

    B21:

    B22:
        if (x20 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);

    B24:
        ScreenLayerVirtualLiveFrontView.InitPenlightSelector(/* … */);
        ScreenLayerVirtualLiveFrontView.InitPenlightSelector(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerVirtualLiveFrontView.AddEventTrigger(/* … */);
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        if (x0 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        if (x21 == 0) goto B47;
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B47;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        Core.VirtualLive.StampViewBase.Setup(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        Core.VirtualLive.Tutorial.VirtualLiveTutorialView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B47;
        Core.VirtualLive.Tutorial.VirtualLiveTutorialView.PlayTutorial(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B45:
        // cmp w11, w12
        if (ArmCondition.LO) goto B22;
        goto B19;

    B47:
        UnresolvedCall();
    }

    public void OnPointerDownAction()
    {
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.OnClickAction);

    B9:
        UnresolvedCall();
    }

    private void OnPointerDownPenlight(PointerEventData eventData, bool isLeft)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #0
        if (x20 == 0) goto B18;
        _ = VirtualLivePenlightSelector.CurrentUnitSelector;
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        // cmp w22, #0
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UIUtility.GetBelongedCanvas(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B18;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 == 0) goto B12;
        if (x23 == 0) goto B13;

    B11:
        // cmp x9, x8
        goto B14;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B11;

    B13:

    B14:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = VirtualLivePenlightSelector.CurrentUnitSelector;
        if (x0 == 0) goto B18;
        UnitIconFancyScroll.IsInAreaWindowRect(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        VirtualLivePenlightSelector.CloseUnitSelector(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void OnRejectedItem()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.VirtualLiveItemSelector.OnRejectedItem);

    B5:
        UnresolvedCall();
    }

    private void Open()
    {
        // Generated implementations: 3, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B10:
        UnresolvedCall();
    }

    public void OpenErrorDialog(Action callback, string key = "MSG_ERROR_TO_TITLE")
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void PenlightSelectorOpenUnitSelector(PointerEventData eventData, bool isLeft)
    {
        // cmp w2, #0
        if (x0 == 0) goto B5;
        TailCall(Sekai.VirtualLivePenlightSelector.OpenUnitSelector);

    B5:
        UnresolvedCall();
    }

    public void PlayStamp(string stampName, int balloonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        Core.Live.LiveAssetBundleUtility.GetStampBalloonNameFromCache(/* … */);
        if (x0 == 0) goto B4;
        Core.VirtualLive.StampViewBase.Play(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetActiveActionSelector(bool isActive)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetActiveItemSelector(bool isActive)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetActiveStampSelector(bool isActive)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetActiveTimeEventButton(bool isActive, TimeEventType timeEventType, string textAssetName = "", bool withoutActionButton = false)
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B6:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (w21 == 0) goto B16;
        if (x0 == 0) goto B31;
        _ = ApplicationLocalSettings.VirtualLiveActionButton;
        if (w0 == 0) goto B20;
        // cmp w8, #4
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B28;
        // cmp w10, w12
        if (ArmCondition.LO) goto B13;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B26;

    B13:
        // cmp w10, w12
        if (ArmCondition.LO) goto B28;
        // cmp x9, x11
        if (ArmCondition.NE) goto B28;
        goto B27;

    B16:
        if (w8 == 0) goto B21;
        if (x20 == 0) goto B22;

    B18:
        if (x19 != 0) goto B25;
        goto B31;

    B20:
        return;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B31;

    B25:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B26:

    B27:

    B28:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x0 == 0) goto B31;
        TailCall(Sekai.UI.TimeEventImageView.Play);

    B31:
        UnresolvedCall();
    }

    private void SetMultiPenlightMode(bool isMulti, bool isLeft)
    {
        // Generated implementations: 2, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B64;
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

    B64:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B63;
        UnresolvedCall();
        // cmp w22, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B63;
        VirtualLivePenlightSelector.SetMultiMode(/* … */);
        if (x0 == 0) goto B63;
        VirtualLivePenlightSelector.SetMultiMode(/* … */);
        if (w23 == 0) goto B67;
        if (x0 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        VirtualLivePenlightSelector.Close(/* … */);
        // cmp w22, #0
        if (x0 == 0) goto B63;
        UI.CustomButton.SetActive(/* … */);

    B13:
        if (x0 == 0) goto B63;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B63;
        UI.CustomButton.SetActive(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        goto B48;

    B67:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B63;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        _ = VirtualLivePenlightSelector.CurrentCharacterColorData;
        if (w8 == 0) goto B71;
        if ((w25 & (1UL << 0)) != 0) goto B23;
        goto B29;

    B71:
        UnresolvedCall();
        if ((w25 & (1UL << 0)) == 0) goto B29;

    B23:
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        _ = VirtualLivePenlightSelector.CurrentCharacterColorData;
        if (w8 == 0) goto B73;
        if ((w25 & (1UL << 0)) == 0) goto B29;
        goto B38;

    B73:
        UnresolvedCall();
        if ((w25 & (1UL << 0)) != 0) goto B38;

    B29:
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        _ = VirtualLivePenlightSelector.CurrentCharacterColorData;
        if (w8 == 0) goto B77;
        if ((w25 & (1UL << 0)) == 0) goto B78;

    B33:
        if (x8 == 0) goto B63;
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x25 == 0) goto B63;
        VirtualLivePenlightSelector.SetColor(/* … */);
        goto B38;

    B77:
        UnresolvedCall();
        if ((w25 & (1UL << 0)) != 0) goto B33;

    B78:
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        VirtualLivePenlightSelector.SyncColorData(/* … */);

    B38:
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        VirtualLivePenlightSelector.Close(/* … */);
        // cmp w22, #0
        UnresolvedCall();
        if (x22 == 0) goto B63;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        VirtualLivePenlightSelector.Close(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x8 == 0) goto B63;
        UnresolvedCall();
        if (x24 == 0) goto B63;
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B48:
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        if (x22 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B63;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B63;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w23, w0
        if (ArmCondition.GE) goto B56;
        if (x22 == 0) goto B63;

    B56:
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B63;
        CallIndirect(x8);

    B58:
        return;

    B63:
        UnresolvedCall();
    }

    private void SetSelectorParent(Transform parent, int siblingIndex = -1)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Transform.SetParent(/* … */);
        // cmn w19, #1
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetTapBalloon(GestureManager gestureManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller)
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveCameraRotater>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        ScreenLayerVirtualLiveFrontView.SetActiveTimeEventButton(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B8;
        // cmp w8, #6
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        ScreenLayerVirtualLiveFrontView.SetupItemSelector(/* … */);
        TailCall(Sekai.ScreenLayerVirtualLiveFrontView.SetupPenlightSelector);

    B9:
        UnresolvedCall();
    }

    public virtual void SetupGestureManager(GestureManager gestureManager, Action resetParentGestureMgr)
    {
        // Generated implementations: 3, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x22 != 0) goto B9;
        goto B20;

    B8:
        UnresolvedCall();
        if (x22 == 0) goto B20;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x21 != 0) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        if (x21 == 0) goto B20;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B21;

    B16:
        UnresolvedCall();
        if (x21 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B19;
        // cmp x9, x1
        if (ArmCondition.NE) goto B21;

    B19:
        UnresolvedCall();
        TailCall(Unresolved);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void SetupItemSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        VirtualLiveItemSelector.SetController(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        if (w0 != 0) goto B10;
        goto B14;

    B9:
        CallIndirect(x9);
        if (w0 == 0) goto B14;

    B10:
        if (x20 != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterVirtualItemList(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B14:
        if (x0 == 0) goto B18;
        VirtualLiveItemSelector.SetPublishedVirtualItems(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    private void SetupPenlightSelector()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B5;
        if (x0 != 0) goto B6;
        goto B8;

    B5:
        if (x0 == 0) goto B8;

    B6:
        VirtualLivePenlightSelector.SetupSubGameCharacterSelector(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.VirtualLivePenlightSelector.SetupSubGameCharacterSelector);

    B8:
        UnresolvedCall();
    }

    protected CustomButton get_ActionButton()
    {
        return Result();
    }

    protected VirtualLiveCameraRotater get_CameraRotater()
    {
        return Result();
    }

    protected virtual bool get_IsDisplayAllItem()
    {
        return Result();
    }

    public Action<string, int> get_OnCustomStampAction()
    {
        return Result();
    }

    public Action<int> get_OnEmoteAction()
    {
        return Result();
    }

    public Action<int, VirtualLiveCurrencyType> get_OnItemAction()
    {
        return Result();
    }

    public Action<float> get_OnJumpAction()
    {
        return Result();
    }

    public Action<int, string, bool, VirtualLiveCurrencyType> get_OnMessageAction()
    {
        return Result();
    }

    public Action<PenlightColorData> get_OnPenlightColorLeftAction()
    {
        return Result();
    }

    public Action<PenlightColorData> get_OnPenlightColorRightAction()
    {
        return Result();
    }

    public Action<int> get_OnStampAction()
    {
        return Result();
    }

    protected CustomButton get_PenlightLeftButton()
    {
        return Result();
    }

    protected CustomImage get_PenlightLeftButtonMotiftifIcon()
    {
        return Result();
    }

    protected CustomButton get_PenlightRightButton()
    {
        return Result();
    }

    protected CustomImage get_PenlightRightButtonMotiftifIcon()
    {
        return Result();
    }

    protected VirtualLivePenlightSelector get_PenlightSelectorLeft()
    {
        return Result();
    }

    protected VirtualLivePenlightSelector get_PenlightSelectorRight()
    {
        return Result();
    }

    public ScreenShotUxGenerator get_ScreenShotUx()
    {
        return Result();
    }

    protected StampViewBase get_StampView()
    {
        return Result();
    }

    public Transform[] get_TimeEventButtonTransforms()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B13;

    B6:
        // cmp x21, x8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B10:
        // cmp x21, x8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.GE) goto B17;

    B20:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
    }

    public VirtualLiveTutorialView get_TutorialView()
    {
        return Result();
    }

    private void set_CameraRotater(VirtualLiveCameraRotater value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCustomStampAction(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnEmoteAction(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnItemAction(Action<int, VirtualLiveCurrencyType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnJumpAction(Action<float> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnMessageAction(Action<int, string, bool, VirtualLiveCurrencyType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPenlightColorLeftAction(Action<PenlightColorData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPenlightColorRightAction(Action<PenlightColorData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStampAction(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
