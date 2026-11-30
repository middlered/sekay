// Sekai.CustomProfile.FrameViewController
namespace Sekai.CustomProfile;

class FrameViewController
{
    public FrameViewController()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x10, x9
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B6;
        goto B45;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B6:
        goto B12;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        // cmp x9, x8

    B9:

    B10:
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B45;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B44;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B45;
        UnresolvedCall();
        if (x8 == 0) goto B45;
        // cmp w20, w9
        if (ArmCondition.HS) goto B46;
        if (x25 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x8 != 0) goto B22;
        goto B45;

    B21:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B22:
        // cmp w20, w9
        if (ArmCondition.HS) goto B46;
        if (x25 == 0) goto B45;
        // cmp w8, #9
        if (ArmCondition.HI) goto B11;
        TailJumpIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        // cmp x9, x8
        goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        // cmp x9, x8
        goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        // cmp x9, x8
        goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B40:
        goto B9;

    B41:
        goto B10;

    B42:
        goto B10;

    B43:
        goto B10;

    B44:
        return;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
    }

    private void ChangeActiveOf(Transform target, bool enable)
    {
        if (w2 == 0) goto B6;
        if (x19 == 0) goto B13;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B11;

    B6:
        if (x19 == 0) goto B13;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        TailCall(DG.Tweening.ShortcutExtensions.DOScale);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void ChangeEnableStatus(ProfileContentViewBase content)
    {
        if (x1 == 0) goto B42;
        if (w8 == 0) goto B4;
        if (x8 != 0) goto B5;
        goto B42;

    B4:
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (x8 == 0) goto B42;

    B5:
        goto B7;

    B6:
        if (x8 == 0) goto B42;

    B7:
        // cmp x22, x9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B42;
        // cmp w9, #0xa
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B6;

    B11:
        if (w8 == 0) goto B13;
        goto B14;

    B13:
        _ = CustomProfile.ProfileContentViewBase.IsValid;

    B14:
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        goto B17;

    B16:
        if (x8 == 0) goto B42;

    B17:
        // cmp x22, x9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B42;
        // cmp w9, #3
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B16;

    B21:
        if (w8 == 0) goto B23;
        goto B24;

    B23:
        _ = CustomProfile.ProfileContentViewBase.IsValid;

    B24:
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        goto B27;

    B26:
        if (x8 == 0) goto B42;

    B27:
        // cmp x22, x9
        if (ArmCondition.GE) goto B31;
        if (x0 == 0) goto B42;
        // cmp w9, #2
        if (ArmCondition.NE) goto B26;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B26;

    B31:
        if (w8 == 0) goto B33;
        goto B34;

    B33:
        _ = CustomProfile.ProfileContentViewBase.IsValid;

    B34:
        CallIndirect(x9);
        if (x20 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        goto B38;

    B37:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B41;

    B38:
        if (x0 == 0) goto B42;
        // cmp w9, #0xb
        if (ArmCondition.NE) goto B37;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B37;

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    public bool IsDownDestory()
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x10 == 0) goto B8;
        // cmp w11, #0xa
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:
        return Result();

    B7:
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool IsDownDuplicate()
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x10 == 0) goto B8;
        // cmp w11, #0xb
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:
        return Result();

    B7:
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public void Refresh()
    {
        return;
    }

    public void SetActiveDestroyHandler(bool active)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B8;
        // cmp w9, #0xa
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B2;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveDuplicateHandler(bool active)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B4:
        if (x0 == 0) goto B8;
        // cmp w9, #0xb
        if (ArmCondition.NE) goto B3;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveRotationHandler(bool active)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B8;
        // cmp w9, #3
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B2;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveScaleHandler(bool active)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B8;
        // cmp w9, #2
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Component.transform;
        CustomProfile.FrameViewController.ChangeActiveOf(/* … */);
        goto B2;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetForceButtonScale(ProfileContentViewBase editTarget, Vector3 scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x20 == 0) goto B39;
        CallIndirect(x9);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B15;
        goto B17;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B17;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B23;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B18:
        if (x20 == 0) goto B39;
        CallIndirect(x9);
        if (w0 == 0) goto B23;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B27;
        goto B29;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B29;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B34;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B30:
        if (x20 == 0) goto B39;
        CallIndirect(x9);
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B39;
        goto B38;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x19 == 0) goto B39;

    B38:
        TailCall(UnityEngine.Transform.set_localScale);

    B39:
        UnresolvedCall();
    }

    public void SetOptionButtonRotation(Quaternion rotation)
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    private void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
    {
        return;
    }

    private void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData)
    {
        return;
    }

    private void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (x1 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B5;
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        if (x1 == 0) goto B2;
        // cmp w8, #2
        return;

    B2:
        UnresolvedCall();
    }

    public bool get_CanUseClickEvent()
    {
        return Result();
    }

    public RectTransform get_DestroyButtonRectTransform()
    {
        return Result();
    }

    public RectTransform get_DuplicateButtonRectTransform()
    {
        return Result();
    }

    public bool get_EnableClickEvent()
    {
        return Result();
    }

    public bool get_IsSelectedAnythingIgnoreLock()
    {
        return Result();
    }

    public Action get_OnClick()
    {
        return Result();
    }

    public Action<EditCommandType> get_OnStartControl()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

    public RectTransform get_RotationButtonRectTransform()
    {
        return Result();
    }

    public RectTransform get_ScaleButtonRectTransform()
    {
        return Result();
    }

    public EditCommandType get_SelectedType()
    {
        if (x8 == 0) goto B4;
        // cmp w9, w10
        if (ArmCondition.HS) goto B5;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public Vector2 get_SpaceSize()
    {
        return Result();
    }

    public void set_CanUseClickEvent(bool value)
    {
        return;
    }

    private void set_DestroyButtonRectTransform(RectTransform value)
    {
        TailCall(Unresolved);
    }

    private void set_DuplicateButtonRectTransform(RectTransform value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableClickEvent(bool value)
    {
        return;
    }

    public void set_OnClick(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStartControl(Action<EditCommandType> value)
    {
        TailCall(Unresolved);
    }

    private void set_RotationButtonRectTransform(RectTransform value)
    {
        TailCall(Unresolved);
    }

    private void set_ScaleButtonRectTransform(RectTransform value)
    {
        TailCall(Unresolved);
    }

}
