// Sekai.CustomProfile.CommentContentView
namespace Sekai.CustomProfile;

class CommentContentView
{
    public CommentContentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

    private void OnEndEdit(string txt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B6;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        if (x0 == 0) goto B9;
        TailCall(TMPro.TMP_InputField.set_text);

    B6:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

    public override void Release()
    {
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B4:
        UnresolvedCall();
        if (x21 != 0) goto B8;
        goto B11;

    B6:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;

    B7:
        UnresolvedCall();
        if (x21 == 0) goto B11;

    B8:
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B4:
        UnresolvedCall();
        if (x21 != 0) goto B8;
        goto B11;

    B6:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;

    B7:
        UnresolvedCall();
        if (x21 == 0) goto B11;

    B8:
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void SetupComment(string word)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B8;

    B7:
        UnresolvedCall();
        if (x21 == 0) goto B6;

    B3:
        TailCall(TMPro.TMP_InputField.set_text);

    B4:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B3;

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
