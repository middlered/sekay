// Sekai.MusicScoreMaker.Ingame.Events.UndoRedoStackChangedEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class UndoRedoStackChangedEvent
{
    public UndoRedoStackChangedEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_CanRedo()
    {
        return Result();
    }

    public bool get_CanUndo()
    {
        return Result();
    }

    public void set_CanRedo(bool value)
    {
        return;
    }

    public void set_CanUndo(bool value)
    {
        return;
    }

}
