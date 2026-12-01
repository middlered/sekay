// Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnMusicScorePreviewClickEvent
{
    public OnMusicScorePreviewClickEvent()
    {
        TailCall(System.Object..ctor);
    }

    public PointerEventData get_EventData()
    {
        return Result();
    }

    public void set_EventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

}
