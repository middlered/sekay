// Sekai.InheritInputPasswardDialog
namespace Sekai;

class InheritInputPasswardDialog
{
    public InheritInputPasswardDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private string GetWarningAppendStringBuilder(UserRestrictInfo userRestrictInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        // cmp w9, #1
        if (ArmCondition.LT) goto B16;
        // cmp w8, #0
        UnresolvedCall();
        EventUtility.GetInheritLimitEndString(/* … */);
        if (x21 == 0) goto B23;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B8:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.GetFormat(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        // cmp w8, #0
        UnresolvedCall();
        EventUtility.GetInheritLimitEndString(/* … */);
        if (x21 == 0) goto B23;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B19:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.WordingManager.GetFormat);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        CP.TextUtility.CheckLength(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B20;
        CP.TextUtility.IsAlphaNumeric(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B11:
        TailCall(Sekai.InheritInputPasswardDialog.RegisterInherit);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B16:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void OnFinishInheritPlatformPlan(APICore<UserIPassInheritRequest, UserIPassInheritResponse> param)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (x21 == 0) goto B14;
        InheritIPassSettingResultDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogBase.add_OnClose);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnPasswordChanged(string text)
    {
        if (x8 == 0) goto B8;
        CP.TextUtility.CheckLength(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B8;
        CP.TextUtility.IsAlphaNumeric(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private void RegisterInherit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<PutUserInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(UserRestrictInfo userRestrictInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x22 == 0) goto B13;
        System.Text.StringBuilder.AppendLine(/* … */);
        InheritInputPasswardDialog.GetWarningAppendStringBuilder(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B13:
        UnresolvedCall();
    }

    private bool VerifyText()
    {
        if (x8 == 0) goto B5;
        CP.TextUtility.CheckLength(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B5;
        TailCall(CP.TextUtility.IsAlphaNumeric);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

}
