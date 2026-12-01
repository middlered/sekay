// Sekai.CustomProfile.EditShapeParameterViewController
namespace Sekai.CustomProfile;

class EditShapeParameterViewController
{
    public EditShapeParameterViewController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DecideSelectContent()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B3:
        UnresolvedCall();
    }

    private void OnDecideBorderColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.ToColorCode(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        CustomProfile.CustomProfileUtility.GetMasterColorFromColorCode(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        CustomProfile.ShapeContentView.set_OutlineColorId(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B12:
        UnresolvedCall();
    }

    private void OnDecideShapeColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.ToColorCode(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        CustomProfile.CustomProfileUtility.GetMasterColorFromColorCode(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        CustomProfile.ShapeContentView.set_MainColorId(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B12:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
        if (x20 == 0) goto B18;
        CustomProfile.GenerateShapeData.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<CustomProfile.ShapeCommand>(/* … */);
        if (x21 == 0) goto B18;
        CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand(/* … */);

    B6:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.Setup(ScreenLayerCustomProfileCardEditor editor, CustomProfileEditParameterSubWindow parent)
    {
        // Generated implementations: 7, 1224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        UnresolvedCall();
        CallConstructor<CustomProfile.EditShapeParameterViewController.<>c__DisplayClass12_0>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B41;
        if (x8 == 0) goto B9;
        // cmp w12, w10
        if (ArmCondition.HS) goto B10;
        // cmp w12, w10
        if (ArmCondition.LO) goto B11;

    B8:
        // cmp x10, x9
        goto B12;

    B9:
        goto B12;

    B10:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B8;

    B11:

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B41;
        _ = CustomProfile.ShapeContentView.MainAlpha;
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B41;
        _ = CustomProfile.ShapeContentView.OutlineAlpha;
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B41;
        _ = CustomProfile.ShapeContentView.OutlineSize;
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B41;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B41;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B41;
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B41;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B41:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.UpdateParameter(ProfileContentViewBase content)
    {
        return;
    }

}
