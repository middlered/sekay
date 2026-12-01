// Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ShowAddMusicScoreEventDataDialogEvent
{
    public ShowAddMusicScoreEventDataDialogEvent()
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
