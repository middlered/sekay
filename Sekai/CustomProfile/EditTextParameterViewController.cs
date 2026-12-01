// Sekai.CustomProfile.EditTextParameterViewController
namespace Sekai.CustomProfile;

class EditTextParameterViewController
{
    public EditTextParameterViewController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DecideSelectContent()
    {
        if (x0 == 0) goto B4;
        CustomProfile.TextContentView.Refresh(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B4:
        UnresolvedCall();
    }

    private void InitializeData(out GenerateTextData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateTextData>(/* … */);
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.Value;
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.Align;
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.FontId;
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.FontSize;
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.OutlineSize;
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.OutlineColorId;
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.FontColorId;
        if (x0 == 0) goto B18;
        _ = CustomProfile.TextContentView.LineSpacing;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x19 == 0) goto B18;
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
    }

    private void OnDecideBorderColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        ColorUtility.ToColorCode(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        CustomProfile.CustomProfileUtility.GetMasterColorFromColorCode(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x20 == 0) goto B13;
        if (x1 == 0) goto B13;
        if (x0 == 0) goto B13;
        CustomProfile.TextContentView.Refresh(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B13:
        UnresolvedCall();
    }

    private void OnDecideFont(MasterFont masterFont)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CustomProfile.CustomProfileUtility.SetFont(/* … */);
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B10;
        CustomProfile.TextContentView.Refresh(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B10:
        UnresolvedCall();
    }

    private void OnDecideTextColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        ColorUtility.ToColorCode(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        CustomProfile.CustomProfileUtility.GetMasterColorFromColorCode(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x20 == 0) goto B13;
        if (x1 == 0) goto B13;
        if (x0 == 0) goto B13;
        CustomProfile.TextContentView.Refresh(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(Sekai.CustomProfile.CustomProfileEditParameterSubWindow.ResetOnClickCloseEvent);

    B13:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateTextData>(/* … */);
        if (x21 == 0) goto B24;
        CustomProfile.GenerateTextData.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        CallConstructor<CustomProfile.TextCommand>(/* … */);
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        CustomProfile.EditCommandController.Execute(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);

    B8:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.Setup(ScreenLayerCustomProfileCardEditor editor, CustomProfileEditParameterSubWindow parent)
    {
        // Generated implementations: 11, 1676 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B83;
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

    B83:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B64;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B64;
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
        CallConstructor<CustomProfile.GenerateTextData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnresolvedCall();
        CustomProfile.EditTextParameterViewController.InitializeData(/* … */);
        if (x0 == 0) goto B64;
        CustomProfile.TextContentView.Refresh(/* … */);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w8 == 0) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B22:
        if (w8 == 0) goto B74;

    B70:
        if (x21 != 0) goto B75;
        goto B64;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B73:
        UnresolvedCall();
        if (w8 != 0) goto B70;

    B74:
        UnresolvedCall();
        if (x21 == 0) goto B64;

    B75:
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 == 0) goto B77;

    B76:
        if (x21 != 0) goto B35;
        goto B64;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B77:
        UnresolvedCall();
        if (x21 == 0) goto B64;

    B35:
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        // cmp w8, #1
        // cmp w8, #3
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B64;
        _ = CustomProfile.TextContentView.FontId;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CustomProfile.CustomProfileUtility.SetFont(/* … */);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B64;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B64;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B64:
        UnresolvedCall();
    }

    private void Sekai.CustomProfile.IEditParameterViewController.UpdateParameter(ProfileContentViewBase content)
    {
        return;
    }

}
