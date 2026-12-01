// Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteLineTypeEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ChangeNoteLineTypeEvent
{
    public ChangeNoteLineTypeEvent()
    {
        TailCall(System.Object..ctor);
    }

    public int get_NoteId()
    {
        return Result();
    }

    public NoteLineType get_noteLineType()
    {
        return Result();
    }

    public void set_NoteId(int value)
    {
        return;
    }

    public void set_noteLineType(NoteLineType value)
    {
        return;
    }

}
