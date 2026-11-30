// Sekai.Core.VirtualLive.VirtualLiveLogManager
namespace Sekai.Core.VirtualLive;

class VirtualLiveLogManager
{
    public VirtualLiveLogManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicPlay>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LoadingTime>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public UserVirtualLiveAction GetAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserVirtualLiveAction>(/* … */);
        if (x0 == 0) goto B8;
        Core.VirtualLive.VirtualLiveLogManager.Setting.GetStampUsages(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Core.VirtualLive.VirtualLiveLogManager.Setting.GetAvatarMotionUsages(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Core.VirtualLive.VirtualLiveLogManager.Setting.GetPenlightColorChangeUsages(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserVirtualLiveAction GetCheerPointAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserVirtualLiveAction>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveLogManager.Setting>(/* … */);
        TailCall(Unresolved);
    }

    public void SendLog(VirtualLiveLogAccessType accessType, int liveId, int scheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B14;
        goto B39;

    B13:
        CallIndirect(x8);
        if (x23 == 0) goto B39;

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B23;
        goto B39;

    B22:
        CallIndirect(x8);
        if (x24 == 0) goto B39;

    B23:
        if (x8 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #4
        if (ArmCondition.NE) goto B37;
        if (w8 == 0) goto B30;
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if (w0 != 0) goto B31;
        goto B37;

    B30:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if (w0 == 0) goto B37;

    B31:
        if (w8 == 0) goto B34;
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveTicketMaster(/* … */);
        if (x0 != 0) goto B35;
        goto B37;

    B34:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveTicketMaster(/* … */);
        if (x0 == 0) goto B37;

    B35:
        if (x8 == 0) goto B39;

    B37:
        UnresolvedCall();
        CallConstructor<PostUserVirtualLiveStageLogAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B39;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B39:
        UnresolvedCall();
    }

    public void SetAvatarMotionUsage(int avatarMotionId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.Setting.SetAvatarMotionUsage);

    B2:
        UnresolvedCall();
    }

    public void SetCommentCount()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void SetJumpCount()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void SetMusic(int musicId, string musicTrackType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void SetPenlightColorChangeUsage(int penlightColorId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.Setting.SetPenlightColorChangeUsage);

    B2:
        UnresolvedCall();
    }

    public void SetStampUsage(int stampId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.Setting.SetStampUsage);

    B2:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveLogManager.Setting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserVirtualLiveStageLogAPI.Setting>(/* … */);
        TailCall(Unresolved);
    }

    public LoadingTime get_CurrentLoadingTime()
    {
        return Result();
    }

    public MusicPlay get_CurrentMusic()
    {
        return Result();
    }

    private void set_CurrentLoadingTime(LoadingTime value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentMusic(MusicPlay value)
    {
        TailCall(Unresolved);
    }

}
