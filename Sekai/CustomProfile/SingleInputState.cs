// Sekai.CustomProfile.SingleInputState
namespace Sekai.CustomProfile;

class SingleInputState
{
    public SingleInputState(EditContentState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void ExecuteCommandByCurrentControlType(EditCommandType commandType)
    {
        // cmp w1, #2
        if (ArmCondition.LE) goto B22;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #0xa
        if (ArmCondition.EQ) goto B24;
        // cmp w1, #0xb
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B15;
        TailCall(Sekai.CustomProfile.EditContentState.ExecuteEditCommandBy);

    B22:
        // cmp w1, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w1, #2
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B15;
        TailCall(Sekai.CustomProfile.EditContentState.ExecuteEditCommandBy);

    B4:
        if (x0 == 0) goto B15;
        TailCall(Sekai.CustomProfile.EditContentState.ExecuteEditCommandBy);

    B24:
        if (x0 == 0) goto B15;
        CustomProfile.EditContentState.ExecuteEditCommandBy(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ChangeStateTo);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.CustomProfile.EditContentState.ExecuteEditCommandBy);

    B8:
        return;

    B15:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;

    B5:
        // cmp x22, x10
        if (ArmCondition.GE) goto B11;
        // cmp x22, x10
        if (ArmCondition.GE) goto B11;
        if (x10 == 0) goto B10;
        // cmp x22, x11
        if (ArmCondition.HS) goto B25;
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B10:
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x22 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B17:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B20;
        // cmp x23, w8, sxtw
        if (ArmCondition.LT) goto B17;

    B19:
        goto B22;

    B20:
        // cmp w23, w8
        if (ArmCondition.HS) goto B25;

    B22:
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B10;
        CustomProfile.EditContentState.UpdateLatestRaycastHitContent(/* … */);
        CustomProfile.SingleInputState.UpdateControlType(/* … */);
        if (x0 == 0) goto B10;
        CustomProfile.EditContentState.UpdateCachedFontSizeIfEditTargetIsText(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void OnExit()
    {
        // cmp w1, #0
        // ccmp w1, #0xa, #4, ne
        if (ArmCondition.EQ) goto B2;
        CustomProfile.SingleInputState.ExecuteCommandByCurrentControlType(/* … */);

    B2:
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CustomProfile.FrameViewController.Refresh(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.CustomProfile.EditTargetUtilityButtonGroup.Refresh);

    B19:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B111;
        if (x21 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w23
        if (ArmCondition.EQ) goto B9;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B6;

    B8:
        goto B11;

    B9:
        // cmp w22, w8
        if (ArmCondition.HS) goto B112;

    B11:
        _ = UnityEngine.Touch.phase;
        // cmp w8, #2
        if (ArmCondition.LO) goto B16;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B21;
        if (w0 != 0) goto B99;
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B111;
        CustomProfile.EditContentState.UpdateLatestRaycastHitContent(/* … */);
        CustomProfile.SingleInputState.UpdateControlType(/* … */);
        goto B99;

    B16:
        if (x8 == 0) goto B111;
        if (x9 == 0) goto B111;
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;
        goto B40;

    B21:
        if (w1 != 0) goto B94;
        if (x8 == 0) goto B111;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        if (x0 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        CustomProfile.EditContentState.GetPressMenuTagFingerSet(/* … */);
        if (x0 == 0) goto B111;
        // cmp w8, #0
        if (ArmCondition.GT) goto B95;
        if (x0 == 0) goto B111;
        CustomProfile.EditContentState.DeselectEditTarget(/* … */);
        if (x0 == 0) goto B111;
        CustomProfile.EditContentState.BackTopState(/* … */);
        goto B95;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B40;

    B35:
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B40;
        if (w8 == 0) goto B75;

    B40:
        if (x8 == 0) goto B111;
        if (w8 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;
        goto B99;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B99;

    B45:
        if (x8 == 0) goto B111;
        if (x9 == 0) goto B111;
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B51;
        goto B99;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B99;

    B51:
        if (w8 != 0) goto B99;
        if (x0 == 0) goto B111;
        CustomProfile.EditContentState.GetPressMenuTagFingerSet(/* … */);
        if (x0 == 0) goto B111;
        // cmp w8, #0
        if (ArmCondition.GT) goto B99;
        if (x0 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        CustomProfile.EditContentState.ChangeEditTargetTo(/* … */);
        goto B99;

    B59:
        if (w1 != 0) goto B94;
        if (x8 == 0) goto B111;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B93;
        if (x8 == 0) goto B111;
        if (x9 == 0) goto B111;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.NE) goto B93;
        if (x0 == 0) goto B111;
        CustomProfile.EditContentState.GetPressMenuTagFingerSet(/* … */);
        if (x0 == 0) goto B111;
        // cmp w8, #0
        if (ArmCondition.GT) goto B95;
        if (x0 == 0) goto B111;
        CustomProfile.EditContentState.ChangeEditTargetTo(/* … */);
        goto B95;

    B75:
        if (x8 == 0) goto B111;
        CustomProfile.EditContentState.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.position;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B99;
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        CustomProfile.FrameViewController.SetActiveDestroyHandler(/* … */);
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        CustomProfile.FrameViewController.SetActiveRotationHandler(/* … */);
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        CustomProfile.FrameViewController.SetActiveScaleHandler(/* … */);
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        CustomProfile.FrameViewController.SetActiveDuplicateHandler(/* … */);
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        CustomProfile.EditTargetUtilityButtonGroup.Hide(/* … */);
        goto B99;

    B93:
        if (w1 == 0) goto B95;

    B94:
        CustomProfile.SingleInputState.ExecuteCommandByCurrentControlType(/* … */);

    B95:
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;

    B99:
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (w9 == 0) goto B119;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B105;
        goto B110;

    B119:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B110;

    B105:
        if (x8 == 0) goto B111;
        if (x8 == 0) goto B111;
        if (x0 == 0) goto B111;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B110;
        CustomProfile.SingleInputState.OnUpdateByControlUI(/* … */);

    B110:
        return;

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();
    }

    private void OnUpdateByControlUI(ref Touch touch)
    {
        // cmp w8, #2
        if (ArmCondition.LE) goto B26;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #0xb
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CustomProfile.FrameViewController.IsDownDuplicate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B16:
        return;

    B26:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.CustomProfile.SingleInputState.UpdateScale);

    B29:
        TailCall(Sekai.CustomProfile.SingleInputState.UpdateRotation);

    B30:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CustomProfile.FrameViewController.IsDownDestory(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B34:
        return;

    B2:
        CustomProfile.SingleInputState.UpdateMove(/* … */);
        if (x8 == 0) goto B17;
        TailCall(Sekai.CustomProfile.EditContentState.UpdateScreenEditParametersIfActive);

    B17:
        UnresolvedCall();
    }

    private void UpdateControlType(ref Touch touch)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = CustomProfile.FrameViewController.IsSelectedAnythingIgnoreLock;
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = CustomProfile.FrameViewController.SelectedType;
        // cmp w9, #0xa
        if (ArmCondition.EQ) goto B31;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        CustomProfile.FrameViewController.SetActiveDestroyHandler(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        CustomProfile.FrameViewController.SetActiveDuplicateHandler(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        // cmp w8, #3
        CustomProfile.FrameViewController.SetActiveRotationHandler(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        // cmp w8, #2
        CustomProfile.FrameViewController.SetActiveScaleHandler(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        CustomProfile.EditTargetUtilityButtonGroup.Hide(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        SoundManager.PlaySEOneShot(/* … */);

    B31:
        if (x8 != 0) goto B37;
        goto B38;

    B33:
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        if (x9 == 0) goto B38;

    B37:
        // cmp w9, #0
        return;

    B38:
        UnresolvedCall();
    }

    private void UpdateMove(ref Touch touch)
    {
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B13;
        CustomProfile.EditContentState.ScreenPointToLocalPointInContent(/* … */);
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w23
        if (ArmCondition.EQ) goto B8;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B5;

    B7:
        goto B10;

    B8:
        // cmp w22, w8
        if (ArmCondition.HS) goto B14;

    B10:
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B13;
        CustomProfile.EditContentState.ScreenPointToLocalPointInContent(/* … */);
        if (x0 == 0) goto B13;
        CustomProfile.EditContentState.UpdateMoveWithSnap(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void UpdateRotation(ref Touch touch)
    {
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Touch.position;
        if (x21 == 0) goto B18;
        CustomProfile.EditContentState.ScreenPointToLocalPointInContent(/* … */);
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w23
        if (ArmCondition.EQ) goto B12;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B9;

    B11:
        goto B14;

    B12:
        // cmp w22, w8
        if (ArmCondition.HS) goto B19;

    B14:
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B18;
        CustomProfile.EditContentState.ScreenPointToLocalPointInContent(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        CustomProfile.EditContentState.UpdateRotationWithSnap(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void UpdateScale(ref Touch touch)
    {
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.rotation;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Touch.position;
        if (x21 == 0) goto B26;
        CustomProfile.EditContentState.ScreenPointToLocalPointInContent(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B26;
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B17:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w23
        if (ArmCondition.EQ) goto B20;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B17;

    B19:
        goto B32;

    B20:
        // cmp w22, w8
        if (ArmCondition.HS) goto B27;

    B32:
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B26;
        CustomProfile.EditContentState.ScreenPointToLocalPointInContent(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        CustomProfile.EditContentState.UpdateScale(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

}
