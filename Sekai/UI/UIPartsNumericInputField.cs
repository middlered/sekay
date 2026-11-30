// Sekai.UI.UIPartsNumericInputField
namespace Sekai.UI;

class UIPartsNumericInputField
{
    public UIPartsNumericInputField()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(TMPro.TMP_InputField..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(TMPro.TMP_InputField..ctor);
    }

    public void Initialize(int max, int min, Action<int> onValueChanged)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B13:
        UnresolvedCall();
    }

    public void OnEndEdit(string str)
    {
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        // cmp w8, w10
        // cmp w8, w9
        if (x9 != 0) goto B8;
        goto B9;

    B7:
        if (x9 == 0) goto B9;

    B8:
        CallIndirect(x8);

    B9:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetEnable(bool enable)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B4;
        TailCall(TMPro.TMP_InputField.ActivateInputField);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetNumber(int value)
    {
        // cmp w1, w9
        // cmp w8, w1
        System.Int32.ToString(/* … */);
        TMPro.TMP_InputField.set_text(/* … */);
        return;
    }

}
