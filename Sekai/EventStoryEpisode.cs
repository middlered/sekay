// Sekai.EventStoryEpisode
namespace Sekai;

class EventStoryEpisode
{
    public EventStoryEpisode()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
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

    public bool get_IsChapterEpisode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        // cmp w8, #1
        if (x19 == 0) goto B13;
        if (ArmCondition.LT) goto B21;
        goto B7;

    B25:
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;

    B7:
        if (x27 == 0) goto B22;
        if (w8 == 0) goto B11;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B25;
        goto B12;

    B11:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B25;

    B12:
        UnresolvedCall();
        goto B25;

    B13:
        if (ArmCondition.LT) goto B22;

    B15:
        if (x8 == 0) goto B22;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        // cmp w20, w8
        if (ArmCondition.LT) goto B15;

    B20:
        if (x19 == 0) goto B22;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B22:
        UnresolvedCall();
    }

    public string get_ScenarioId()
    {
        return Result();
    }

    public StoryType get_StoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEventStory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEvent(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B9;
        // cmp x0, x8
        return Result();

    B9:
        UnresolvedCall();
    }

    public string get_Title()
    {
        return Result();
    }

}
