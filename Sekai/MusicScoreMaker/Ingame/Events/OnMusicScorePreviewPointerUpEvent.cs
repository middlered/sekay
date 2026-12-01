// Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnMusicScorePreviewPointerUpEvent
{
    public OnMusicScorePreviewPointerUpEvent()
    {
        TailCall(System.Object..ctor);
    }

    public PointerEventData get_EventData()
    {
        return Result();
    }

    public bool get_IsDragging()
    {
        return Result();
    }

    public bool get_IsLongPress()
    {
        return Result();
    }

    public void set_EventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

    public void set_IsDragging(bool value)
    {
        return;
    }

    public void set_IsLongPress(bool value)
    {
        return;
    }

}
