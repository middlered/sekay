// Sekai.VirtualLiveSettingPageBase
namespace Sekai;

class VirtualLiveSettingPageBase
{
    protected VirtualLiveSettingPageBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected string GetEmptyName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.WordingManager.Get);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public bool get_EnableChangedData()
    {
        return Result();
    }

    public bool get_ExistsUnreadHistory()
    {
        return Result();
    }

    public void set_EnableChangedData(bool value)
    {
        return;
    }

    protected void set_ExistsUnreadHistory(bool value)
    {
        return;
    }

}
