// Sekai.VirtualLive.Info.VirtualLiveInfoContentBase
namespace Sekai.VirtualLive.Info;

class VirtualLiveInfoContentBase
{
    protected VirtualLiveInfoContentBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool get_IsInitialized()
    {
        return Result();
    }

    protected void set_IsInitialized(bool value)
    {
        return;
    }

}
