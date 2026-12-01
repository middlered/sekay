// Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnNotePreviewPointerUpEvent
{
    public OnNotePreviewPointerUpEvent()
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

    public int get_NoteId()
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

    public void set_IsDragging(bool value)
    {
        return;
    }

    public void set_IsLongPress(bool value)
    {
        return;
    }

    public void set_NoteId(int value)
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

}
