// Sekai.ScreenLayerEventStorySelect.BootData
namespace Sekai;

class ScreenLayerEventStorySelect.BootData
{
    public BootData()
    {
        TailCall(Sekai.ScreenLayer.BootArgBase..ctor);
    }

    public int get_EventId()
    {
        return Result();
    }

    public ScreenLayerEventStorySelect.Mode get_Mode()
    {
        return Result();
    }

    public void set_EventId(int value)
    {
        return;
    }

    public void set_Mode(ScreenLayerEventStorySelect.Mode value)
    {
        return;
    }

}
