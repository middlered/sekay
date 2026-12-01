// Sekai.CustomProfile.MultiInputState
namespace Sekai.CustomProfile;

class MultiInputState
{
    public MultiInputState(EditContentState parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x21 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;

    B40:
        // cmp x22, x10
        if (ArmCondition.GE) goto B46;
        // cmp x22, x10
        if (ArmCondition.GE) goto B46;
        if (x10 == 0) goto B45;
        // cmp x22, x11
        if (ArmCondition.HS) goto B33;
        UnresolvedCall();
        if (x8 != 0) goto B40;

    B45:
        UnresolvedCall();

    B46:
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.localRotation;
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.localScale;
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CustomProfile.FrameViewController.SetActiveDestroyHandler(/* … */);
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CustomProfile.FrameViewController.SetActiveRotationHandler(/* … */);
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CustomProfile.FrameViewController.SetActiveScaleHandler(/* … */);
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CustomProfile.FrameViewController.SetActiveDuplicateHandler(/* … */);
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CustomProfile.EditTargetUtilityButtonGroup.Hide(/* … */);

    B25:
        if (x0 == 0) goto B45;
        CustomProfile.EditContentState.UpdateCachedFontSizeIfEditTargetIsText(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x23 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;

    B75:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w22
        if (ArmCondition.EQ) goto B78;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B75;

    B77:
        goto B92;

    B78:
        // cmp w24, w8
        if (ArmCondition.HS) goto B33;

    B92:
        _ = UnityEngine.Touch.position;
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B86;

    B84:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B87;
        // cmp x23, w8, sxtw
        if (ArmCondition.LT) goto B84;

    B86:
        goto B89;

    B87:
        // cmp w23, w8
        if (ArmCondition.HS) goto B33;

    B89:
        _ = UnityEngine.Touch.position;
        return;

    B33:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // fcmp s3, s4
        if (ArmCondition.LE) goto B21;
        if (x0 == 0) goto B12;
        CustomProfile.EditContentState.ExecuteEditCommandBy(/* … */);

    B21:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine);

    B12:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B67;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        if (x23 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B37:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w22
        if (ArmCondition.EQ) goto B40;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B37;

    B39:
        goto B42;

    B40:
        // cmp w24, w8
        if (ArmCondition.HS) goto B68;

    B42:
        _ = UnityEngine.Touch.position;
        if (x8 == 0) goto B29;
        if (x22 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B46:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B49;
        // cmp x23, w8, sxtw
        if (ArmCondition.LT) goto B46;

    B48:
        goto B51;

    B49:
        // cmp w23, w8
        if (ArmCondition.HS) goto B68;

    B51:
        _ = UnityEngine.Touch.position;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w0 == 0) goto B56;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        CustomProfile.EditContentState.UpdateRotationWithSnap(/* … */);

    B56:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w0 == 0) goto B27;
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        CustomProfile.EditContentState.UpdateScale(/* … */);

    B27:

    B67:
        return;

    B29:
        UnresolvedCall();

    B68:
        UnresolvedCall();
    }

}
