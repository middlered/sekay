// Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class AddNoteListEvent
{
    public AddNoteListEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsSkip()
    {
        return Result();
    }

    public int get_Lane()
    {
        return Result();
    }

    public NoteCategory get_NoteCategory()
    {
        return Result();
    }

    public int get_NoteId()
    {
        return Result();
    }

    public NoteLineType get_NoteLineType()
    {
        return Result();
    }

    public long get_Ticks()
    {
        return Result();
    }

    public void set_IsSkip(bool value)
    {
        return;
    }

    public void set_Lane(int value)
    {
        return;
    }

    public void set_NoteCategory(NoteCategory value)
    {
        return;
    }

    public void set_NoteId(int value)
    {
        return;
    }

    public void set_NoteLineType(NoteLineType value)
    {
        return;
    }

    public void set_Ticks(long value)
    {
        return;
    }

}
