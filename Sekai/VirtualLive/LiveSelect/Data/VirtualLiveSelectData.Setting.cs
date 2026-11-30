// Sekai.VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting
namespace Sekai.VirtualLive.LiveSelect.Data;

class VirtualLiveSelectData.Setting
{
    public VirtualLiveSelectData.Setting Duplicate()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Initialize()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool IsValid()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B10;
        // cmp w8, #0
        return Result();

    B3:
        if (x8 == 0) goto B10;
        // cmp w9, #3
        if (ArmCondition.LO) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B8;

    B7:
        if (x8 == 0) goto B10;

    B8:
        return Result();

    B9:
        if (x8 != 0) goto B8;

    B10:
        return Result();
    }

    public IUIPartsCharacterIconConfiguration[] get_AfterEventPerformerIconConfigurations()
    {
        return Result();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public MasterVirtualLiveBeginnerSchedule get_BeginnerSchedule()
    {
        return Result();
    }

    public bool get_IsAfterLive()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public bool get_IsDuringShow()
    {
        // cmp x8, #1
        return Result();
    }

    public bool get_IsEnd()
    {
        return Result();
    }

    public bool get_IsGroupedVirtualLive()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsJoin()
    {
        return Result();
    }

    public bool get_IsOpeningStreamingLive()
    {
        if (x8 == 0) goto B3;
        // cmp w8, #4
        if (ArmCondition.NE) goto B3;
        // cmp w8, #2
        return Result();

    B3:
        return Result();
    }

    public MasterVirtualLive get_Live()
    {
        return Result();
    }

    public IUIPartsCharacterIconConfiguration[] get_LivePerformerIconConfigurations()
    {
        return Result();
    }

    public MasterVirtualLiveCharacter[] get_LivePerformers()
    {
        return Result();
    }

    public MasterVirtualLive[] get_Lives()
    {
        return Result();
    }

    public VirtualLivePlatformType get_PlatformType()
    {
        return Result();
    }

    public MasterVirtualLiveSchedule get_Schedule()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public LiveScheduleStatus get_Status()
    {
        return Result();
    }

    public TimeSpan get_UntilTimespan()
    {
        return Result();
    }

    public long get_UntilTimestamp()
    {
        return Result();
    }

    public UserVirtualLiveReward get_UserVirtualLiveReward()
    {
        return Result();
    }

    public MasterVirtualLiveGroup get_VirtualLiveGroup()
    {
        return Result();
    }

    public void set_AfterEventPerformerIconConfigurations(IUIPartsCharacterIconConfiguration[] value)
    {
        TailCall(Unresolved);
    }

    public void set_AssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_BeginnerSchedule(MasterVirtualLiveBeginnerSchedule value)
    {
        TailCall(Unresolved);
    }

    public void set_IsEnd(bool value)
    {
        return;
    }

    public void set_IsJoin(bool value)
    {
        return;
    }

    public void set_Live(MasterVirtualLive value)
    {
        TailCall(Unresolved);
    }

    public void set_LivePerformerIconConfigurations(IUIPartsCharacterIconConfiguration[] value)
    {
        TailCall(Unresolved);
    }

    public void set_LivePerformers(MasterVirtualLiveCharacter[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Lives(MasterVirtualLive[] value)
    {
        TailCall(Unresolved);
    }

    public void set_PlatformType(VirtualLivePlatformType value)
    {
        return;
    }

    public void set_Schedule(MasterVirtualLiveSchedule value)
    {
        TailCall(Unresolved);
    }

    public void set_Seq(int value)
    {
        return;
    }

    public void set_Status(LiveScheduleStatus value)
    {
        return;
    }

    public void set_UntilTimespan(TimeSpan value)
    {
        return;
    }

    public void set_UntilTimestamp(long value)
    {
        return;
    }

    public void set_UserVirtualLiveReward(UserVirtualLiveReward value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveGroup(MasterVirtualLiveGroup value)
    {
        TailCall(Unresolved);
    }

}
