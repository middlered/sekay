// Sekai.APIErrorHandleActionAssign
namespace Sekai;

class APIErrorHandleActionAssign
{
    public APIErrorHandleActionAssign(string message, APICoreParam.AfterErrorDetectionType afterErrorDetectionType, APICoreParam.AfterInterruptionType afterInterruptionType)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public APIErrorHandleActionAssign(string message, APICoreParam.AfterErrorDetectionType afterErrorDetectionType, APICoreParam.AfterInterruptionType afterInterruptionType, DialogSize dialogSize)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public DialogSize get_DialogSize()
    {
        return Result();
    }

    public APICoreParam.AfterErrorDetectionType get_ErrorDetectionType()
    {
        return Result();
    }

    public APICoreParam.AfterInterruptionType get_InterruptionType()
    {
        return Result();
    }

    public string get_Message()
    {
        return Result();
    }

    private void set_DialogSize(DialogSize value)
    {
        return;
    }

    private void set_ErrorDetectionType(APICoreParam.AfterErrorDetectionType value)
    {
        return;
    }

    private void set_InterruptionType(APICoreParam.AfterInterruptionType value)
    {
        return;
    }

    private void set_Message(string value)
    {
        TailCall(Unresolved);
    }

}
