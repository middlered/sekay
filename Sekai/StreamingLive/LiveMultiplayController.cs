// Sekai.StreamingLive.LiveMultiplayController
namespace Sekai.StreamingLive;

class LiveMultiplayController
{
    public LiveMultiplayController()
    {
        TailCall(Sekai.SuperVirtualLive.LiveMultiplayControllerBase..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.SuperVirtualLive.LiveMultiplayControllerBase.Awake);
    }

    public override void Destroy(bool deleteStorageCache = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.Destroy);
    }

    public override void FinishVirtualLive()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        SuperVirtualLive.LiveRoomBase.FinishVirtualLive(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B13;
        _ = SuperVirtualLive.RoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B13;
        SuperVirtualLive.RoomBase.GetPrivateMemberCountInLive(/* … */);
        goto B10;

    B8:
        return;

    B9:

    B10:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecuteFinishAPI);

    B13:
        UnresolvedCall();
    }

    public static LiveMultiplayController GetOrCreateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B3:
        UnresolvedCall();

    B7:
        return Result();

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B9:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (w8 == 0) goto B27;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B7;

    B27:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B7;

    B18:
        UnresolvedCall();
    }

    public UniTask<bool> LiveReady(StreamingLiveController controller)
    {
        // Async MoveNext: 860 bytes, 43 blocks, 16 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: Sekai.StreamingLive.LiveRoom.LiveReady x1
        // Async call: Sekai.SuperVirtualLive.LiveMultiplayControllerBase.ConnectGroup x1
        // Generated implementations: 2, 952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ReturnToLobby(Action<MoveRoomResult> onFinish)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.LiveMultiplayControllerBase.DisconnectGroup(/* … */);
        SuperVirtualLive.LiveMultiplayControllerBase.ExecuteCheerPointAPI(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x9 == 0) goto B11;
        // cmp w13, w12
        if (ArmCondition.HS) goto B12;

    B11:
        goto B13;

    B12:
        // cmp x11, x10

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        StreamingLive.LiveRoom.MoveLiveToLobby(/* … */);
        if (x0 == 0) goto B16;
        StreamingLive.NoticeGroup.StopSync(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void SendPenlightTalkSelection(int penlightColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B5:
        return;

    B7:
        TailCall(Sekai.StreamingLive.LiveRoom.SendPenlightTalkSelection);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B115;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B115:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();

    B117:
        UnresolvedCall();
        CallConstructor<StreamingLive.Live.PenlightTalk.PenlightTalkRoomProgress>(/* … */);
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LiveRoomBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B114;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LiveGroupBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B114;
        CP.Realtime.MultiplayCore<object>.AttachGroupModule(/* … */);
        if (x0 == 0) goto B114;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B114;
        CP.Realtime.MultiplayCore<object>.SetupGroup(/* … */);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B13:
        if (x22 != 0) goto B16;
        goto B114;

    B15:
        // cmp x10, x9
        if (x22 == 0) goto B114;

    B16:
        CallIndirect(x9);
        if (x0 == 0) goto B114;
        CP.Realtime.MultiplayCore<object>.GetGroup(/* … */);
        if (x0 == 0) goto B130;
        // cmp w11, w10
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        goto B24;

    B130:
        UnresolvedCall();
        CallConstructor<StreamingLive.NoticeGroup>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B114;
        CP.Realtime.MultiplayCore<object>.AttachGroupModule(/* … */);
        if (x0 == 0) goto B114;
        CP.Realtime.MultiplayCore<object>.SetupGroup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B30;
        // cmp w12, w11
        if (ArmCondition.HS) goto B37;
        // cmp w12, w11
        if (ArmCondition.LO) goto B38;

    B28:
        // cmp x10, x9
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (x9 == 0) goto B34;
        // cmp w13, w12
        if (ArmCondition.HS) goto B40;

    B34:
        goto B131;

    B35:
        // cmp x9, x8
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        goto B24;

    B37:
        // cmp x10, x9
        // cmp w12, w11
        if (ArmCondition.HS) goto B28;

    B38:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B40:
        // cmp x11, x10

    B131:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomLinkStamp>(/* … */);
        if (x27 == 0) goto B114;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B114;
        // cmp w12, w11
        if (ArmCondition.LO) goto B114;
        // cmp x10, x9
        if (ArmCondition.NE) goto B114;
        SuperVirtualLive.LiveMultiplayControllerBase.AttachRoomLinkItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x8 == 0) goto B54;
        // cmp w12, w11
        if (ArmCondition.HS) goto B59;
        // cmp w12, w11
        if (ArmCondition.LO) goto B60;

    B52:
        // cmp x10, x9
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        if (x9 == 0) goto B58;
        // cmp w13, w12
        if (ArmCondition.HS) goto B62;

    B58:
        goto B132;

    B59:
        // cmp x10, x9
        // cmp w12, w11
        if (ArmCondition.HS) goto B52;

    B60:
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B62:
        // cmp x11, x10

    B132:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomLinkVirtualItem>(/* … */);
        if (x27 == 0) goto B114;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x8 == 0) goto B114;
        // cmp w12, w11
        if (ArmCondition.LO) goto B114;
        // cmp x10, x9
        if (ArmCondition.NE) goto B114;
        SuperVirtualLive.LiveMultiplayControllerBase.AttachRoomLinkItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x8 == 0) goto B76;
        // cmp w12, w11
        if (ArmCondition.HS) goto B81;
        // cmp w12, w11
        if (ArmCondition.LO) goto B82;

    B74:
        // cmp x10, x9
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        if (x9 == 0) goto B80;
        // cmp w13, w12
        if (ArmCondition.HS) goto B84;

    B80:
        goto B133;

    B81:
        // cmp x10, x9
        // cmp w12, w11
        if (ArmCondition.HS) goto B74;

    B82:
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B84:
        // cmp x11, x10

    B133:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomLinkMessage>(/* … */);
        if (x27 == 0) goto B114;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x8 == 0) goto B114;
        // cmp w12, w11
        if (ArmCondition.LO) goto B114;
        // cmp x10, x9
        if (ArmCondition.NE) goto B114;
        SuperVirtualLive.LiveMultiplayControllerBase.AttachRoomLinkItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x8 == 0) goto B98;
        // cmp w12, w11
        if (ArmCondition.HS) goto B103;
        // cmp w12, w11
        if (ArmCondition.LO) goto B104;

    B96:
        // cmp x10, x9
        if ((w8 & (1UL << 0)) == 0) goto B99;
        goto B100;

    B98:
        if ((w8 & (1UL << 0)) != 0) goto B100;

    B99:
        UnresolvedCall();

    B100:
        if (x9 == 0) goto B102;
        // cmp w13, w12
        if (ArmCondition.HS) goto B106;

    B102:
        goto B134;

    B103:
        // cmp x10, x9
        // cmp w12, w11
        if (ArmCondition.HS) goto B96;

    B104:
        if ((w8 & (1UL << 0)) == 0) goto B99;
        goto B100;

    B106:
        // cmp x11, x10

    B134:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();

    B136:
        CallConstructor<SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();

    B138:
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.RegisterReceiver(/* … */);
        if (x24 == 0) goto B114;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        if (x8 == 0) goto B114;
        // cmp w12, w11
        if (ArmCondition.LO) goto B114;
        // cmp x10, x9
        if (ArmCondition.NE) goto B114;
        TailCall(Sekai.SuperVirtualLive.LiveMultiplayControllerBase.AttachRoomLinkItem);

    B114:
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
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecuteStartAPI);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LiveMultiplayControllerBase.Update(/* … */);
        if (x8 == 0) goto B23;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B23;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B11;
        SuperVirtualLive.LiveMultiplayControllerBase.ExecuteCheerPointAPI(/* … */);

    B11:
        _ = SuperVirtualLive.MultiplayControllerBase.IsDisconnected;
        if ((w0 & (1UL << 0)) != 0) goto B22;
        _ = SuperVirtualLive.MultiplayControllerBase.IsRejoining;
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B22;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B18:
        if (x0 == 0) goto B23;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B23;
        TailCall(Sekai.StreamingLive.NoticeGroup.Update);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public UniTask WaitCoreConnectingAsync(Action endAction)
    {
        // Async MoveNext: 1092 bytes, 61 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public LiveGroup get_Group()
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

    public bool get_InNoiceGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(CP.Realtime.Group.get_IsJoined);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static LiveMultiplayController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NoticeGroup get_NoticeGroup()
    {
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    protected void set_NoticeGroup(NoticeGroup value)
    {
        TailCall(Unresolved);
    }

}
