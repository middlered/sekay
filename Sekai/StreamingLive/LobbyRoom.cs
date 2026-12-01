// Sekai.StreamingLive.LobbyRoom
namespace Sekai.StreamingLive;

class LobbyRoom
{
    public LobbyRoom()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase..ctor);
    }

    private RoomCreateOption CreateLiveRoomOption()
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

    public override void Initialize()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.Initialize);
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

    public void MoveLobbyToLive(bool usedLiveTicket, Action<MoveRoomResult> onFinish)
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
        if (w8 == 0) goto B7;
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B5:
        if (x20 == 0) goto B36;
        goto B41;

    B7:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B11:
        UnresolvedCall();
        goto B29;

    B12:
        SuperVirtualLive.ConnectionStorageCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        if (x22 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (w9 == 0) goto B42;
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B5;
        goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B28:
        if (w8 == 0) goto B11;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        if (x20 == 0) goto B36;

    B41:
        CallIndirect(x8);
        goto B36;

    B42:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B5;

    B20:
        SuperVirtualLive.RoomBase.SetupPropertiesForMove(/* … */);
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MultiplayCore.CreateMatchingId(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B37;
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.RoomBase.SendCustomMove(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        SuperVirtualLive.RoomBase.OnPush(/* … */);
        // cmp w8, #0x15
        if (ArmCondition.HI) goto B9;
        // tst w8, w9
        if (ArmCondition.EQ) goto B9;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B23;

    B11:
        UnresolvedCall();
        goto B23;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        SuperVirtualLive.RoomBase.OnResponse(/* … */);
        // cmp w8, #0xdb1
        if (ArmCondition.NE) goto B8;
        // cmp w21, #0x15
        if (ArmCondition.EQ) goto B5;
        // cmp w21, #1
        if (ArmCondition.NE) goto B11;

    B5:
        if (x19 == 0) goto B15;
        // cmp w21, #1
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B13;

    B8:
        // cmp w22, w8
        if (ArmCondition.NE) goto B13;
        // cmp w21, #1
        if (ArmCondition.NE) goto B14;
        TailJumpIndirect(x4);

    B11:
        if (x8 == 0) goto B13;
        CallIndirect(x9);

    B13:
        return;

    B14:
        CP.Realtime.Room.Reset(/* … */);
        TailCall(CP.Realtime.Room.ExecuteOnRoomSyncErrorHandler);

    B15:
        UnresolvedCall();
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
        // cmp w8, w9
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

}
