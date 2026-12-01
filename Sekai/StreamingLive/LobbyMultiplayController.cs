// Sekai.StreamingLive.LobbyMultiplayController
namespace Sekai.StreamingLive;

class LobbyMultiplayController
{
    public LobbyMultiplayController()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyMultiplayControllerBase..ctor);
    }

    protected override void AfterRejoin()
    {
        SuperVirtualLive.MultiplayControllerBase.AfterRejoin(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        if (x20 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyMultiplayControllerBase.Awake);
    }

    public static LobbyMultiplayController CreateInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B34;
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B35;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B33:
        TailCall(Sekai.StreamingLive.LobbyMultiplayController.get_Instance);

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B38;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B38;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        TailCall(Sekai.StreamingLive.LobbyMultiplayController.get_Instance);

    B38:
        UnresolvedCall();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 2036 bytes, 117 blocks, 43 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.AttachGroupModule x1
        // Async call: CP.Realtime.MultiplayCore<object>.DetachGroupModule x1
        // Async call: CP.Realtime.MultiplayCore<object>.GetGroup x1
        // Async call: CP.Realtime.MultiplayCore<object>.SetupGroup x1
        // Async call: CP.Realtime.MultiplayCore<object>.TakeOverRoomModule x1
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLiveSchedule x1
        // Async call: Sekai.StreamingLive.NoticeGroup..ctor x1
        // Async call: Sekai.SuperVirtualLive.LobbyRoomBase..ctor x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.CheckConnectionStatus x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.StartRejoin x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.StopRejoin x1
        // Async call: Sekai.SuperVirtualLive.RoomBase.GetScheduleId x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Generated implementations: 4, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LobbyMultiplayControllerBase.Update(/* … */);
        _ = SuperVirtualLive.MultiplayControllerBase.IsDisconnected;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        _ = SuperVirtualLive.MultiplayControllerBase.IsRejoining;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B13;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (x0 == 0) goto B14;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        TailCall(Sekai.StreamingLive.NoticeGroup.Update);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B16;

    B14:
        TailCall(UnityEngine.Object.op_Inequality);

    B15:
        UnresolvedCall();
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public bool get_InNoiceGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B7:
        if (x0 == 0) goto B12;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        TailCall(CP.Realtime.Group.get_IsJoined);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static LobbyMultiplayController get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w10 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x8 != 0) goto B15;
        goto B17;

    B13:
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B15:
        // cmp w13, w12
        if (ArmCondition.LO) goto B17;
        // cmp x11, x9
        if (ArmCondition.EQ) goto B18;

    B17:
        return Result();

    B18:
        if ((w10 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B21:
        // cmp w12, w11
        if (ArmCondition.LO) goto B17;
        // cmp x10, x9
        return Result();
    }

    public NoticeGroup get_NoticeGroup()
    {
        return Result();
    }

    public LobbyRoom get_Room()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

    protected void set_NoticeGroup(NoticeGroup value)
    {
        TailCall(Unresolved);
    }

}
