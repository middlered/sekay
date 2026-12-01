// Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class MusicScoreMakerEventDispatcher.UndoableEvent
{
    public long get_FocusTicksAfterRedo()
    {
        return Result();
    }

    public long get_FocusTicksAfterUndo()
    {
        return Result();
    }

    public Action get_RedoAction()
    {
        return Result();
    }

    public Action get_UndoAction()
    {
        return Result();
    }

    public void set_FocusTicksAfterRedo(long value)
    {
        return;
    }

    public void set_FocusTicksAfterUndo(long value)
    {
        return;
    }

    public void set_RedoAction(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_UndoAction(Action value)
    {
        TailCall(Unresolved);
    }

}
