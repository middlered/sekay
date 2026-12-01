// Sekai.MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SaveMusicScoreEvent
{
    public SaveMusicScoreEvent()
    {
        TailCall(System.Object..ctor);
    }

    public string get_FileName()
    {
        return Result();
    }

    public void set_FileName(string value)
    {
        TailCall(Unresolved);
    }

}
