// Sekai.LivePerformance.VirtualLiveAddonSettings
namespace Sekai.LivePerformance;

class VirtualLiveAddonSettings
{
    public VirtualLiveAddonSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public string get_MusicExtensionModelName()
    {
        return Result();
    }

    public bool get_SkipBaseStageLoad()
    {
        return Result();
    }

    public bool get_UseStagePerformance()
    {
        return Result();
    }

}
