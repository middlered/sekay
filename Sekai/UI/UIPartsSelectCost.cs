// Sekai.UI.UIPartsSelectCost
namespace Sekai.UI;

class UIPartsSelectCost
{
    public UIPartsSelectCost()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySliderSESetting()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private void ChangeItemSelectNum(int delta)
    {
        if (x8 == 0) goto B4;
        // cmp w1, w10
        // cmp w9, w1
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void DisableSliderSE()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private int GetSelectedNum(int num)
    {
        if (x8 == 0) goto B5;
        // cmp w1, w8
        // cmp w9, w1
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsOverEightDigit(float num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s1, s0
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #7
        return Result();

    B6:
        UnresolvedCall();
    }

    private void OnClickDecrement()
    {
        if (x8 == 0) goto B4;
        // cmp w9, w11
        // cmp w10, w9
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickIncrement()
    {
        if (x8 == 0) goto B4;
        // cmp w11, w12
        // cmp w10, w11
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnDragSlider(float num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #8
        if (ArmCondition.LT) goto B16;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // fcmp s9, s0
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B22;
        if (x8 == 0) goto B19;
        goto B15;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1

    B15:
        UI.UIPartsSelectCost.UpdateSelectedNum(/* … */);

    B16:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnValueChange(float num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B6:
        return;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        TailCall(Sekai.UI.UIPartsSelectCost.UpdateSelectedNum);

    B12:
        UnresolvedCall();
    }

    public void Refresh(int selectedNum)
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void RefreshWithoutNotify(int value, int min, int max)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B6;
        // cmp w20, w10
        // cmp w9, w20
        TailCall(Sekai.UI.UIPartsSelectCost.UpdateItemSelectNumDisplay);

    B6:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetEnabledIncrementButton(bool isEnabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void SetSlider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomSlider.SetOnValueChangeEvent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void SetSliderPositionOneValueMax()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomSlider.SetSliderPositionOneValueMax);

    B5:
        UnresolvedCall();
    }

    public void Setup(UIPartsSelectCost.ViewData data)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UI.UIPartsSelectCost.SetSlider(/* … */);
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;
        goto B20;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B41:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B42:
        goto B16;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;

    B15:

    B16:
        if (x21 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (w9 == 0) goto B47;

    B44:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B45:
        goto B27;

    B46:
        UnresolvedCall();
        if (w9 != 0) goto B44;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;

    B26:

    B27:
        if (x21 == 0) goto B40;
        UI.CustomTextMesh.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (w9 == 0) goto B52;

    B50:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B53;
        goto B39;

    B51:
        UnresolvedCall();
        if (w9 != 0) goto B50;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B53:
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        if (x20 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        UI.UIPartsNumericInputField.Initialize(/* … */);
        if (x21 == 0) goto B40;
        // cmp w20, w9
        // cmp w8, w20
        System.Int32.ToString(/* … */);
        TMPro.TMP_InputField.set_text(/* … */);

    B39:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B11;

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B7;

    B6:

    B7:
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B6;
        goto B7;
    }

    private void UpdateButtonEnable()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, w9
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, w9
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void UpdateItemSelectNum(int num)
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void UpdateItemSelectNumDisplay()
    {
        if (x8 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B17;
        CallIndirect(x9);

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B14;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        // cmp w21, w9
        // cmp w8, w21
        System.Int32.ToString(/* … */);
        TMPro.TMP_InputField.set_text(/* … */);

    B14:
        if (x8 == 0) goto B17;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        UI.UIPartsSelectCost.UpdateButtonEnable(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void UpdateSelectedNum(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        // cmp w20, w8
        // cmp w9, w20
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #8
        if (ArmCondition.LT) goto B13;
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        // fcmp s9, s0
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B23;

    B13:
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B36;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B36;
        SoundManager.PlaySEOneShot(/* … */);

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B47;
        if (w9 == 0) goto B48;

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;
        goto B32;

    B47:
        UnresolvedCall();
        if (w9 != 0) goto B46;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B49:
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (x20 == 0) goto B36;
        // cmp w21, w9
        // cmp w8, w21
        System.Int32.ToString(/* … */);
        TMPro.TMP_InputField.set_text(/* … */);

    B32:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B35;
        CallIndirect(x9);

    B35:
        UI.UIPartsSelectCost.UpdateItemSelectNumDisplay(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    public int get_SliderMaxValue()
    {
        if (x8 == 0) goto B5;
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_SliderMinValue()
    {
        if (x8 == 0) goto B5;
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_SliderValue()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool get_isEnabledInputField()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B9;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B10:
        return Result();
    }

}
