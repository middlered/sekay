// Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteSkipEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ChangeNoteSkipEvent
{
    public ChangeNoteSkipEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsSkip()
    {
        return Result();
    }

    public int get_NoteId()
    {
        return Result();
    }

    public void set_IsSkip(bool value)
    {
        return;
    }

    public void set_NoteId(int value)
    {
        return;
    }

}
