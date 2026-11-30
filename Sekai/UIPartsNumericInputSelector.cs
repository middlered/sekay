// Sekai.UIPartsNumericInputSelector
namespace Sekai;

class UIPartsNumericInputSelector
{
    public UIPartsNumericInputSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickDecrement(int decreaseValue)
    {
        TailCall(Sekai.UIPartsNumericInputSelector.UpdateValue);
    }

    private void OnClickIncrement(int increaseValue)
    {
        TailCall(Sekai.UIPartsNumericInputSelector.UpdateValue);
    }

    public void Setup(int value, int minValue, int maxValue, int variationValue, string format = "", string stringFormat = "", Action<int> onUpdateAction)
    {
        UIPartsNumericInputSelector.SetupParams(/* … */);
        UIPartsNumericInputSelector.UpdateValue(/* … */);
        if (x8 == 0) goto B4;

    B2:
        // cmp w21, w8
        if (ArmCondition.GE) goto B5;
        UIPartsNumericInputSelector.SetupButton(/* … */);
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();

    B5:
        return;
    }

    public void Setup(int value, int minValue, int maxValue, int[] variationValues, string suffix = "", string stringFormat = "", Action<int> onUpdateAction)
    {
        UIPartsNumericInputSelector.SetupParams(/* … */);
        UIPartsNumericInputSelector.UpdateValue(/* … */);
        if (x19 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        UIPartsNumericInputSelector.SetupButton(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupButton(int i, int variationValue)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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

    private void SetupParams(int value, int minValue, int maxValue, string format = "", string stringFormat = "", Action<int> onUpdateAction)
    {
        // Generated implementations: 1, 456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

    private void UpdateButtonEnable()
    {
        if (x8 == 0) goto B11;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B11;
        // cmp w9, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B2;
        goto B11;

    B6:
        if (x8 == 0) goto B11;

    B8:
        // cmp w20, w9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B11;
        // cmp w9, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B8;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public void UpdateValue(int value)
    {
        // cmp w1, w9
        // cmp w8, w1
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B4;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        UIPartsNumericInputSelector.UpdateButtonEnable(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public float get_Value()
    {
        return Result();
    }

}
