// Sekai.CustomProfile.EditUserNameContentView
namespace Sekai.CustomProfile;

class EditUserNameContentView
{
    public EditUserNameContentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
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
        // Async MoveNext: 2124 bytes, 135 blocks, 45 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.NGWordChecker.CheckNGWords x1
        // Async call: Sekai.NGWordChecker.ShowNGWordSubWindow x1
        // Async call: Sekai.PatchUserNameAPI..ctor x1
        // Async call: Sekai.ScreenLayerHeader.SetScreenSubNameText x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.UserNameAPIRequest..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: TMPro.TMP_InputField.set_text x4
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 4, 2160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void Release()
    {
        return;
    }

    private string RemoveInvisibleAndSpecialCharacters(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Text.RegularExpressions.Regex.Replace);
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if (x1 == 0) goto B13;
        if (x8 == 0) goto B4;
        if (x19 != 0) goto B5;
        goto B13;

    B4:
        if (x19 == 0) goto B13;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TailCall(TMPro.TMP_InputField.set_text);

    B13:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if (x1 == 0) goto B18;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x19 != 0) goto B6;
        goto B18;

    B5:
        if (x19 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Text.RegularExpressions.Regex.Replace(/* … */);
        if (x20 == 0) goto B18;
        TailCall(TMPro.TMP_InputField.set_text);

    B18:
        UnresolvedCall();
    }

    private void SetupUserName(string word)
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
