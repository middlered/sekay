// Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnMusicScorePreviewDragEvent
{
    public OnMusicScorePreviewDragEvent()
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
