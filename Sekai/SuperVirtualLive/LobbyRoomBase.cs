// Sekai.SuperVirtualLive.LobbyRoomBase
namespace Sekai.SuperVirtualLive;

class LobbyRoomBase
{
    public LobbyRoomBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B4;
        TailCall(CP.Realtime.Room..ctor);

    B4:
        UnresolvedCall();
        TailCall(CP.Realtime.Room..ctor);
    }

    public void ChangeLobbyStatus(PlayerPropertyConst.LobbyStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.RoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        TailCall(CP.Realtime.Room.RegisterMessageReceiver);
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
        return;
    }

    protected override void OnJoinRoomFailed(Room.JoinFailedCause cause)
    {
        return;
    }

    protected override void OnLeavePlayer(string userId)
    {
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

    private void OnMessageReceiveBallCollision(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B6;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnMessageReceiveChat(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B6;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnMessageReceivePeerAction(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        CP.TextUtility.StringToLong(/* … */);
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;

    B6:
        FriendUtility.RefreshFriend(/* … */);

    B7:
        return;
        goto B13;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        return;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMessageReceiveStamp(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    protected override void OnNetworkObjectDestroy(NetworkObject nobj)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    protected override void OnNetworkObjectInstantiated(NetworkObject nobj, GameObject go)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.RoomBase.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains);

    B4:
        UnresolvedCall();
    }

    protected override void OnRoomSyncComplete()
    {
        UnresolvedCall();
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void OnRoomSyncError()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        CP.Realtime.Room.OnSwitchMasterClient(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void PublishRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x8 != 0) goto B8;
        if (x8 == 0) goto B18;

    B8:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;
        // cmp w8, #3
        if (x22 == 0) goto B18;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        return;

    B18:
        UnresolvedCall();
    }

    public void SendBallCollision(Vector3 position, Vector3 velocity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x2 == 0) goto B4;
        TailCall(CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public void SendChat(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B9;
        TailCall(CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

    public void SendStamp(int stampId)
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    public void SendToActionPeer(string userId, PeerMessageData.MessageType messageType, bool reliable = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public UniTask<bool> StartVirtualLiveLobby()
    {
        // Async MoveNext: 932 bytes, 51 blocks, 15 conditional branches.
        // Async call: CP.Realtime.Room.SendPlayerProperty x1
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.Realtime.SyncProperty.AddSendData x2
        // Async call: CP.Realtime.SyncProperty.ClearSendData x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.SuperVirtualLive.RoomBase.ClearAvatarProperties x1
        // Async call: Sekai.VirtualLiveUtility.GetRoomSyncType x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public void UpdateAvatar(Player player, bool immediateSelf = false)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        if (w8 == 0) goto B7;
        if (x23 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x27 == 0) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x0 == 0) goto B48;
        if (x20 == 0) goto B48;
        if (x8 == 0) goto B48;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x26 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B22;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 != 0) goto B23;
        goto B48;

    B22:
        if (x23 == 0) goto B48;

    B23:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (w8 == 0) goto B28;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 != 0) goto B29;
        goto B48;

    B28:
        if (x23 == 0) goto B48;

    B29:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if (w8 == 0) goto B34;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 != 0) goto B35;
        goto B48;

    B34:
        if (x23 == 0) goto B48;

    B35:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        if (w8 == 0) goto B40;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 != 0) goto B41;
        goto B48;

    B40:
        if (x23 == 0) goto B48;

    B41:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B48;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B48;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B48;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B48;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B48;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    public void UpdateAvatar(bool immediateSelf = false)
    {
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.UpdateAvatar);
    }

    public void UpdateRoomBall(Vector3 position, Vector3 velocity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    public Action<string, Vector3, Vector3> get_OnCollisionBall()
    {
        return Result();
    }

    public Action<string, PlayerPropertyConst.LobbyStatus> get_OnPlayerChangeLobbyStatus()
    {
        return Result();
    }

    public Action<string, string, string, long> get_OnReceiveChat()
    {
        return Result();
    }

    public Action<string, int> get_OnReceiveStamp()
    {
        return Result();
    }

    public Action<Player> get_OnRefreshPrivateRoomView()
    {
        return Result();
    }

    public void set_OnCollisionBall(Action<string, Vector3, Vector3> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangeLobbyStatus(Action<string, PlayerPropertyConst.LobbyStatus> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveChat(Action<string, string, string, long> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveStamp(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRefreshPrivateRoomView(Action<Player> value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
