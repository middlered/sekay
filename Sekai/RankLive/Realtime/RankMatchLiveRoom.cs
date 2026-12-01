// Sekai.RankLive.Realtime.RankMatchLiveRoom
namespace Sekai.RankLive.Realtime;

class RankMatchLiveRoom
{
    public RankMatchLiveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<CP.Realtime.Room>(/* … */);
        return Result();
    }

    private void CheckAllPlayerStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        RankLive.Realtime.RankMatchLiveRoom.IsAllPlayerStep(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        if (ArmCondition.EQ) goto B18;
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B18:
        return;

    B15:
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
        CP.Realtime.Room.Initialize(/* … */);
        RankLive.Realtime.RankMatchLiveRoom.SetupRoomPropertyKeyMap(/* … */);
        RankLive.Realtime.RankMatchLiveRoom.SetupPlayerPropertyKeyMap(/* … */);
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

    public void InjectResponseHandler(IResponse<LiveRoomStatusDefine.MessageId> roomResponse, IResponse<LiveMatchMakeDefine.MessageId> matchMaker)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool IsAllPlayerStep(PlayerStep target)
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
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B26;
        goto B15;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnLeavePlayer(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        CP.Realtime.Room.OnLeavePlayer(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B22;

    B10:
        CallIndirect(x9);

    B22:
        RankLive.Realtime.RankMatchLiveRoom.CheckAllPlayerStep(/* … */);
        return;

    B12:
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B22;

    B14:
        UnresolvedCall();
    }

    private void OnMyPlayerPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B20;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnOtherPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        return;
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B10;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        RankLive.Realtime.RankMatchLiveRoom.OnMyPlayerPropertyChanged(/* … */);

    B6:
        if (x20 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        TailCall(Sekai.RankLive.Realtime.RankMatchLiveRoom.CheckAllPlayerStep);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnReceivePlayerStatus(ref MessagePacketData packet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnReceiveShareLiveScore(ref MessagePacketData packet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        RankLive.Realtime.RankMatchLiveRoom.OnReceiveShareOtherPlayerLiveScore(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnReceiveShareLiveScoreByRUdp(ref MessagePacketData packet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        RankLive.Realtime.RankMatchLiveRoom.OnReceiveShareOtherPlayerLiveScore(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnReceiveShareOtherPlayerLiveScore(in RankLiveScoreInfo packet, string userId, bool isReliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B10;

    B9:
        CallIndirect(x9);

    B10:
        return;

    B11:
        CallIndirect(x8);
        if (x0 != 0) goto B9;
        goto B10;

    B13:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnRoomPropertyChanged(/* … */);
        if (x20 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask OnUpdateRoomStep(RoomStep newRoomStep)
    {
        // Async MoveNext: 1916 bytes, 106 blocks, 39 conditional branches.
        // Async call: CP.Realtime.ServerTimestamp.get_CurrentTime x1
        // Async call: CP.Realtime.ServerTimestamp.get_IsValid x1
        // Async call: CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ClientConfig.Live.get_InvalidateOnlineLiveDelayTimeMs x1
        // Async call: Sekai.RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x3
        // Async call: System.Int64.ToString x3
        // Generated implementations: 2, 1928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Sekai.RankLive.Interface.ILiveScoreSendable.Send(in RankLiveScoreInfo rankLiveScoreInfo, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w19 == 0) goto B10;
        goto B5;

    B10:

    B5:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Send(in RankLiveScoreInfo rankLiveScoreInfo, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w19 == 0) goto B10;
        goto B5;

    B10:

    B5:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendAssetDownloadProgress(float progress, bool reliable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(CP.LogUtility.LogError);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    public void SendMyLiveScore(IngameResultJson result, bool reliable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(CP.LogUtility.LogError);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    private void SetupPlayerPropertyKeyMap()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private void SetupRoomPropertyKeyMap()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public override void TakeOver(Room source, MonoBehaviour coroutineExecutor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.Realtime.Room.TakeOver(/* … */);
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        TailCall(Unresolved);
    }

    private UniTask UpdateDiarkisTimeStampAsync()
    {
        // Async MoveNext: 1120 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.Realtime.Room.RequestTimestamp x2
        // Async call: CP.Realtime.ServerTimestamp.get_IsValid x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.ClientConfig.Diarkis.get_RequestTimeStampCount x1
        // Async call: Sekai.ClientConfig.Diarkis.get_WaitFrameCountPerTimeStampRequest x1
        // Generated implementations: 2, 1132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdatePlayerStep(PlayerStep newPlayerStep, bool reliable)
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
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B7:
        UnresolvedCall();
    }

    private UniTask UpdateRoomStep(RoomStep roomStep, CancellationToken ctx)
    {
        // Async MoveNext: 1468 bytes, 96 blocks, 37 conditional branches.
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.Realtime.ServerTimestamp.get_CurrentTime x1
        // Async call: CP.Realtime.ServerTimestamp.get_IsValid x1
        // Async call: CP.Realtime.SyncProperty.AddSendData x2
        // Async call: CP.Realtime.SyncProperty.ClearSendData x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1480 bytes total.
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

    public Action<RankLiveScoreInfo, string, bool> get_OnReceiveRankLiveScoreInfo()
    {
        return Result();
    }

    public Action<ResponseStatus, Response<LivePlayerStatusDefine.MessageId>> get_OnUpdatePlayerStepOnLive()
    {
        return Result();
    }

    public Action<ResponseStatus, Response<MatchingPlayerStatusDefine.MessageId>> get_OnUpdatePlayerStepOnMatching()
    {
        return Result();
    }

    public Player get_OpponentPlayer()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B10;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B9;

    B6:
        if (x0 == 0) goto B10;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B10;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B9:

    B10:
        return Result();
    }

    public string get_OpponentUserId()
    {
        return Result();
    }

    public void set_OnReceiveRankLiveScoreInfo(Action<RankLiveScoreInfo, string, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdatePlayerStepOnLive(Action<ResponseStatus, Response<LivePlayerStatusDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdatePlayerStepOnMatching(Action<ResponseStatus, Response<MatchingPlayerStatusDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

    private void set_OpponentUserId(string value)
    {
        TailCall(Unresolved);
    }

}
