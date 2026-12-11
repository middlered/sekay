// Sekai.ApiData.MasterPairStoryEpisode
namespace Sekai.ApiData;

class MasterPairStoryEpisode
{
    public MasterPairStoryEpisode()
    {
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

    public bool get_IsArchive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x8

    B9:
        return Result();

    B10:
        UnresolvedCall();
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
        _ = ApiData.MasterPairStoryEpisode.IsArchive;
        // cmp w0, #0
        return Result();
    }

    public int[] get_RewardResourceBoxIds()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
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

}
