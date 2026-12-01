// Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ShowNoteChangeButtonsEvent
{
    public ShowNoteChangeButtonsEvent()
    {
        TailCall(System.Object..ctor);
    }

    public NoteGroupType get_GroupType()
    {
        return Result();
    }

    public MusicScoreNoteBase[] get_SelectedNotes()
    {
        return Result();
    }

    public void set_GroupType(NoteGroupType value)
    {
        return;
    }

    public void set_SelectedNotes(MusicScoreNoteBase[] value)
    {
        TailCall(Unresolved);
    }

}
