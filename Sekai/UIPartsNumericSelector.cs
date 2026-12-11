// Sekai.UIPartsNumericSelector
namespace Sekai;

class UIPartsNumericSelector
{
    static UIPartsNumericSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Decimal>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public UIPartsNumericSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickDecrement(decimal decreaseValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Subtraction(/* … */);
        TailCall(Sekai.UIPartsNumericSelector.UpdateValue);
    }

    private void OnClickIncrement(decimal increaseValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Addition(/* … */);
        TailCall(Sekai.UIPartsNumericSelector.UpdateValue);
    }

    public void Setup(float value, int minValue, int maxValue, float variationValue, string format = "", string stringFormat = "", Action onUpdateAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UIPartsNumericSelector.UpdateValue(/* … */);
        if (x8 == 0) goto B8;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        UIPartsNumericSelector.SetupButton(/* … */);
        if (x8 != 0) goto B6;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public void Setup(float value, int minValue, int maxValue, float[] variationValues, string format = "", string stringFormat = "", Action onUpdateAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UIPartsNumericSelector.UpdateValue(/* … */);
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B7:
        UIPartsNumericSelector.SetupButton(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupButton(int i, float variationValue)
    {
        // Generated implementations: 2, 376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<UIPartsNumericSelector.<>c__DisplayClass17_0>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        // cmp w9, w19
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B28;
        // cmp w9, w19
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B28;
        // cmp w9, w19
        if (ArmCondition.LE) goto B17;
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B28;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B14:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B28;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B17:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B28;
        // cmp w9, w19
        if (ArmCondition.LE) goto B27;
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B24:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x19 == 0) goto B28;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupParams(float value, int minValue, int maxValue, string format = "", string stringFormat = "", Action onUpdateAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void UpdateButtonEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;

    B21:
        // cmp w24, w9
        if (ArmCondition.GE) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Decimal.op_Implicit(/* … */);
        System.Decimal.op_Subtraction(/* … */);
        CallConstructor<System.Decimal>(/* … */);
        System.Decimal.op_GreaterThan(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B21;
        goto B17;

    B10:
        if (x8 == 0) goto B17;

    B22:
        // cmp w24, w9
        if (ArmCondition.GE) goto B18;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Decimal.op_Implicit(/* … */);
        System.Decimal.op_Subtraction(/* … */);
        CallConstructor<System.Decimal>(/* … */);
        System.Decimal.op_GreaterThan(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B22;

    B17:
        UnresolvedCall();

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        return;

    B20:
        UnresolvedCall();
    }

    public void UpdateValue(decimal value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Implicit(/* … */);
        System.Decimal.op_Implicit(/* … */);
        if (w8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B6:
        if (w8 == 0) goto B20;

    B24:
        System.Decimal.Min(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Decimal.Max(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Decimal.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        UIPartsNumericSelector.UpdateButtonEnable(/* … */);
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B14:
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B20:
        UnresolvedCall();
        goto B24;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void UpdateValue(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Decimal.op_Explicit(/* … */);
        TailCall(Sekai.UIPartsNumericSelector.UpdateValue);
    }

    public float get_Value()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Decimal.op_Explicit);
    }

}
