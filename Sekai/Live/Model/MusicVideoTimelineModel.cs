// Sekai.Live.Model.MusicVideoTimelineModel
namespace Sekai.Live.Model;

class MusicVideoTimelineModel
{
    public MusicVideoTimelineModel(PlayableDirector[] playableDirectors)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void RegisterCutInControlDirector(PlayableDirector cutInControlDirector)
    {
        TailCall(Unresolved);
    }

    public PlayableDirector get_CutInControlDirector()
    {
        return Result();
    }

    private void set_CutInControlDirector(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
