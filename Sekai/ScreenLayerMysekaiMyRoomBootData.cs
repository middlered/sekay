// Sekai.ScreenLayerMysekaiMyRoomBootData
namespace Sekai;

class ScreenLayerMysekaiMyRoomBootData
{
    public ScreenLayerMysekaiMyRoomBootData(Action onOpenSiteEditMode, Action onUnlockSiteLevel)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Action get_OnOpenSiteEditMode()
    {
        return Result();
    }

    public Action get_OnUnlockSiteLevel()
    {
        return Result();
    }

    public void set_OnUnlockSiteLevel(Action value)
    {
        TailCall(Unresolved);
    }

}
