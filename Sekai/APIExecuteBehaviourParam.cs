// Sekai.APIExecuteBehaviourParam
namespace Sekai;

class APIExecuteBehaviourParam
{
    public APICoreParam.AfterErrorDetectionType get_AfterErrorDetaction()
    {
        return Result();
    }

    public APICoreParam.AfterInterruptionType get_AfterInterruption()
    {
        return Result();
    }

    public APICoreParam.ApiErrorHandlingMessageChangeHandler get_ErrorHandlingMessageChange()
    {
        return Result();
    }

    public APICoreParam.AfterModuleMaintenanceType get_ModuleMaintenanceType()
    {
        return Result();
    }

    public Action get_OnInterruption()
    {
        return Result();
    }

    public Action get_OnRetry()
    {
        return Result();
    }

    public bool get_ShowIndicator()
    {
        return Result();
    }

    public void set_AfterErrorDetaction(APICoreParam.AfterErrorDetectionType value)
    {
        return;
    }

    public void set_AfterInterruption(APICoreParam.AfterInterruptionType value)
    {
        return;
    }

    public void set_ErrorHandlingMessageChange(APICoreParam.ApiErrorHandlingMessageChangeHandler value)
    {
        TailCall(Unresolved);
    }

    public void set_ModuleMaintenanceType(APICoreParam.AfterModuleMaintenanceType value)
    {
        return;
    }

    public void set_OnInterruption(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRetry(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_ShowIndicator(bool value)
    {
        return;
    }

}
