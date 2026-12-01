// Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnExpandInputPointerUpEvent
{
    public OnExpandInputPointerUpEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsDragging()
    {
        return Result();
    }

    public bool get_IsLongPress()
    {
        return Result();
    }

    public SelectedTargetOperation.NoteTapPosition get_NoteTapPosition()
    {
        return Result();
    }

    public PointerEventData get_PointerEventData()
    {
        return Result();
    }

    public Vector2 get_PressPosition()
    {
        return Result();
    }

    public void set_IsDragging(bool value)
    {
        return;
    }

    public void set_IsLongPress(bool value)
    {
        return;
    }

    public void set_NoteTapPosition(SelectedTargetOperation.NoteTapPosition value)
    {
        return;
    }

    public void set_PointerEventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

    public void set_PressPosition(Vector2 value)
    {
        return;
    }

}
