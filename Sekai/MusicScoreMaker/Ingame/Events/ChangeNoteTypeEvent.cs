// Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ChangeNoteTypeEvent
{
    public ChangeNoteTypeEvent()
    {
        TailCall(System.Object..ctor);
    }

    public int get_NoteId()
    {
        return Result();
    }

    public NoteType get_NoteType()
    {
        return Result();
    }

    public void set_NoteId(int value)
    {
        return;
    }

    public void set_NoteType(NoteType value)
    {
        return;
    }

}
