// Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnNotePreviewDragEvent
{
    public OnNotePreviewDragEvent()
    {
        TailCall(System.Object..ctor);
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
