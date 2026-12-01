// Sekai.EditBookMarkNameView
namespace Sekai;

class EditBookMarkNameView
{
    public EditBookMarkNameView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_InputField.set_lineType(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_InputField.set_inputType(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_InputField.set_keyboardType(/* … */);
        if (x0 == 0) goto B10;
        TailCall(TMPro.TMP_InputField.set_characterValidation);

    B10:
        UnresolvedCall();
    }

    private void OnEndEditNameAsync(string newName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B4;
        TMPro.TMP_InputField.set_text(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public void Setup(string defaultBookMarkName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(TMPro.TMP_InputField.set_text);

    B8:
        UnresolvedCall();
    }

    private void SetupBookMarkName(string word)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public string get_Value()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_Value(string value)
    {
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_InputField.set_text);

    B5:
        UnresolvedCall();
    }

}
