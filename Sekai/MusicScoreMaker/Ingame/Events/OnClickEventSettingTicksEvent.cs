// Sekai.MusicScoreMaker.Ingame.Events.OnClickEventSettingTicksEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnClickEventSettingTicksEvent
{
    public OnClickEventSettingTicksEvent()
    {
        TailCall(System.Object..ctor);
    }

    public MusicScoreEventType get_EventType()
    {
        return Result();
    }

    public long get_Ticks()
    {
        return Result();
    }

    public void set_EventType(MusicScoreEventType value)
    {
        return;
    }

    public void set_Ticks(long value)
    {
        return;
    }

}
