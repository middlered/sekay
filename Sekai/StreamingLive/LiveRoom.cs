// Sekai.StreamingLive.LiveRoom
namespace Sekai.StreamingLive;

class LiveRoom
{
    public LiveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<StreamingLive.Live.PenlightTalk.PenlightTalkRoomProgress>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.LiveRoomBase..ctor);
    }

    private bool CheckPenlightColorSendTime()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s8, s9
        if (ArmCondition.MI) goto B2;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B2:
        // fcmp s8, s9
        return Result();
    }

    public override void ClearCallbacks()
    {
        SuperVirtualLive.LiveRoomBase.ClearCallbacks(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    private RoomCreateOption CreateLobbyRoomOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Exit()
    {
        TailJumpIndirect(x2);
    }

    public Dictionary<int, int> GetPenlightTalkProgress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LiveRoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        return;
    }

    public override void Join(string roomId, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B17;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B17;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B16;

    B14:
        TailCall(CP.Realtime.Room.ExecuteOnJoinRoomFailedHandler);

    B15:

    B16:
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public UniTask<bool> LiveReady()
    {
        // Async MoveNext: 868 bytes, 48 blocks, 14 conditional branches.
        // Async call: CP.Realtime.Room.SendPlayerProperty x1
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.Realtime.SyncProperty.AddSendData x1
        // Async call: CP.Realtime.SyncProperty.ClearSendData x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.SuperVirtualLive.RoomBase.ClearAvatarProperties x1
        // Async call: Sekai.VirtualLiveUtility.GetRoomSyncType x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 960 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void MoveLiveToLobby(Action<MoveRoomResult> onFinish)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B3:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x19 != 0) goto B20;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B8:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B10:
        if (w8 == 0) goto B24;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        if (x19 == 0) goto B5;
        goto B21;

    B17:
        if (x0 == 0) goto B30;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x19 == 0) goto B5;

    B20:

    B21:
        CallIndirect(x8);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B24:
        UnresolvedCall();
        goto B11;

    B25:
        SuperVirtualLive.RoomBase.SetupPropertiesForMove(/* … */);
        if (x0 == 0) goto B30;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B30;
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        if (x0 == 0) goto B30;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.RoomBase.SendCustomMove(/* … */);
        return;

    B30:
        UnresolvedCall();
    }

    protected void OnMessageReceivePenlightColor(ref MessagePacketData receiveData)
    {
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x0 == 0) goto B7;
        StreamingLive.RoomLinkPenlightColor.Push(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMessageReceivePenlightColorType(ref MessagePacketData receiveData)
    {
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected void OnMessageReceivePenlightTalkStamp(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LiveRoomBase.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        SuperVirtualLive.RoomBase.OnPush(/* … */);
        // cmp w21, w8
        if (ArmCondition.NE) goto B8;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B22;
        goto B15;
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnRequestTimeout(RequestMonitor.Element element)
    {
        if (x1 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        SuperVirtualLive.RoomBase.OnResponse(/* … */);
        // cmp w22, w8
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.SuperVirtualLive.RoomBase.SendReJoinAfter);

    B4:
        // cmp w8, #0xdb6
        if (ArmCondition.NE) goto B14;
        // cmp w21, #0x15
        if (ArmCondition.EQ) goto B7;
        // cmp w21, #1
        if (ArmCondition.NE) goto B17;

    B7:
        if (x19 == 0) goto B21;
        // cmp w21, #1
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B21;
        _ = CP.Realtime.Room.MyPlayer;
        if (x25 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B19;

    B14:
        // cmp w22, w8
        if (ArmCondition.NE) goto B19;
        // cmp w21, #1
        if (ArmCondition.NE) goto B20;
        TailJumpIndirect(x4);

    B17:
        if (x8 == 0) goto B19;
        CallIndirect(x9);

    B19:
        return;

    B20:
        CP.Realtime.Room.Reset(/* … */);
        TailCall(CP.Realtime.Room.ExecuteOnRoomSyncErrorHandler);

    B21:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LiveRoomBase.OnRoomPropertyChanged(/* … */);
        if (x20 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void OnRoomSyncComplete()
    {
        SuperVirtualLive.LiveRoomBase.OnRoomSyncComplete(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void OnRoomSyncError()
    {
        SuperVirtualLive.LiveRoomBase.OnRoomSyncError(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void RemoveListeners()
    {
        TailCall(CP.Realtime.Room.RemoveListeners);
    }

    public override void RequestSync(Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B10;
        if (w19 != 0) goto B16;
        if (x19 == 0) goto B21;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B18;

    B10:
        if (x19 == 0) goto B21;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B20;

    B16:
        return;

    B17:

    B18:
        TailJumpIndirect(x5);

    B19:

    B20:
        TailJumpIndirect(x5);

    B21:
        UnresolvedCall();
    }

    protected override void ResponseJoinPostProcess(uint cmd, uint status, byte[] payload)
    {
        // cmp w8, #0xdb6
        if (ArmCondition.NE) goto B13;
        // cmp w2, #1
        if (ArmCondition.NE) goto B14;
        CP.Realtime.Room.StopSync(/* … */);
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        goto B16;

    B13:
        TailCall(Sekai.SuperVirtualLive.RoomBase.ResponseJoinPostProcess);

    B14:
        if (x9 == 0) goto B17;
        CallIndirect(x10);

    B16:

    B17:
        // cmp w20, w8
        CP.Realtime.Room.CallJoinPatternProcessInternal(/* … */);
        return;
    }

    public void SendPenlightColor(int colorId, int typeId)
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B4;
        _ = UnityEngine.Time.realtimeSinceStartup;
        CP.Realtime.Room.SendMessage(/* … */);
        CP.Realtime.Room.SendMessage(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B5;
        if (x22 == 0) goto B5;
        TailCall(Sekai.StreamingLive.RoomLinkPenlightColor.Push);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SendPenlightTalkProgress(Dictionary<int, int> progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        TailJumpIndirect(x4);

    B6:
        UnresolvedCall();
    }

    public void SendPenlightTalkSelection(int penlightColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B7:
        UnresolvedCall();
    }

    public void SendPenlightTalkStamp(int selectedColorID)
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    protected override void SetupListeners()
    {
        TailCall(CP.Realtime.Room.SetupListeners);
    }

    public override bool StartVirtualLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        if (x20 == 0) goto B20;
        UserDataManager.GetVirtualLiveScheduleStatus(/* … */);
        if (x0 == 0) goto B10;
        _ = UserVirtualLiveScheduleStatus.LiveScheduleStatus;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B5:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B21;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (w20 != 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        SuperVirtualLive.RoomBase.UpdatePlayerFlag(/* … */);
        return Result();

    B19:
        _ = CP.Realtime.Room.MyPlayer;
        SuperVirtualLive.RoomBase.CheckPlayerFlag(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public override void TakeOver(Room source, MonoBehaviour executor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CP.Realtime.Room.TakeOver(/* … */);
        _ = ClientConfig.StreamingLive.MoveRoomTimeout;
        // fcmp s0, #0.0
        TailCall(Sekai.SuperVirtualLive.RoomBase.SetupMasterData);

    B6:
        UnresolvedCall();
    }

    public int get_LiveGroupShareCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private Action<int, int> get_OnReceivePenlightColor()
    {
        return Result();
    }

    public Action<int> get_OnReceivePenlightTalkRequest()
    {
        return Result();
    }

    public Action<string, int> get_OnReceivePenlightTalkStamp()
    {
        return Result();
    }

    public Action<string> get_OnSwitchRoomLinkUser()
    {
        return Result();
    }

    public void set_OnReceivePenlightColor(Action<int, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePenlightTalkRequest(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePenlightTalkStamp(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRecvOtherRoomPenlightColor(Action<int, int> value)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void set_OnSwitchRoomLinkUser(Action<string> value)
    {
        TailCall(Unresolved);
    }

}
