// Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnExpandInputDragEvent
{
    public OnExpandInputDragEvent()
    {
        TailCall(System.Object..ctor);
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
