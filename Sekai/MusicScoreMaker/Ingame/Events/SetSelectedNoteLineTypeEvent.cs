// Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteLineTypeEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SetSelectedNoteLineTypeEvent
{
    public SetSelectedNoteLineTypeEvent()
    {
        TailCall(System.Object..ctor);
    }

    public NoteLineType get_NoteLineType()
    {
        return Result();
    }

    public void set_NoteLineType(NoteLineType value)
    {
        return;
    }

}
