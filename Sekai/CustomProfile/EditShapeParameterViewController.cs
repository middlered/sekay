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
        CustomProfile.ColorShapeContentViewBase.set_OutlineColorId(/* … */);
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
        if (x21 == 0) goto B12;
        if (x20 == 0) goto B12;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B12;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B12;

    B10:
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B12:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.Release()
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B34:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
        if (x21 == 0) goto B18;
        CustomProfile.GenerateShapeData.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<CustomProfile.ShapeCommand>(/* … */);
        if (x20 != 0) goto B38;
        goto B18;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;

    B27:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;
        goto B6;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B36:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateIconShapeData>(/* … */);
        if (x21 == 0) goto B18;
        CustomProfile.GenerateIconShapeData.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<CustomProfile.IconShapeCommand>(/* … */);
        if (x20 == 0) goto B18;

    B38:
        if (x0 == 0) goto B18;
        CustomProfile.EditCommandController.Execute(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);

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
        // Generated implementations: 7, 1488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;
        // cmp w12, w10
        if (ArmCondition.HS) goto B10;
        // cmp w12, w10
        if (ArmCondition.LO) goto B57;

    B50:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B53;
        goto B58;

    B52:
        UnresolvedCall();
        if (x8 == 0) goto B58;

    B53:
        // cmp w12, w10
        if (ArmCondition.HS) goto B61;
        // cmp w12, w10
        if (ArmCondition.LO) goto B62;

    B55:
        // cmp x10, x9
        UnresolvedCall();
        if (w8 != 0) goto B59;
        goto B63;

    B10:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B50;

    B57:
        UnresolvedCall();
        if (x8 != 0) goto B53;

    B58:
        UnresolvedCall();
        if (w8 == 0) goto B63;

    B59:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B60:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
        goto B107;

    B61:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B55;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B63:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B60;

    B64:
        if (w8 == 0) goto B105;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B106;

    B66:
        if (w8 == 0) goto B108;

    B67:
        UnityEngine.Object.op_Equality(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x23 == 0) goto B41;
        if (x9 == 0) goto B82;

    B80:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B80;

    B82:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B85;
        goto B41;

    B84:
        CallIndirect(x8);
        if (x22 == 0) goto B41;

    B85:
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B41;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B94;
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B41;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineAlpha;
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
        _ = CustomProfile.ColorShapeContentViewBase.OutlineSize;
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

    B94:
        if (x22 == 0) goto B41;
        if (x9 == 0) goto B99;

    B97:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B103;
        if (ArmCondition.NE) goto B97;

    B99:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B101;

    B100:
        UnresolvedCall();

    B101:
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B41;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B103:
        CallIndirect(x8);
        if (w9 != 0) goto B101;
        goto B100;

    B105:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B66;

    B106:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateIconShapeData>(/* … */);

    B107:
        UnresolvedCall();
        if (w8 != 0) goto B67;

    B108:
        UnresolvedCall();
        goto B67;

    B41:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.UpdateParameter(ProfileContentViewBase content)
    {
        return;
    }

}
