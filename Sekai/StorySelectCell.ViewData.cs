// Sekai.StorySelectCell.ViewData
namespace Sekai;

class StorySelectCell.ViewData
{
    public ViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public string get_EpisodeImageBundleName()
    {
        return Result();
    }

    public IUserEpisodeStatus get_EpisodeStatus()
    {
        return Result();
    }

    public StorySelectCell.ViewData.StoryExtension get_Extension()
    {
        return Result();
    }

    public string get_ScenarioBundleName()
    {
        return Result();
    }

    public string get_ScenarioVoiceBundleName()
    {
        return Result();
    }

    public IMasterStoryEpisode get_StoryEpisode()
    {
        return Result();
    }

    public ScreenLayerStorySelect.StorySelectType get_StorySelectType()
    {
        return Result();
    }

    public void set_EpisodeImageBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_EpisodeStatus(IUserEpisodeStatus value)
    {
        TailCall(Unresolved);
    }

    public void set_Extension(StorySelectCell.ViewData.StoryExtension value)
    {
        TailCall(Unresolved);
    }

    public void set_ScenarioBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ScenarioVoiceBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_StoryEpisode(IMasterStoryEpisode value)
    {
        TailCall(Unresolved);
    }

    public void set_StorySelectType(ScreenLayerStorySelect.StorySelectType value)
    {
        return;
    }

}
