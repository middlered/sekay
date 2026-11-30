// Sekai.SideStoryCell.ViewData
namespace Sekai;

class SideStoryCell.ViewData
{
    public ViewData(MasterCard card)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public MasterCard get_Card()
    {
        return Result();
    }

    public string get_EpisodeImageBundleName()
    {
        return Result();
    }

    public IUserEpisodeStatus get_EpisodeStatus()
    {
        return Result();
    }

    public MasterCardEpisode get_PlayMasterCardEpisode()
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

    public void set_EpisodeImageBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_EpisodeStatus(IUserEpisodeStatus value)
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

}
