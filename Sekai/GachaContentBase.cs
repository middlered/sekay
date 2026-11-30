// Sekai.GachaContentBase
namespace Sekai;

class GachaContentBase
{
    protected GachaContentBase()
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
