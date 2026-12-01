// Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ChangeNoteCategoryEvent
{
    public ChangeNoteCategoryEvent()
    {
        TailCall(System.Object..ctor);
    }

    public NoteCategory get_NoteCategory()
    {
        return Result();
    }

    public NoteDirection get_NoteDirection()
    {
        return Result();
    }

    public int get_NoteId()
    {
        return Result();
    }

    public void set_NoteCategory(NoteCategory value)
    {
        return;
    }

    public void set_NoteDirection(NoteDirection value)
    {
        return;
    }

    public void set_NoteId(int value)
    {
        return;
    }

}
