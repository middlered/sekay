// Sekai.RankLive.Realtime.LiveRankMatchController
namespace Sekai.RankLive.Realtime;

class LiveRankMatchController
{
    public LiveRankMatchController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(CP.Realtime.MultiplayCore<object>.ClearListener);

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void CreateIConnections(IPlayerStatus playerStatusHandler, ILiveScoreSendable myScoreSendable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.LiveMatchMaker>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void DestroySelf()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B10;
        goto B21;

    B9:
        CallIndirect(x8);
        if (x22 == 0) goto B21;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 == 0) goto B21;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B26;

    B20:
        CallIndirect(x8);
        if (x23 != 0) goto B15;

    B21:
        UnresolvedCall();

    B22:

    B26:
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(UnityEngine.Object.Destroy);
    }

    private void HandleSuspend()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.LiveDisconnectRequest>(/* … */);
        if (x19 == 0) goto B19;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B18;

    B16:
        return;

    B17:

    B18:
        TailJumpIndirect(x4);

    B19:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.RankLive.Realtime.LiveRankMatchController.HandleSuspend);

    B2:
        return;
    }

    public void TakeOver()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;

    B6:
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.RankMatchLiveRoom>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        RankLive.Realtime.LiveRankMatchController.CreateIConnections(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private MultiplayCore get_Core()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>.get_Instance);
    }

    public static bool get_Exist()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    private bool get_ExistCore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>.get_ExistsInstance);
    }

    public static LiveRankMatchController get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B11;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.DontDestroyOnLoad(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool get_IsSoloMode()
    {
        return Result();
    }

    public IConnection<LiveMatchMakeDefine.MessageId> get_MatchMaker()
    {
        return Result();
    }

    public IConnection<LivePlayerStatusDefine.MessageId> get_PlayerStatusHandler()
    {
        return Result();
    }

    public IConnection<LiveRoomStatusDefine.MessageId> get_RoomHandler()
    {
        return Result();
    }

    private void set_MatchMaker(IConnection<LiveMatchMakeDefine.MessageId> value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayerStatusHandler(IConnection<LivePlayerStatusDefine.MessageId> value)
    {
        TailCall(Unresolved);
    }

    private void set_RoomHandler(IConnection<LiveRoomStatusDefine.MessageId> value)
    {
        TailCall(Unresolved);
    }

}
