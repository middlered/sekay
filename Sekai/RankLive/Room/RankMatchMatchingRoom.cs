// Sekai.RankLive.Room.RankMatchMatchingRoom
namespace Sekai.RankLive.Room;

class RankMatchMatchingRoom
{
    public RankMatchMatchingRoom(IConnection<MatchMakeDefine.MessageId> matchMaker, IConnection<MatchingRoomStatusDefine.MessageId> roomHandler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<CP.Realtime.Room>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void CancelMoveOrScaleLoop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private bool CheckAllPlayerState(PlayerMatchingState target)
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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

    private bool CheckAllPlayerStep(PlayerStep playerStep, int playerCount = 2)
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

    B2:
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w21
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w19
        if (ArmCondition.EQ) goto B7;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B18;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;
        goto B18;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CheckAllPlayerStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B6;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        RankLive.Room.RankMatchMatchingRoom.CancelMoveOrScaleLoop(/* … */);

    B5:
        return;

    B6:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B9;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        return;

    B9:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B12;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        return;

    B12:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B15;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        return;

    B15:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        return;

    B19:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B23;
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        return;

    B23:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerState(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        RankLive.Room.RankMatchMatchingRoom.UpdateRoomStep(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public string GetUserName(string userId)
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

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        goto B24;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:

    B22:
        return Result();

    B23:

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HandleJoinRankMatchResponse(uint cmd, uint status, byte[] payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        if (w8 == 0) goto B17;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x22 == 0) goto B50;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B13:
        CallIndirect(x9);

    B14:
        // cmp w20, #1
        if (ArmCondition.NE) goto B16;
        CP.Realtime.Room.Leave(/* … */);

    B16:
        return;

    B17:
        // cmp w20, #1
        if (ArmCondition.NE) goto B20;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.Realtime.Room.set_RoomId(/* … */);
        // cmp w21, #0x9c4
        CP.Realtime.Room.SetupBasicData(/* … */);
        RankLive.Room.RankMatchMatchingRoom.SetupRoomSyncData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        // cmp w21, #0x9c4
        CallIndirect(x10);
        RankLive.Room.RankMatchMatchingRoom.OnJoinComplete(/* … */);
        return;

    B20:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B31;
        goto B32;

    B22:
        RankLive.Room.RankMatchMatchingRoom.LogError(/* … */);
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B44;
        goto B16;

    B29:
        CallIndirect(x8);
        if (x0 != 0) goto B13;
        goto B14;

    B31:

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B50;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B16;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B42:
        CallIndirect(x9);
        return;

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B44:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B46;
        goto B47;

    B46:

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);
        return;

    B50:
        UnresolvedCall();
    }

    private void HandleMoveOrScaleUpResponse(uint status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        RankLive.Room.RankMatchMatchingRoom.CancelMoveOrScaleLoop(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
        if (x20 == 0) goto B12;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B11;

    B9:
        return;

    B10:

    B11:
        TailJumpIndirect(x4);

    B12:
        UnresolvedCall();
    }

    private void HandlePushedRoomSyncData(byte[] packet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B27;
        goto B6;

    B4:
        CP.Realtime.Player.ImportSyncData(/* … */);
        CallIndirect(x9);

    B5:
        // cmp w21, w20
        if (ArmCondition.EQ) goto B27;

    B6:
        if (x22 == 0) goto B18;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B18;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B14:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B19;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        CP.Realtime.Room.GetPushedPlayer(/* … */);
        if (x0 != 0) goto B4;

    B18:
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B21:
        if (w8 == 0) goto B30;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;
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
        CP.Realtime.Room.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    public void JoinOrCreate(int myRankId, int scaleUpLimit, int scaleDownLimit, RankLivePlayerInfoPayload playerInfo, Func<bool> canceled)
    {
        UnresolvedCall();
        RankLive.Room.RankMatchMatchingRoom.SetupRoomProperties(/* … */);
        RankLive.Room.RankMatchMatchingRoom.SetupPlayerProperties(/* … */);
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        RankLive.Realtime.Utility.RankMatchRoomMatchmakerUtility.CreateJoinRankMatchRoomPayload(/* … */);
        RankLive.Room.RankMatchMatchingRoom.JoinRankMatchRoom(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void JoinRankMatchRoom(in JoinRankMatchRoomPayload joinRankMatchRoomPayload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        return;

    B12:
        UnresolvedCall();
    }

    private void Log(string message)
    {
        return;
    }

    private void LogError(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogError);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        goto B5;
    }

    private UniTaskVoid MoveOrScaleUpLoopAsync(CancellationToken ctx)
    {
        // Async MoveNext: 1840 bytes, 107 blocks, 48 conditional branches.
        // Async call: CP.Realtime.Room.SendPlayerProperty x1
        // Async call: CP.Realtime.Room.get_MyPlayer x2
        // Async call: CP.Realtime.SyncProperty.AddSendData x1
        // Async call: CP.Realtime.SyncProperty.ClearSendData x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Diarkis.Udp.CatchOnReconnect x1
        // Async call: Sekai.ClientConfig.RankMatch.get_MoveOrScaleUpDurationInSec x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnEnterPlayer(string userId)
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

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        CP.Realtime.Room.OnEnterPlayer(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B6;
        goto B7;

    B6:
        if (x19 == 0) goto B28;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B28;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B15:
        CallIndirect(x9);

    B16:
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #2
        if (ArmCondition.NE) goto B19;
        RankLive.Room.RankMatchMatchingRoom.CancelMoveOrScaleLoop(/* … */);

    B19:
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        if (x0 == 0) goto B28;
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B25:
        return;

    B26:
        CallIndirect(x8);
        if (x0 != 0) goto B15;
        goto B16;

    B28:
        UnresolvedCall();
    }

    private void OnJoinComplete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B14;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B10:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);

    B14:
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        if (x0 == 0) goto B16;

    B16:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B22;

    B18:
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        if (x0 == 0) goto B21;
        if (x19 != 0) goto B22;
        goto B27;

    B21:
        if (x19 == 0) goto B27;

    B22:
        UnresolvedCall();
        RankLive.Room.RankMatchMatchingRoom.CancelMoveOrScaleLoop(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnLeavePlayer(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnLeavePlayer(/* … */);
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B13;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B13;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);

    B13:
        RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnLeaveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnLeaveRoom(/* … */);
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B14;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B10:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);

    B14:
        RankLive.Room.RankMatchMatchingRoom.CancelMoveOrScaleLoop(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnLeaveRoomFailed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnLeaveRoomFailed(/* … */);
        if (x20 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;

    B8:
        return;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B8;

    B10:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);
        return;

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B11;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnOtherPlayerPropertyChanged(Player other, HashSet<string> changeProps)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B53;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B16;
        if (x20 == 0) goto B53;
        if (x0 == 0) goto B53;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B53;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B14:
        CallIndirect(x9);

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);

    B16:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B20;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B53;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B20:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B33;
        if (x20 == 0) goto B53;
        if (x0 == 0) goto B53;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B53;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B31:
        CallIndirect(x9);

    B32:
        System.String.Format(/* … */);

    B33:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B46;
        if (x20 == 0) goto B53;
        if (x0 == 0) goto B53;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B53;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B45;

    B44:
        CallIndirect(x9);

    B45:
        UnresolvedCall();
        System.String.Format(/* … */);

    B46:
        return;

    B47:
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B15;

    B49:
        CallIndirect(x8);
        if (x0 != 0) goto B31;
        goto B32;

    B51:
        CallIndirect(x8);
        if (x0 != 0) goto B44;
        goto B45;

    B53:
        UnresolvedCall();
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B12;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        RankLive.Room.RankMatchMatchingRoom.OnMyPlayerPropertyChanged(/* … */);
        goto B7;

    B6:
        RankLive.Room.RankMatchMatchingRoom.OnOtherPlayerPropertyChanged(/* … */);

    B7:
        if (x20 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B11;

    B10:
        TailCall(Sekai.RankLive.Room.RankMatchMatchingRoom.CheckAllPlayerStep);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        CP.Realtime.Room.OnPush(/* … */);
        // cmp w22, #2
        if (ArmCondition.NE) goto B3;
        // cmp w8, #0x9c4
        if (ArmCondition.NE) goto B3;
        RankLive.Room.RankMatchMatchingRoom.HandlePushedRoomSyncData(/* … */);

    B3:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogError);

    B10:
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnReceiveStampHandler(ref MessagePacketData packetData)
    {
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        CP.Realtime.Room.OnResponse(/* … */);
        // cmp w23, #2
        if (ArmCondition.NE) goto B5;
        // cmp w8, #0x9c4
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.RankLive.Room.RankMatchMatchingRoom.HandleJoinRankMatchResponse);

    B3:
        // cmp w22, #0x9e2
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.RankLive.Room.RankMatchMatchingRoom.HandleMoveOrScaleUpResponse);

    B5:
        return;
    }

    private void OnResponseMoveOrScale(bool success)
    {
        TailCall(Sekai.RankLive.Room.RankMatchMatchingRoom.UpdateMyMatchingState);
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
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
        CP.Realtime.Room.OnRoomPropertyChanged(/* … */);
        if (x20 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B56;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = RankLive.Room.RankMatchMatchingRoom.OpponentPlayer;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B9;

    B8:

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B56;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B24;

    B23:
        CallIndirect(x9);

    B24:
        // cmp w24, #2
        if (ArmCondition.NE) goto B26;
        RankLive.Room.RankMatchMatchingRoom.CancelMoveOrScaleLoop(/* … */);

    B26:
        UnresolvedCall();
        System.String.Format(/* … */);

    B27:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B56;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x22 == 0) goto B56;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B38;

    B37:
        CallIndirect(x9);

    B38:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B56;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B49;

    B48:
        CallIndirect(x9);

    B49:
        return;

    B50:
        CallIndirect(x8);
        if (x0 != 0) goto B23;
        goto B24;

    B52:
        CallIndirect(x8);
        if (x0 != 0) goto B37;
        goto B38;

    B54:
        CallIndirect(x8);
        if (x0 != 0) goto B48;
        goto B49;

    B56:
        UnresolvedCall();
    }

    public void SendAssetDownloadProgress(float progress, bool reliable)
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

    public void SendDecideMusicDifficultyRequest(int musicDifficulty, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SendLiveId(string liveId, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B7:
        TailCall(Sekai.RankLive.Room.RankMatchMatchingRoom.LogError);

    B8:
        UnresolvedCall();
    }

    private void SendMoveOrScaleUpRequest(byte[] packet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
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
        TailJumpIndirect(x5);

    B10:
        UnresolvedCall();
    }

    public void SendMyLiveScore(IngameResultJson result, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B7:
        UnresolvedCall();
    }

    public void SendStamp(int stampId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(CP.Realtime.Room.SendMessage);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    private void SetupMoveOrScaleHandle(Action<bool> action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Diarkis.Udp.CatchOnReconnect);
    }

    private void SetupPlayerProperties(RankLivePlayerInfoPayload playerInfo)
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

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        RankLive.Realtime.Utility.RankMatchRoomMatchmakerUtility.CreateBasicInfo(/* … */);
        if (x21 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupRoomProperties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B8;
        TailCall(CP.Realtime.SyncProperty.AddSendData);

    B8:
        UnresolvedCall();
    }

    private bool SetupRoomSyncData(ref JoinForRankMatchResponse data, Room.SyncReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        CP.Realtime.Room.SetupMasterClient(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        CP.Realtime.Room.SetupPlayerProperty(/* … */);
        CP.Realtime.Room.RestoreRoomSyncPlayer(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    private void SetupSendProperties(RankLivePlayerInfoPayload playerInfo)
    {
        RankLive.Room.RankMatchMatchingRoom.SetupRoomProperties(/* … */);
        RankLive.Room.RankMatchMatchingRoom.SetupPlayerProperties(/* … */);
        return;
    }

    public override void TakeOver(Room source, MonoBehaviour coroutineExecutor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.Room.TakeOver(/* … */);
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Unresolved);
    }

    public void UpdateMyMatchingState(PlayerMatchingState newState)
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

    public void UpdatePlayerStep(PlayerStep newPlayerStep, bool isReliable)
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

    private void UpdateRoomStep(RoomStep roomStep)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        System.String.Format(/* … */);

    B7:
        return;

    B8:
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public Action<string, int> get_OnReceiveStamp()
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

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public string get_OpponentUserId()
    {
        return Result();
    }

    public void set_OnReceiveStamp(Action<string, int> value)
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
