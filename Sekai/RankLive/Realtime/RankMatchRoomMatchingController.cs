// Sekai.RankLive.Realtime.RankMatchRoomMatchingController
namespace Sekai.RankLive.Realtime;

class RankMatchRoomMatchingController
{
    public RankMatchRoomMatchingController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        RankLive.Realtime.RankMatchRoomMatchingController.CreateIConnections(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.RankMatchRoomMatchingController.<PingCoroutine>d__29>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
    }

    private void CreateIConnections()
    {
        // Generated implementations: 3, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.MatchingMatchMaker>(/* … */);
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
        if (x21 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x22 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);

    B18:
        if (x23 == 0) goto B29;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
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
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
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
        TailCall(Sekai.RankLive.Realtime.RankMatchRoomMatchingController.HandleSuspend);

    B2:
        return;
    }

    private IEnumerator PingCoroutine()
    {
        // Generated implementations: 6, 588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.RankMatchRoomMatchingController.<PingCoroutine>d__29>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    public void TakeOver()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;

    B6:
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.LO) goto B17;
        // cmp x10, x9
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        if (x0 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B19;

    B15:
        return;

    B19:
        TailCall(Sekai.RankLive.Realtime.MatchingMatchMaker.RegisterCoreCallbacks);

    B17:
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

    public static RankMatchRoomMatchingController get_Instance()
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

    public bool get_IsMasterClient()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B4;

    B5:
        return Result();

    B4:
        // cmp x10, x9
        if (ArmCondition.EQ) goto B6;
        return Result();

    B6:
        if (x0 == 0) goto B9;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B10;

    B9:

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B20;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B14:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool get_IsSoloMode()
    {
        return Result();
    }

    public IConnection<MatchMakeDefine.MessageId> get_MatchMaker()
    {
        return Result();
    }

    public IConnection<MatchingPlayerStatusDefine.MessageId> get_PlayerStatusHandler()
    {
        return Result();
    }

    public IConnection<MatchingRoomStatusDefine.MessageId> get_RoomHandler()
    {
        return Result();
    }

    private void set_MatchMaker(IConnection<MatchMakeDefine.MessageId> value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayerStatusHandler(IConnection<MatchingPlayerStatusDefine.MessageId> value)
    {
        TailCall(Unresolved);
    }

    private void set_RoomHandler(IConnection<MatchingRoomStatusDefine.MessageId> value)
    {
        TailCall(Unresolved);
    }

}
