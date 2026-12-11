// Sekai.CustomProfile.TwitterContentView
namespace Sekai.CustomProfile;

class TwitterContentView
{
    public TwitterContentView()
    {
        TailCall(Sekai.CustomProfile.GeneralContentViewBase..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 2, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B12;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B12;
        TMPro.TMP_InputField.set_lineType(/* … */);
        if (x0 == 0) goto B12;
        TMPro.TMP_InputField.set_inputType(/* … */);
        if (x0 == 0) goto B12;
        TMPro.TMP_InputField.set_keyboardType(/* … */);
        if (x0 == 0) goto B12;
        TailCall(TMPro.TMP_InputField.set_characterValidation);

    B12:
        UnresolvedCall();
    }

    public override void Release()
    {
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x19 != 0) goto B5;
        goto B16;

    B4:
        if (x19 == 0) goto B16;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x21 != 0) goto B11;
        goto B16;

    B9:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B10:
        if (x21 == 0) goto B16;

    B11:
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x19 != 0) goto B5;
        goto B16;

    B4:
        if (x19 == 0) goto B16;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x21 != 0) goto B11;
        goto B16;

    B9:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B10:
        if (x21 == 0) goto B16;

    B11:
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    private void SetupTwitterID(string twitterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(TMPro.TMP_InputField.set_text);

    B4:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B2;

    B5:
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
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
