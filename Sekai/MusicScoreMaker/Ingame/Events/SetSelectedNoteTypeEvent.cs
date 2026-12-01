// Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteTypeEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SetSelectedNoteTypeEvent
{
    public SetSelectedNoteTypeEvent()
    {
        TailCall(System.Object..ctor);
    }

    public NoteType get_NoteType()
    {
        return Result();
    }

    public void set_NoteType(NoteType value)
    {
        return;
    }

}
