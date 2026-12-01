// Sekai.UIPartsShopExchangeConfirmSliderCell
namespace Sekai;

class UIPartsShopExchangeConfirmSliderCell
{
    public UIPartsShopExchangeConfirmSliderCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void OnSelectToggle(bool enable)
    {
        if (x0 == 0) goto B7;
        _ = UI.UIPartsSelectCost.SliderMaxValue;
        // cmp w0, #1
        if (ArmCondition.LT) goto B4;
        if (x0 == 0) goto B7;
        _ = UI.UIPartsSelectCost.SliderMaxValue;
        // cmp w0, #1
        if (ArmCondition.LE) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsSelectCost.SetSliderPositionOneValueMax);

    B7:
        UnresolvedCall();
    }

    private void OnSliderValueChange(int value)
    {
        PaletteUtility.GetColorCode(/* … */);
        // cmp w9, w8
        if (ArmCondition.GE) goto B5;
        // cmp w9, #1
        if (ArmCondition.LT) goto B4;
        // cmp w8, #0
        if (ArmCondition.GT) goto B6;
        goto B5;

    B4:

    B5:
        PaletteUtility.GetColorCode(/* … */);

    B6:
        if (x0 == 0) goto B11;
        _ = UI.UIPartsSelectCost.SliderValue;
        UIPartsShopExchangeConfirmCell.UpdateCostText(/* … */);
        // cmp w20, w8
        if (ArmCondition.LE) goto B9;
        TailCall(CP.SystemUtility.SafeCallback);

    B9:
        if (x0 == 0) goto B11;
        _ = UI.UIPartsSelectCost.SliderValue;
        // cmp w0, #0
        TailCall(CP.SystemUtility.SafeCallback);

    B11:
        UnresolvedCall();
    }

    public void SetSlider(int substituteLimit, int sliderHaveCount, int userRestCount, int magnification)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B6;
        UI.UIPartsSelectCost.Setup(/* … */);
        TailCall(Sekai.UIPartsShopExchangeConfirmSliderCell.OnSliderValueChange);

    B6:
        UnresolvedCall();
    }

    public void SetSliderCostIconAndNum(bool isLimited, int num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        // cmp w19, #0
        AtlasImage.set_SpriteName(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateCostNum()
    {
        if (x0 == 0) goto B5;
        _ = UI.UIPartsSelectCost.SliderValue;
        UIPartsShopExchangeConfirmCell.UpdateCostText(/* … */);
        // cmp w20, w8
        if (ArmCondition.LE) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        _ = UI.UIPartsSelectCost.SliderValue;
        // cmp w0, #0
        return;

    B5:
        UnresolvedCall();
    }

    public int get_SliderValue()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsSelectCost.get_SliderValue);

    B5:
        UnresolvedCall();
    }

}
