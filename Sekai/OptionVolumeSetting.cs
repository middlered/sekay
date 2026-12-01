// Sekai.OptionVolumeSetting
namespace Sekai;

class OptionVolumeSetting
{
    public OptionVolumeSetting()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float GetObjectValue(CustomSlider slider)
    {
        if (x1 == 0) goto B2;
        TailCall(UnityEngine.UI.Slider.get_normalizedValue);

    B2:
        UnresolvedCall();
    }

    public void Setup(ApplicationLocalSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B12;

    B9:
        if (x8 != 0) goto B13;
        goto B19;

    B11:
        ApplicationLocalSettings.SetupLiveVolume(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B9;

    B12:
        ApplicationLocalSettings.SetupSystemVolume(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B13:
        OptionVolumeSetting.SetupObject(/* … */);
        if (x8 == 0) goto B19;
        OptionVolumeSetting.SetupObject(/* … */);
        if (x8 == 0) goto B19;
        OptionVolumeSetting.SetupObject(/* … */);
        if (x8 == 0) goto B19;
        OptionVolumeSetting.SetupObject(/* … */);
        if (x8 == 0) goto B19;
        OptionVolumeSetting.SetupObject(/* … */);
        if (x8 == 0) goto B19;
        TailCall(Sekai.OptionVolumeSetting.SetupObject);

    B19:
        UnresolvedCall();
    }

    private void SetupObject(UIPartsSelectCost selectCost, float value, string sound, OptionVolumeSetting.SoundType soundType = (OptionVolumeSetting.SoundType)0)
    {
        // Generated implementations: 2, 772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // fcmp s0, s1
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B5:
        UnresolvedCall();
    }

    public void UpdateLoacalData()
    {
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B20;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x19 == 0) goto B20;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void UpdateVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x0 == 0) goto B9;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x0 == 0) goto B9;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x19 == 0) goto B9;
        SoundManager.SetupVolume(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.CriPlayer.UpdateAll);

    B9:
        UnresolvedCall();
    }

}
