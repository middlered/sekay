// Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SetSelectedNoteDataEvent
{
    public SetSelectedNoteDataEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsSkip()
    {
        return Result();
    }

    public NoteCategory get_NoteCategory()
    {
        return Result();
    }

    public NoteDirection get_NoteDirection()
    {
        return Result();
    }

    public NoteLineType get_NoteLineType()
    {
        return Result();
    }

    public NoteType get_NoteType()
    {
        return Result();
    }

    public void set_IsSkip(bool value)
    {
        return;
    }

    public void set_NoteCategory(NoteCategory value)
    {
        return;
    }

    public void set_NoteDirection(NoteDirection value)
    {
        return;
    }

    public void set_NoteLineType(NoteLineType value)
    {
        return;
    }

    public void set_NoteType(NoteType value)
    {
        return;
    }

}
