// Sekai.ScreenLayerHeader.BoostData
namespace Sekai;

class ScreenLayerHeader.BoostData
{
    public BoostData(Action onSelectedMenu)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public Action get_OnSelectedMenu()
    {
        return Result();
    }

    private void set_OnSelectedMenu(Action value)
    {
        TailCall(Unresolved);
    }

}
