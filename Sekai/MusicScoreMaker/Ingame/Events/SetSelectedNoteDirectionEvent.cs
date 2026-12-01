// Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDirectionEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SetSelectedNoteDirectionEvent
{
    public SetSelectedNoteDirectionEvent()
    {
        TailCall(System.Object..ctor);
    }

    public NoteDirection get_NoteDirection()
    {
        return Result();
    }

    public void set_NoteDirection(NoteDirection value)
    {
        return;
    }

}
