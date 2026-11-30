// Sekai.MasterUnitStoryEpisode
namespace Sekai;

class MasterUnitStoryEpisode
{
    public MasterUnitStoryEpisode()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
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

    public StoryType get_StoryType()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

    public UnitEpisodeCategoryType get_UnitEpisodeCategory()
    {
        return Result();
    }

    public void set_UnitEpisodeCategory(UnitEpisodeCategoryType value)
    {
        return;
    }

}
