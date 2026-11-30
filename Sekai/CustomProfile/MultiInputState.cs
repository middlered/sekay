// Sekai.CustomProfile.MultiInputState
namespace Sekai.CustomProfile;

class MultiInputState
{
    public MultiInputState(EditContentState parent)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.FrameViewController;
        if (x0 == 0) goto B33;
        if (x0 == 0) goto B33;
        CustomProfile.EditContentState.UpdatePrevInputInfo(/* … */);
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.localRotation;
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B33;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.FrameViewController;
        if (x0 == 0) goto B33;
        CustomProfile.FrameViewController.SetActiveDestroyHandler(/* … */);
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.FrameViewController;
        if (x0 == 0) goto B33;
        CustomProfile.FrameViewController.SetActiveRotationHandler(/* … */);
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.FrameViewController;
        if (x0 == 0) goto B33;
        CustomProfile.FrameViewController.SetActiveScaleHandler(/* … */);
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.FrameViewController;
        if (x0 == 0) goto B33;
        CustomProfile.FrameViewController.SetActiveDuplicateHandler(/* … */);
        if (x0 == 0) goto B33;
        _ = CustomProfile.EditContentState.EditButtonGroup;
        if (x0 == 0) goto B33;
        CustomProfile.EditTargetUtilityButtonGroup.Hide(/* … */);

    B25:
        if (x0 == 0) goto B33;
        CustomProfile.EditContentState.UpdateCachedFontSizeIfEditTargetIsText(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        CustomProfile.EditContentState.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        if (x0 == 0) goto B33;
        CustomProfile.EditContentState.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        return;

    B33:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B12;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B12;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // fcmp s3, s4
        if (ArmCondition.LE) goto B9;
        if (x0 == 0) goto B12;
        CustomProfile.EditContentState.ExecuteEditCommandBy(/* … */);

    B9:
        if (x0 == 0) goto B12;
        _ = CustomProfile.EditContentState.WorkSpaceView;
        if (x0 == 0) goto B12;
        TailCall(Sekai.CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine);

    B12:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (w0 == 0) goto B28;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        CustomProfile.EditContentState.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        if (x0 == 0) goto B29;
        CustomProfile.EditContentState.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        if (x0 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w0 == 0) goto B16;
        if (x20 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        CustomProfile.EditContentState.UpdateRotationWithSnap(/* … */);

    B16:
        if (x0 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w0 == 0) goto B27;
        if (x20 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B29;
        _ = CustomProfile.EditContentState.EditTarget;
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        CustomProfile.EditContentState.UpdateScale(/* … */);

    B27:

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}
