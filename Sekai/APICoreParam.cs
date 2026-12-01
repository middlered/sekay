// Sekai.APICoreParam
namespace Sekai;

class APICoreParam
{
    public APICoreParam()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public APICoreParam(string api, APICoreParam.Method method)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.UInt32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void InitParam()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void NotifyRequestStart()
    {
        UnresolvedCall();
        if (x19 == 0) goto B2;
        CallIndirect(x8);

    B2:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(CP.LogUtility.LogException);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetCurrentStatusForce(APIState state)
    {
        return;
    }

    public void StartRequest(IEnumerator request)
    {
        TailCall(Unresolved);
    }

    public string get_ApiID()
    {
        return Result();
    }

    public APICoreParam.Method get_CallMethod()
    {
        return Result();
    }

    public bool get_CaptchaFailureNotified()
    {
        return Result();
    }

    public bool get_CaptchaRetried()
    {
        return Result();
    }

    public ClientErrorResponse get_ConvertedErrorResponse()
    {
        return Result();
    }

    public AppState get_CurrentAppState()
    {
        return Result();
    }

    public APIState get_CurrentState()
    {
        return Result();
    }

    public APIState get_ErrorCause()
    {
        return Result();
    }

    public APICoreParam.ApiErrorHandlingMessageChangeHandler get_ErrorHandlingMessageChange()
    {
        return Result();
    }

    public APIExecuteBehaviourParam get_ExecuteBehaviourParam()
    {
        return Result();
    }

    public bool get_IsRequireTokenAPI()
    {
        return Result();
    }

    public bool get_IsStub()
    {
        return Result();
    }

    public bool get_IsUnarchive()
    {
        return Result();
    }

    public APICoreParam.AfterModuleMaintenanceType get_ModuleMaintenanceType()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public Action get_OnRequestStart()
    {
        return Result();
    }

    public Dictionary<string, string> get_OptionalRequestHeader()
    {
        return Result();
    }

    public IEnumerator get_RequestCoroutineID()
    {
        return Result();
    }

    public APIResult get_Result()
    {
        return Result();
    }

    protected void set_CaptchaFailureNotified(bool value)
    {
        return;
    }

    protected void set_CaptchaRetried(bool value)
    {
        return;
    }

    protected void set_ErrorCause(APIState value)
    {
        return;
    }

    public void set_ErrorHandlingMessageChange(APICoreParam.ApiErrorHandlingMessageChangeHandler value)
    {
        TailCall(Unresolved);
    }

    public void set_ExecuteBehaviourParam(APIExecuteBehaviourParam value)
    {
        TailCall(Unresolved);
    }

    public void set_IsStub(bool value)
    {
        return;
    }

    public void set_IsUnarchive(bool value)
    {
        return;
    }

    public void set_ModuleMaintenanceType(APICoreParam.AfterModuleMaintenanceType value)
    {
        return;
    }

    public void set_OnRequestStart(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OptionalRequestHeader(Dictionary<string, string> value)
    {
        TailCall(Unresolved);
    }

}
