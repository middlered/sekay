// Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class LoadMusicScoreEvent
{
    public LoadMusicScoreEvent()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_ClearNotesAndSpeedEvents()
    {
        return Result();
    }

    public bool get_DiscardSpeedChanges()
    {
        return Result();
    }

    public string get_FileName()
    {
        return Result();
    }

    public void set_ClearNotesAndSpeedEvents(bool value)
    {
        return;
    }

    public void set_DiscardSpeedChanges(bool value)
    {
        return;
    }

    public void set_FileName(string value)
    {
        TailCall(Unresolved);
    }

}
