// Sekai.MasterSpecialStoryEpisode
namespace Sekai;

class MasterSpecialStoryEpisode
{
    public MasterSpecialStoryEpisode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public string get_AssetbundleName()
    {
        return Result();
    }

    public int get_ChapterNo()
    {
        return Result();
    }

    public int get_EpisodeNo()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public long get_LimitedReleaseEndAt()
    {
        return Result();
    }

    public long get_LimitedReleaseStartAt()
    {
        return Result();
    }

    public int get_ReleaseConditionId()
    {
        return Result();
    }

    public int[] get_RewardResourceBoxIds()
    {
        return Result();
    }

    public string get_ScenarioId()
    {
        return Result();
    }

    public MasterSpecialStoryEpisode.BehaviourType get_SpecialStoryEpisodeType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public StoryType get_StoryType()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

}
