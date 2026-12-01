// Sekai.MusicScoreMaker.Ingame.Events.SetSelectedMusicScoreBarIndexEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SetSelectedMusicScoreBarIndexEvent
{
    public SetSelectedMusicScoreBarIndexEvent()
    {
        TailCall(System.Object..ctor);
    }

    public float get_SelectedBarIndex()
    {
        return Result();
    }

    public void set_SelectedBarIndex(float value)
    {
        return;
    }

}
