// Sekai.SuperVirtualLive.LobbyLiveStatusView
namespace Sekai.SuperVirtualLive;

class LobbyLiveStatusView
{
    public LobbyLiveStatusView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    private LiveScheduleStatus GetStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B18:
        return Result();

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B8:
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B22;
        SuperVirtualLive.RoomBase.CheckRoomFlag(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B27:
        return Result();

    B13:
        if (x20 == 0) goto B19;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B22:
        UnresolvedCall();
    }

    private void OnClickLive()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLive masterVirtualLive, MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        SuperVirtualLive.LobbyLiveStatusView.UpdateContent(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyLiveStatusView.Setup);
    }

    public void Setup(MasterVirtualLive masterVirtualLive, MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        SuperVirtualLive.LobbyLiveStatusView.UpdateContent(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyLiveStatusView.Setup);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LobbyLiveStatusView.GetStatus(/* … */);
        // cmp w0, w8
        if (ArmCondition.EQ) goto B4;
        SuperVirtualLive.LobbyLiveStatusView.UpdateContent(/* … */);

    B4:
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        VirtualLiveUtility.GetUntilLiveTimestamp(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        VirtualLiveUtility.GetUntilLiveTimestamp(/* … */);
        goto B15;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        VirtualLiveUtility.GetUntilLiveTimestamp(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        VirtualLiveUtility.GetUntilLiveTimestamp(/* … */);

    B15:
        // cmp w9, #3
        if (ArmCondition.EQ) goto B26;
        // cmp w9, #4
        if (ArmCondition.NE) goto B38;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B38;
        if (x24 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        goto B22;

    B21:
        // cmp w25, w8
        if (ArmCondition.GE) goto B37;

    B22:
        if (x20 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        goto B21;

    B26:
        // cmp w8, w9
        if (ArmCondition.NE) goto B28;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B38;

    B28:
        if (x25 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B32;

    B31:
        // cmp w26, w8
        if (ArmCondition.GE) goto B36;

    B32:
        if (x20 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        goto B31;

    B36:
        goto B38;

    B37:

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private void UpdateContent()
    {
        if (x0 == 0) goto B14;
        // cmp w8, #4
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B14;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.ParticleSystem.Play);

    B9:
        if (x0 == 0) goto B14;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public LiveScheduleStatus get_CurrentStatus()
    {
        return Result();
    }

    public Action get_OnGotoLive()
    {
        return Result();
    }

    private void set_CurrentStatus(LiveScheduleStatus value)
    {
        return;
    }

    public void set_OnGotoLive(Action value)
    {
        TailCall(Unresolved);
    }

}
