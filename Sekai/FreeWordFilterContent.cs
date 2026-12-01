// Sekai.FreeWordFilterContent
namespace Sekai;

class FreeWordFilterContent
{
    public FreeWordFilterContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        TailCall(Sekai.FreeWordFilterContent.SwitchActiveSearchIconAndClearTextButton);

    B14:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        TailCall(Sekai.FreeWordFilterContent.SwitchActiveSearchIconAndClearTextButton);

    B4:
        UnresolvedCall();
    }

    private void OnEndEdit(string text)
    {
        if (x0 == 0) goto B9;
        UI.CustomInputFieldTextMesh.OnEndEdit(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        FreeWordFilterContent.SwitchActiveSearchIconAndClearTextButton(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnValueChanged(string text)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetActiveTextComponentIfNeeded(string text)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetEnable(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetText(string text)
    {
        if (x0 == 0) goto B7;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x21 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        TailCall(Sekai.FreeWordFilterContent.SwitchActiveSearchIconAndClearTextButton);

    B7:
        UnresolvedCall();
    }

    private void SwitchActiveSearchIconAndClearTextButton(bool isInputTextEmpty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public string get_FreeWord()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsFiltered()
    {
        if (x8 == 0) goto B2;
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsInputFieldTextEmptyHide()
    {
        return Result();
    }

    public void set_IsInputFieldTextEmptyHide(bool value)
    {
        return;
    }

}
