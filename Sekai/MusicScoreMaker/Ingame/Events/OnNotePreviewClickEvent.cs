// Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class OnNotePreviewClickEvent
{
    public OnNotePreviewClickEvent()
    {
        TailCall(System.Object..ctor);
    }

    public int get_NoteId()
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

    public void set_PointerEventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

}
