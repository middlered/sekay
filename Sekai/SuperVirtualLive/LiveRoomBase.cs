// Sekai.SuperVirtualLive.LiveRoomBase
namespace Sekai.SuperVirtualLive;

class LiveRoomBase
{
    public LiveRoomBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B10;
        TailCall(CP.Realtime.Room..ctor);

    B10:
        UnresolvedCall();
        TailCall(CP.Realtime.Room..ctor);
    }

    public override void ClearCallbacks()
    {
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
        if (x0 == 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Unresolved);
    }

    public void ClearChatChannel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B5:
        UnresolvedCall();
    }

    public void ClearLobbyProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B9:
        UnresolvedCall();
    }

    public bool FinishVirtualLive()
    {
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        SuperVirtualLive.RoomBase.UpdateRoomFlag(/* … */);

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    protected Nullable<VirtualLiveScheduleStatus> GetUserScheduleStatus()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w21, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UserDataManager.GetVirtualLiveBeginnerScheduleStatus(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B20:
        return Result();

    B9:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UserDataManager.GetVirtualLiveScheduleStatus(/* … */);
        if (x0 == 0) goto B20;
        _ = UserVirtualLiveScheduleStatus.LiveScheduleStatus;
        goto B25;

    B6:
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        _ = UserVirtualLiveBeginnerScheduleStatus.LiveScheduleStatus;

    B25:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    public override void Initialize()
    {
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
        SuperVirtualLive.RoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LiveItemData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LiveMessageItemData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        TailCall(CP.Realtime.Room.RegisterMessageReceiver);
    }

    public bool IsRoomLinkUser()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B5;
        System.String.op_Equality(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsUserStatusFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        SuperVirtualLive.LiveRoomBase.GetUserScheduleStatus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        return Result();

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w19, #1
        return Result();
    }

    private string MergeStampData(string stampName, int balloonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        return Result();
    }

    protected override void OnCreateRoom()
    {
        return;
    }

    protected override void OnCreateRoomFailed()
    {
        return;
    }

    protected override void OnEnterPlayer(string userId)
    {
        return;
    }

    protected override void OnJoinRandomRoomFailed(Room.JoinFailedCause cause)
    {
        return;
    }

    protected override void OnJoinRoom()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnJoinRoomFailed(Room.JoinFailedCause cause)
    {
        return;
    }

    protected override void OnLeavePlayer(string userId)
    {
        if (x9 == 0) goto B6;
        CallIndirect(x10);

    B6:
        TailCall(Sekai.SuperVirtualLive.RoomBase.OnLeavePlayer);
    }

    protected override void OnLeaveRoom()
    {
        return;
    }

    protected override void OnLeaveRoomFailed()
    {
        return;
    }

    protected void OnMessageReceiveCustomStamp(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.Realtime.MessagePacketData.GetString(/* … */);
        if (x0 == 0) goto B5;
        System.String.Substring(/* … */);
        UnresolvedCall();
        System.String.Substring(/* … */);
        System.Int32.Parse(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    protected void OnMessageReceiveGesture(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    protected void OnMessageReceiveItem(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B12;
        CallIndirect(x9);

    B6:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        SuperVirtualLive.RoomLinkVirtualItem.Push(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected void OnMessageReceiveJump(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        CP.Realtime.MessagePacketData.GetFloat(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    protected void OnMessageReceiveMessageItem(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;

    B5:
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B14;
        CallIndirect(x9);

    B8:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        SuperVirtualLive.RoomLinkMessage.Push(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected void OnMessageReceiveStamp(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B8;
        SuperVirtualLive.RoomLinkStamp.Push(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void OnNetworkObjectDestroy(NetworkObject nobj)
    {
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    protected override void OnNetworkObjectInstantiated(NetworkObject nobj, GameObject go)
    {
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        SuperVirtualLive.RoomBase.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B22;
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B23;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        // cmp w22, #3
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.GetCurrentTimestamp(/* … */);
        CallIndirect(x8);

    B17:
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w22, #3
        if (ArmCondition.EQ) goto B22;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B22;
        CallIndirect(x9);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains);

    B10:
        UnresolvedCall();
    }

    protected override void OnRoomSyncComplete()
    {
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.RoomBase.SetupMasterData);
    }

    protected override void OnRoomSyncError()
    {
        return;
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        CP.Realtime.Room.OnSwitchMasterClient(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;
    }

    private void PurgeStampData(string stampData, out string stampName, out int balloonId)
    {
        if (x1 == 0) goto B2;
        System.String.Substring(/* … */);
        UnresolvedCall();
        System.String.Substring(/* … */);
        System.Int32.Parse(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public bool Ready()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        return Result();

    B9:
        if (x8 == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    public void SendCustomStamp(string stampName, int balloonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        CP.Realtime.Room.SendMessage(/* … */);
        return;
    }

    public void SendGesture(int gestureId)
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    public void SendItem(int itemId, Vector3 spawnPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x2 == 0) goto B5;
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x21 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.RoomLinkVirtualItem.Push);

    B5:
        UnresolvedCall();
    }

    public void SendJump(float power)
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    public void SendMessageItem(VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x2 == 0) goto B9;
        // cmp w21, #0x3e7
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        TailCall(Sekai.SuperVirtualLive.RoomLinkMessage.Push);

    B9:
        UnresolvedCall();
    }

    public void SendStamp(int stampId)
    {
        CP.Realtime.Room.SendMessage(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x20 == 0) goto B2;
        TailCall(Sekai.SuperVirtualLive.RoomLinkStamp.Push);

    B2:
        UnresolvedCall();
    }

    public virtual bool StartVirtualLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LiveRoomBase.GetUserScheduleStatus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w20 != 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B28;
        SuperVirtualLive.RoomBase.UpdatePlayerFlag(/* … */);
        return Result();

    B28:
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B33;
        if (x0 == 0) goto B34;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        return Result();

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    public long get_LiveElapsedTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();
    }

    public long get_LiveStartTime()
    {
        return Result();
    }

    public Action<string, string, int> get_OnReceiveCustomStamp()
    {
        return Result();
    }

    public Action<string, int> get_OnReceiveGesture()
    {
        return Result();
    }

    public Action<string, int, Vector3> get_OnReceiveItem()
    {
        return Result();
    }

    public Action<string, float> get_OnReceiveJump()
    {
        return Result();
    }

    public Action<string, string, VirtualLiveCurrencyType, int, string, bool> get_OnReceiveMessageItem()
    {
        return Result();
    }

    public Action get_OnReceiveRequestGroupConnect()
    {
        return Result();
    }

    public Action<string, int> get_OnReceiveStamp()
    {
        return Result();
    }

    public Action<long> get_OnStartLive()
    {
        return Result();
    }

    public RoomLinkMessage get_RoomLinkMessage()
    {
        return Result();
    }

    public RoomLinkStamp get_RoomLinkStamp()
    {
        return Result();
    }

    public RoomLinkVirtualItem get_RoomLinkVirtualItem()
    {
        return Result();
    }

    private void set_LiveStartTime(long value)
    {
        return;
    }

    public void set_OnReceiveCustomStamp(Action<string, string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveGesture(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveItem(Action<string, int, Vector3> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveJump(Action<string, float> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveMessageItem(Action<string, string, VirtualLiveCurrencyType, int, string, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveOtherMessageItem(Action<string, string, VirtualLiveCurrencyType, int, string, bool> value)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void set_OnReceiveRequestGroupConnect(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveStamp(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRecvOtherRoomAction(Action<string, string, ActionParam> value)
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        return;
    }

    public void set_OnStartLive(Action<long> value)
    {
        TailCall(Unresolved);
    }

    public void set_RoomLinkMessage(RoomLinkMessage value)
    {
        TailCall(Unresolved);
    }

    public void set_RoomLinkStamp(RoomLinkStamp value)
    {
        TailCall(Unresolved);
    }

    public void set_RoomLinkVirtualItem(RoomLinkVirtualItem value)
    {
        TailCall(Unresolved);
    }

}
