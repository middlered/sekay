// Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnEventPreviewPointerUpEvent
{
    public OnEventPreviewPointerUpEvent()
    {
        TailCall(System.Object..ctor);
    }

    public int get_Id()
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

    public PointerEventData get_PointerEventData()
    {
        return Result();
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_IsDragging(bool value)
    {
        return;
    }

    public void set_IsLongPress(bool value)
    {
        return;
    }

    public void set_PointerEventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

}
