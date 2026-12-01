// Sekai.MusicScoreMaker.Ingame.Events.SelectCategoryAndAddNoteEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SelectCategoryAndAddNoteEvent
{
    public SelectCategoryAndAddNoteEvent()
    {
        TailCall(System.Object..ctor);
    }

    public int get_Lane()
    {
        return Result();
    }

    public MusicScoreMakerUtility.ToolType get_NoteCategory()
    {
        return Result();
    }

    public long get_Ticks()
    {
        return Result();
    }

    public void set_Lane(int value)
    {
        return;
    }

    public void set_NoteCategory(MusicScoreMakerUtility.ToolType value)
    {
        return;
    }

    public void set_Ticks(long value)
    {
        return;
    }

}
