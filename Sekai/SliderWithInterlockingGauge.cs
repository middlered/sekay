// Sekai.SliderWithInterlockingGauge
namespace Sekai;

class SliderWithInterlockingGauge
{
    public SliderWithInterlockingGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int CalcGaugeTotalCount(int sliderValue, out int totalValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w24, w20
        if (ArmCondition.GT) goto B9;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        goto B10;

    B9:
        if (x0 == 0) goto B7;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.Min(/* … */);
        return Result();
    }

    public void Decrement(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        TailCall(Sekai.SliderWithInterlockingGauge.SetSliderValue);
    }

    public void Increment(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        SliderWithInterlockingGauge.OnSliderValueChanged(/* … */);
        TailCall(Sekai.SliderWithInterlockingGauge.SetSliderValue);
    }

    public void Initialize(int sliderMaxValue, int gaugeValue, List<int> gaugeValues, Action<int, int, int> onChangeSliderValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.Sum(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B16;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x21 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B16;
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void OnEndEditField(string text)
    {
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B3;
        // cmp w8, w9
        // cmp w8, #0
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        SliderWithInterlockingGauge.SetSliderValue(/* … */);
        return;

    B3:
        SliderWithInterlockingGauge.SetSliderValue(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnSliderValueChanged(float value)
    {
        // fcmp s0, s1
        TailCall(Sekai.SliderWithInterlockingGauge.OnSliderValueChanged);
    }

    private void OnSliderValueChanged(int sliderValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, w1
        if (ArmCondition.GE) goto B12;
        SliderWithInterlockingGauge.CalcGaugeTotalCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B16;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B16;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        SliderWithInterlockingGauge.SetSliderValue(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B16;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);
        return;

    B16:
        UnresolvedCall();
    }

    public void SetGaugeColor(Color color)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void SetSliderValue(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Math.Min(/* … */);
        if (x21 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Math.Min(/* … */);
        if (x21 == 0) goto B8;

    B6:
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B8;
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public int get_CurrentSliderValue()
    {
        return Result();
    }

}
