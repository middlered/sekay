// Sekai.SuperVirtualLive.LiveMultiplayController
namespace Sekai.SuperVirtualLive;

class LiveMultiplayController
{
    public LiveMultiplayController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.MultiplayControllerBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public override void Destroy(bool deleteStorageCache = true)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.Destroy);
    }

    public void Exit(Action onFinished)
    {
        if (x21 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B23;
        SuperVirtualLive.LiveRoomBase.IsUserStatusFinished(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x19 == 0) goto B9;
        CallIndirect(x8);
        return;

    B9:
        return;

    B10:
        if (x21 == 0) goto B23;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B23;
        SuperVirtualLive.RoomBase.GetPrivateMemberCountInLive(/* … */);
        goto B20;

    B19:

    B20:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Core.VirtualLive.VirtualLiveAPIManager.ExecuteFinishAPI(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public override void FinishVirtualLive()
    {
        if (x0 == 0) goto B10;
        SuperVirtualLive.LiveRoomBase.FinishVirtualLive(/* … */);
        if (w0 == 0) goto B9;
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B10;
        SuperVirtualLive.RoomBase.UpdateRoomFlag(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static LiveMultiplayController GetOrCreateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        if (x8 != 0) goto B18;
        goto B12;

    B11:
        UnresolvedCall();
        if (x8 != 0) goto B18;

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (w8 == 0) goto B19;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (w8 == 0) goto B20;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (w8 != 0) goto B18;

    B20:
        UnresolvedCall();
        goto B18;

    B21:
        UnresolvedCall();
    }

    public bool Ready(SuperVirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        SuperVirtualLive.LiveRoomBase.Ready(/* … */);
        SuperVirtualLive.LiveMultiplayControllerBase.ConnectGroup(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool ReturnVirtualLiveLobby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        SuperVirtualLive.LiveGroupBase.Leave(/* … */);
        if (x8 == 0) goto B11;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B9;
        SuperVirtualLive.LiveMultiplayControllerBase.ExecuteCheerPointAPI(/* … */);

    B9:
        if (x0 == 0) goto B11;
        TailCall(CP.Realtime.MultiplayCore<object>.get_InRoom);

    B11:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<CP.Realtime.Room>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B78;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LiveGroupBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B78;
        CP.Realtime.MultiplayCore<object>.AttachGroupModule(/* … */);
        if (x0 == 0) goto B78;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B78;
        CP.Realtime.MultiplayCore<object>.SetupGroup(/* … */);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.HS) goto B19;

    B17:
        if (x21 != 0) goto B20;
        goto B78;

    B19:
        // cmp x10, x9
        if (x21 == 0) goto B78;

    B20:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x9 == 0) goto B26;
        // cmp w13, w12
        if (ArmCondition.HS) goto B27;
        // cmp w13, w12
        if (ArmCondition.LO) goto B28;
        goto B29;

    B26:
        goto B28;

    B27:
        // cmp x11, x10
        // cmp w13, w12
        if (ArmCondition.HS) goto B29;

    B28:
        goto B30;

    B29:
        // cmp x11, x10

    B30:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomLinkStamp>(/* … */);
        if (x26 == 0) goto B78;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x8 == 0) goto B78;
        // cmp w12, w11
        if (ArmCondition.LO) goto B78;
        // cmp x10, x9
        if (ArmCondition.NE) goto B78;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x9 == 0) goto B45;
        // cmp w13, w12
        if (ArmCondition.HS) goto B46;
        // cmp w13, w12
        if (ArmCondition.LO) goto B47;
        goto B48;

    B45:
        goto B47;

    B46:
        // cmp x11, x10
        // cmp w13, w12
        if (ArmCondition.HS) goto B48;

    B47:
        goto B49;

    B48:
        // cmp x11, x10

    B49:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomLinkVirtualItem>(/* … */);
        if (x28 == 0) goto B78;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x8 == 0) goto B78;
        // cmp w12, w11
        if (ArmCondition.LO) goto B78;
        // cmp x10, x9
        if (ArmCondition.NE) goto B78;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x9 == 0) goto B64;
        // cmp w13, w12
        if (ArmCondition.HS) goto B65;
        // cmp w13, w12
        if (ArmCondition.LO) goto B66;
        goto B67;

    B64:
        goto B66;

    B65:
        // cmp x11, x10
        // cmp w13, w12
        if (ArmCondition.HS) goto B67;

    B66:
        goto B68;

    B67:
        // cmp x11, x10

    B68:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomLinkMessage>(/* … */);
        if (x28 == 0) goto B78;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x8 == 0) goto B78;
        // cmp w12, w11
        if (ArmCondition.LO) goto B78;
        // cmp x10, x9
        if (ArmCondition.NE) goto B78;
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x0 == 0) goto B78;
        TailCall(Unresolved);

    B78:
        UnresolvedCall();
    }

    public override void StartVirtualLive(Action onError)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecuteStartAPI);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B32;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B6:
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B9;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B9;
        SuperVirtualLive.MultiplayControllerBase.SaveConnectData(/* … */);

    B9:
        if (x8 == 0) goto B32;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B32;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B18;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B18;
        SuperVirtualLive.LiveMultiplayControllerBase.ExecuteCheerPointAPI(/* … */);

    B18:
        if (x0 == 0) goto B32;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B32;
        SuperVirtualLive.LiveRoomBase.IsRoomLinkUser(/* … */);
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B31;
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B28;
        if (x0 != 0) goto B30;
        goto B32;

    B28:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;

    B30:
        SuperVirtualLive.LiveGroupBase.UpdateMatching(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static LiveMultiplayController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LiveRoom get_Room()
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

    protected static void set_Instance(LiveMultiplayController value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

}
