// Sekai.IngameSettings
namespace Sekai;

class IngameSettings
{
    public IngameSettings(FrontUISettings frontUISettings, BackgroundPerformanceSettings backgroundPerformanceSettings)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public BackgroundPerformanceSettings get_BackgroundPerformanceSettings()
    {
        return Result();
    }

    public FrontUISettings get_FrontUISettings()
    {
        return Result();
    }

    protected void set_BackgroundPerformanceSettings(BackgroundPerformanceSettings value)
    {
        TailCall(Unresolved);
    }

    protected void set_FrontUISettings(FrontUISettings value)
    {
        TailCall(Unresolved);
    }

}
