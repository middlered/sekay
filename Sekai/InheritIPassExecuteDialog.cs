// Sekai.InheritIPassExecuteDialog
namespace Sekai;

class InheritIPassExecuteDialog
{
    public InheritIPassExecuteDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private APIErrorHandleActionAssign ErrorHandledInheritPlan(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x194
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #0x193
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:

    B12:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private void ExecuteInherit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<PostUserInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B6:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        TailCall(Sekai.InheritIPassExecuteDialog.ExecuteInherit);
    }

    private void OnFinishInheritPlan(APICore<EmptyRequest, PlatformInheritResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B14;
        TailCall(Sekai.InheritConfirmDialog.InheritIDPassSetup);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnInputFieldChanged(string text)
    {
        InheritIPassExecuteDialog.VerifyText(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B12:
        UnresolvedCall();
    }

    private bool VerifyText()
    {
        if (x8 == 0) goto B9;
        CP.TextUtility.CheckLength(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        CP.TextUtility.IsAlphaNumeric(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        CP.TextUtility.CheckLength(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        TailCall(CP.TextUtility.IsAlphaNumeric);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

}
