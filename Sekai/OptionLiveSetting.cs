// Sekai.OptionLiveSetting
namespace Sekai;

class OptionLiveSetting
{
    public OptionLiveSetting()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private LiveSettingData.LiveModeType GetObjectLiveMode(CustomIndexToggleGroup toggleGroup, MVQualityType type)
    {
        if (x1 == 0) goto B2;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w19, #1
        // cmp w0, #1
        // cmp w0, #2
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool GetObjectValueBool(CustomIndexToggleGroup toggleGroup)
    {
        if (x1 == 0) goto B2;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    private int GetObjectValueInt(CustomIndexToggleGroup toggleGroup)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    private void OnClickTimingAdjustTap()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        _ = UIPartsNumericSelector.Value;
        if (x0 == 0) goto B11;
        _ = UIPartsNumericSelector.Value;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        LiveNoteSettingDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    private void OnDecideTapTiming(ValueTuple<float, float, float> result)
    {
        if (x0 == 0) goto B4;
        UIPartsNumericSelector.UpdateValue(/* … */);
        if (x0 == 0) goto B4;
        UIPartsNumericSelector.UpdateValue(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.LiveSettingData.SetNoteShowRate);

    B4:
        UnresolvedCall();
    }

    public void Setup(LiveSettingData settings)
    {
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B28;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x19 == 0) goto B28;
        OptionLiveSetting.SetupNoteSpeed(/* … */);
        OptionLiveSetting.SetupTimingAdjust(/* … */);
        OptionLiveSetting.SetupBrightness(/* … */);
        OptionLiveSetting.SetupLaneAlpha(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        OptionLiveSetting.SetupVibration(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        // cmp w8, #2
        if (ArmCondition.GT) goto B35;
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B28;
        goto B22;

    B35:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #4
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B28;
        goto B22;

    B37:
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B28;
        goto B22;

    B20:
        if (x0 == 0) goto B28;

    B22:
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);

    B23:
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        OptionLiveSetting.SetupUse120FpsToggle(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.OptionNoteSetting.Setup);

    B28:
        UnresolvedCall();
    }

    private void SetupBrightness(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B1:
        if (w8 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;

    B11:
        // fcmp s0, s2
        TailCall(Sekai.UIPartsNumericSelector.Setup);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B8:
        UnresolvedCall();
    }

    private void SetupCustomIndexToggleGroup(CustomIndexToggleGroup toggleGroup, LiveSettingData.LiveModeType value)
    {
        // cmp w2, #2
        if (ArmCondition.GT) goto B14;
        if (ArmCondition.HS) goto B18;
        if (x1 == 0) goto B11;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B14:
        // cmp w2, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w2, #4
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B11;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B18:
        // cmp w2, #2
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B11;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B7:
        if (x1 == 0) goto B11;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B4:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupCustomIndexToggleGroup(CustomIndexToggleGroup toggleGroup, MVQualityType value)
    {
        if (x1 == 0) goto B2;
        // cmp w2, #0
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B2:
        UnresolvedCall();
    }

    private void SetupCustomIndexToggleGroup(CustomIndexToggleGroup toggleGroup, bool value)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B2:
        UnresolvedCall();
    }

    private void SetupLaneAlpha(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B1:
        if (w8 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;

    B11:
        // fcmp s0, s2
        TailCall(Sekai.UIPartsNumericSelector.Setup);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B8:
        UnresolvedCall();
    }

    private void SetupNoteSpeed(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B6:
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        if (x19 == 0) goto B9;
        TailCall(Sekai.UIPartsNumericSelector.Setup);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void SetupTimingAdjust(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        if (x20 == 0) goto B13;
        UIPartsNumericSelector.Setup(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void SetupUse120FpsToggle()
    {
        // Generated implementations: 2, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupVibration()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B5:
        UnresolvedCall();
    }

    private void ShowActivateConfirmDialog(string messageBodyKey, Action onCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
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

    public void UpdateLocalData()
    {
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B41;
        _ = UIPartsNumericSelector.Value;
        if (x0 == 0) goto B41;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (w0 == 0) goto B32;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B42;
        // cmp w0, #1
        if (ArmCondition.NE) goto B34;
        goto B35;

    B42:
        goto B35;

    B32:
        // cmp w21, #1
        goto B35;

    B34:

    B35:
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B41;
        // cmp w0, #0
        if (x0 == 0) goto B41;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x19 == 0) goto B41;
        // cmp w0, #0

    B40:
        return;

    B41:
        UnresolvedCall();
    }

}
