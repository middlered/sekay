// Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnEventPreviewDragEvent
{
    public OnEventPreviewDragEvent()
    {
        TailCall(System.Object..ctor);
    }

    public int get_Id()
    {
        return Result();
    }

    public PointerEventData get_PointerEventData()
    {
        return Result();
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_PointerEventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

}
