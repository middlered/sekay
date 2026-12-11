// Sekai.CheerfulCarnival.MatchingRoom
namespace Sekai.CheerfulCarnival;

class MatchingRoom
{
    public MatchingRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.CarnivalRoomBase..ctor);
    }

    private static void AddLeftCount(Dictionary<string, int> counts, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void AddMatchmakeCondition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MultiLive.MultiLiveRoomBase.GetMasterMultiLiveLobby(/* … */);
        if (x0 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        goto B7;

    B5:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);

    B7:
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void AttachCancellationToken(CancellationToken cancellationToken)
    {
        TailCall(Unresolved);
    }

    public void CancelPartyReady()
    {
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #3
        if (ArmCondition.GT) goto B2;
        TailCall(Sekai.CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus);

    B2:
        return;
    }

    public void CancelReadyFinal()
    {
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        // cmp w0, #2
        if (ArmCondition.GT) goto B29;
        TailCall(Sekai.CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus);

    B29:
        return;
    }

    private void CheckAllReadyFinal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B57;
        CheerfulCarnival.CarnivalRoomBase.CheckAllPlayerStatus(/* … */);
        if (w0 == 0) goto B57;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B57:
        return;

    B16:
        UnresolvedCall();
    }

    private void CheckAllReadyVersusMatching()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        CheerfulCarnival.CarnivalRoomBase.CheckAllPlayerStatus(/* … */);
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B34;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B34:
        return;

    B14:
        UnresolvedCall();
    }

    private void CheckAllResultReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        if (ArmCondition.NE) goto B34;
        CheerfulCarnival.CarnivalRoomBase.CheckAllPlayerStatus(/* … */);
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B34:
        return;

    B14:
        UnresolvedCall();
    }

    private void CheckLoadCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B8;
        // cmp w20, w8
        if (ArmCondition.GE) goto B28;

    B7:
        return;

    B8:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;

    B28:
        CheerfulCarnival.CarnivalRoomBase.CheckAllPlayerStatus(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        return;

    B18:
        UnresolvedCall();
    }

    private void CheckPartyFixed()
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B163;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B163:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B95;
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        if (x0 == 0) goto B95;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B9;
        // cmp w21, w8
        if (ArmCondition.GE) goto B164;
        goto B92;

    B9:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B92;

    B164:
        CheerfulCarnival.CarnivalRoomBase.CheckAllPlayerStatus(/* … */);
        if (w0 == 0) goto B92;
        if (x0 == 0) goto B95;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        MultiLive.MultiLiveRoomBase.Close(/* … */);
        if (x0 == 0) goto B95;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CheerfulCarnival.PartyNameLotteryResult.IsValidName;
        if ((w0 & (1UL << 0)) != 0) goto B24;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        EventUtility.CollectTargetPartyNamesOf(/* … */);
        if (x0 == 0) goto B19;
        goto B23;

    B19:
        EventUtility.TryGetCheerfulCarnivalOwnDefaulTeamNameInSession(/* … */);
        if (w0 == 0) goto B21;
        goto B22;

    B21:

    B22:

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B95;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 == 0) goto B129;
        if (x23 == 0) goto B130;

    B127:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B133;
        goto B95;

    B129:
        UnresolvedCall();
        if (x23 != 0) goto B127;

    B130:
        if (w10 != 0) goto B132;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B95;

    B133:
        if (x9 == 0) goto B134;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B138;
        if (ArmCondition.NE) goto B34;

    B134:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B139;

    B135:

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B137;
        if (x23 == 0) goto B99;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        if (x0 == 0) goto B97;
        MultiLive.MultiLiveRoomBase.UserIdToLong(/* … */);
        if (x21 == 0) goto B98;
        // cmp w25, w8
        if (ArmCondition.HS) goto B96;
        if (x23 != 0) goto B40;

    B58:
        UnresolvedCall();
        goto B100;

    B137:
        if (x24 == 0) goto B67;

    B60:
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B138:
        CallIndirect(x9);
        if (x0 != 0) goto B135;

    B139:
        goto B58;

    B65:

    B66:
        CallIndirect(x8);

    B67:
        if (x23 != 0) goto B103;
        // cmp w26, #0xa
        if (ArmCondition.EQ) goto B70;
        if (w26 != 0) goto B92;

    B70:
        // cmp w25, #4
        if (ArmCondition.GT) goto B78;
        if (x21 == 0) goto B95;
        // cmp x9, x10
        // cmp x12, #0x14
        // ccmp w9, w12, #0, hs
        if (ArmCondition.LO) goto B142;

    B74:
        if (ArmCondition.NE) goto B74;

    B142:

    B143:
        // cmp w9, w8
        if (ArmCondition.HS) goto B101;
        // cmp w9, #5
        if (ArmCondition.NE) goto B143;

    B78:
        if (x8 == 0) goto B95;
        if (w9 == 0) goto B83;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B95;
        MultiLive.MultiLiveRoomBase.UserIdToLong(/* … */);
        if (x8 == 0) goto B95;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PostUserPartyAPI>(/* … */);
        goto B147;

    B83:
        if (w9 != 0) goto B85;
        if (w8 == 0) goto B93;

    B85:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B95;
        MultiLive.MultiLiveRoomBase.UserIdToLong(/* … */);
        if (x8 == 0) goto B95;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PostUserPartyAPI>(/* … */);

    B147:
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B95;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B95;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B95;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B92:
        return;

    B93:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B95;
        MultiLive.MultiLiveRoomBase.UserIdToLong(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PostUserPartyAPI>(/* … */);
        goto B147;

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        goto B100;

    B97:
        UnresolvedCall();
        goto B100;

    B98:
        UnresolvedCall();
        goto B100;

    B99:
        UnresolvedCall();

    B100:

    B101:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        goto B109;
        goto B108;
        goto B109;
        goto B109;
        goto B108;

    B108:
        goto B110;

    B109:

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B60;
        goto B67;

    B114:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CheckVersusFixed()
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

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w9 == 0) goto B31;
        // cmp w0, w8
        if (ArmCondition.GE) goto B46;

    B8:
        return;

    B31:
        UnresolvedCall();
        // cmp w0, w8
        if (ArmCondition.LT) goto B8;

    B46:
        CheerfulCarnival.CarnivalRoomBase.CheckAllPlayerStatus(/* … */);
        if (w0 == 0) goto B8;
        // cmp w21, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PostUserLiveRequest>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B24;
        MultiLive.MultiLiveRoomBase.UserIdToLong(/* … */);
        if (x21 == 0) goto B24;
        // cmp w8, #1
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PostUserLiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B24;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public override void ClearEvents()
    {
        CheerfulCarnival.CarnivalRoomBase.ClearEvents(/* … */);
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
        TailCall(Unresolved);
    }

    private static bool ConsumeLeftCount(Dictionary<string, int> counts, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (ArmCondition.LE) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B7;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator CountDownMoveTimeout()
    {
        // Generated implementations: 6, 896 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator CountDownVersusFixTimeout()
    {
        // Generated implementations: 6, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void Create(Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private RoomCreateOption CreatePartyRoomOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void CreatePartyRoomProperty()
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
        MultiLive.MultiLiveRoomBase.CreateCommonRoomProperty(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private bool CreatePlayerPropaties(PlayerPropertyConstCommon.JoinRoute joinRoute)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetUserBoostReceived(/* … */);
        if (x0 == 0) goto B13;
        MultiLive.MultiLiveRoomBase.CreateCommonPlayerProperty(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        goto B34;

    B12:
        UnresolvedCall();
        goto B34;

    B13:
        UnresolvedCall();
        goto B34;

    B14:
        UnresolvedCall();
        goto B34;

    B15:
        UnresolvedCall();
        goto B34;

    B16:
        UnresolvedCall();
        goto B34;

    B17:
        UnresolvedCall();
        goto B34;

    B18:
        UnresolvedCall();
        goto B34;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreatePrivateRoom(string roomId, Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit)
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.UnLockJoin);
    }

    protected override byte[] CreateSearchJoinData(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, SearchMatchmakeConditionPayload searchCondition, bool isCreate, RoomProperty roomProp, PlayerProperty playerProp)
    {
        // Generated implementations: 1, 108 bytes total.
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
        UnresolvedCall();
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B23;
        if (x1 == 0) goto B12;

    B22:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B16;
        goto B20;

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B22;

    B12:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;

    B16:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B20;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B20;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        MasterMultiLiveLobby.ConvertMultiLiveMatchingModeTypeToMultiLiveModeType(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    protected override byte[] CreateSearchRandomJoinData(SearchMatchmakeConditionPayload searchCondition, RoomProperty roomProp, PlayerProperty playerProp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B12;

    B11:

    B12:
        if (x21 == 0) goto B16;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        MasterMultiLiveLobby.ConvertMultiLiveMatchingModeTypeToMultiLiveModeType(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private void CreateVersusPlayerProperty()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty);
    }

    private RoomCreateOption CreateVersusRoomOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void CreateVersusRoomProperty()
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

    B2:
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void ExecuteLiveResultAPI(Action onSuccessed)
    {
        // Generated implementations: 1, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B68;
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

    B68:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B23;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        System.Int64.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        UnresolvedCall();
        goto B7;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        System.Int64.TryParse(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B16;

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x21 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        CheerfulCarnival.CarnivalRoomBase.GetLiveId(/* … */);
        if (x24 == 0) goto B37;
        if (x8 == 0) goto B37;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PutUserLiveResultAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B37;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecuteMasterTakeover()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B32;
        if (w0 != 0) goto B37;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B20;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w0, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.StartMatchingBackgroundProcess);

    B32:
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        // cmp w0, #6
        if (ArmCondition.NE) goto B37;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.CheckAllResultReady);

    B18:
        if (x8 == 0) goto B37;
        TailJumpIndirect(x2);

    B20:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B25;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B37;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.RestartMatchingRoom);

    B37:
        return;

    B25:
        UnresolvedCall();
    }

    private IEnumerator ExecuteRoomAliveWatch()
    {
        // Generated implementations: 6, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private APIErrorHandleActionAssign FinishLiveAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B9;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.LiveFinishAlreadyEndErrorHandler);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public override void ForceMove(string roomId, bool ownerIsUpdateRoomProperty, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B25;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B13:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        TailCall(CP.Realtime.Room.ExecuteOnAnnounceMoveRoomHandler);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        goto B16;

    B24:

    B25:
        CallIndirect(x8);
        return;

    B26:
        UnresolvedCall();
    }

    private int GenerateVersusMusicId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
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

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B25;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B46;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B11:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        MusicUtility.IsValidRandomPickMusic(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x19 == 0) goto B38;
        UnresolvedCall();
        goto B6;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x19 == 0) goto B25;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        return Result();

    B38:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetParyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public override string GetRandomSeed()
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

    public bool GetReadyFinal(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #9
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool GetReadyFinal(string userId)
    {
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #9

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public int GetResultReadyCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B57;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B57;

    B10:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #0xe
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B58:
        return Result();

    B16:
        UnresolvedCall();
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B58;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        CheerfulCarnival.CarnivalRoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        MultiLive.MultiLiveRoomBase.AllocatePartyMemberEntities(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.realtimeSinceStartup;
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void InvokeMoveFailed(Room.JoinFailedCause cause)
    {
        // cmp w1, #3
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B4;

    B2:
        TailJumpIndirect(x2);

    B3:
        if (x8 != 0) goto B2;

    B4:
        return;
    }

    public bool IsPartyReady(Player player)
    {
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #3
        return Result();
    }

    public bool IsReadyFinal(Player player)
    {
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #8
        return Result();
    }

    private bool IsReceivedDissolutionMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B10;
        if (w0 != 0) goto B21;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        return Result();

    B10:
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        return Result();

    B21:
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool IsRoomAliveWatchTargetPhase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #5
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B12;
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B24;

    B20:
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B25;
        if (w0 != 0) goto B23;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w8, #3
        return Result();

    B23:
        return Result();

    B12:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B20;

    B24:
        return Result();

    B25:
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        // cmp w0, #4
        return Result();
    }

    public override void Join(string roomId, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B15;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        if (x0 == 0) goto B18;
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B17;

    B15:
        TailCall(CP.Realtime.Room.ExecuteOnJoinRoomFailedHandler);

    B16:

    B17:
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void JoinComplete()
    {
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (w8 == 0) goto B8;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailJumpIndirect(x2);

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B3;

    B9:
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B11;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        MultiLive.MultiLiveRoomBase.SendLobbyIdAndTotalPowerLimit(/* … */);

    B11:
        if (x8 == 0) goto B73;
        CallIndirect(x9);

    B73:
        MultiLive.MultiLiveRoomBase.SetupMasterLobbyFromRoom(/* … */);
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        if (w0 != 0) goto B74;
        UnresolvedCall();

    B74:
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.HI) goto B76;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B32;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B32;
        if (x20 == 0) goto B32;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B76;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.RestartMatchingRoom);

    B76:
        return;

    B32:
        UnresolvedCall();
    }

    private void JoinFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void JoinOrCreatePublicPartyRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        CheerfulCarnival.MatchingRoom.SetupMatchmakeConditions(/* … */);
        if (x8 == 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        CallConstructor<CP.Realtime.SearchMatchmakeConditionPayload>(/* … */);
        goto B10;

    B9:
        CallConstructor<CP.Realtime.SearchMatchmakeConditionPayload>(/* … */);

    B10:
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public void JoinPrivateRoom(string roomId)
    {
        TailJumpIndirect(x4);
    }

    protected override void JoinRandomCustom(byte[] message, Room.RoomSyncType syncType, long waitTime = 300)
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

    protected void JoinedVersusRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B9:
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        goto B14;

    B22:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign LiveFinishAlreadyEndErrorHandler()
    {
        // Generated implementations: 2, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<GetSuiteUserAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign LiveResultAlreadyEndErrorHandler()
    {
        // Generated implementations: 3, 444 bytes total.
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
        MultiLive.MultiLiveRoomBase.UpdateMyPlayerBasicInfo(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public void MatchingLanded()
    {
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #0xf
        if (ArmCondition.NE) goto B22;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        CheerfulCarnival.MatchingRoom.RestartMatchingRoom(/* … */);

    B22:
        TailCall(Sekai.CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus);

    B7:
        UnresolvedCall();
    }

    public void MatchingLandedRestart()
    {
        CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.RestartMatchingRoom);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void MatchingMove(byte[] message, Room.RoomSyncType syncType, bool timeoutRetry = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        return;

    B10:
        UnresolvedCall();
    }

    public void MatchingMoveOrScaleUp(CheerfulLiveScaleUpOrJoinPayload data, Room.RoomSyncType syncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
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
        CallIndirect(x8);
        return;

    B10:
        UnresolvedCall();
    }

    public void MatchingVersusRoom(bool isCreate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CheerfulCarnival.MatchingRoom.CreateVersusRoomOption(/* … */);
        CheerfulCarnival.MatchingRoom.CreateVersusRoomProperty(/* … */);
        CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MultiplayCore.CreateMatchingId(/* … */);
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetPartyTotalPower(/* … */);
        if (x22 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetPartyTotalPower(/* … */);
        if (x22 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        CallConstructor<CP.Realtime.SearchMatchmakeConditionPayload>(/* … */);
        if (w20 == 0) goto B20;
        CP.Realtime.Room.MatchingMoveOrCreate(/* … */);
        goto B58;

    B20:
        CP.Realtime.Room.MatchingMove(/* … */);

    B58:
        return;

    B22:
        UnresolvedCall();
    }

    protected override void MonitoringPlayerJoinedCount()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.CheckPartyFixed);
    }

    private void Move(string roomId, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        TailCall(CP.Realtime.Room.MoveRoomCore);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        TailCall(CP.Realtime.Room.ExecuteOnAnnounceMoveRoomHandler);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    public void MoveRecreateRoom(string targetRoomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailJumpIndirect(x5);

    B12:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected void MoveVersusRoom(string roomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        // cmp w8, #5
        if (ArmCondition.NE) goto B4;
        CheerfulCarnival.MatchingRoom.JoinedVersusRoom(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.Move);

    B4:
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    protected void OnAPIErrorExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (w8 == 0) goto B52;

    B48:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B14;
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.InvokeDisconnectError);

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;

    B53:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnAnnounceMoveRoom(string userId, string roomId)
    {
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B61;
        if (w0 != 0) goto B63;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B63;
        // cmp w8, #5
        if (ArmCondition.NE) goto B63;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;
        goto B63;

    B61:
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        if (w0 != 0) goto B63;
        // cmp w8, #5
        if (ArmCondition.NE) goto B63;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B63;

    B62:
        CheerfulCarnival.MatchingRoom.MoveVersusRoom(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.StartMoveTimeoutCount);

    B63:
        return;
    }

    protected override void OnAnnounceRecreateRoom(string userId, string roomId)
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.MoveRecreateRoom);
    }

    protected override void OnCreateRoom()
    {
        CP.Realtime.Room.OnCreateRoom(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.JoinComplete);
    }

    protected override void OnCreateRoomFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnEmptyRoomCreated(string roomId)
    {
        CP.Realtime.Room.OnEmptyRoomCreated(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    protected override void OnEnterPlayer(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B161;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B161:
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (x0 == 0) goto B164;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B164:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x20 == 0) goto B167;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B167:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (x0 == 0) goto B171;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B171:
        // cmp w8, #2
        if (ArmCondition.LS) goto B49;
        UnresolvedCall();
        if (w8 != 0) goto B174;
        UnresolvedCall();

    B174:
        CP.LogUtility.WriteLog(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B48;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B185;
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        if (w21 != 0) goto B153;
        // cmp w8, #5
        if (ArmCondition.NE) goto B153;
        if (x0 == 0) goto B48;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w9 == 0) goto B178;
        // cmp w0, w8
        if (ArmCondition.GT) goto B179;
        goto B153;

    B14:
        if (x0 == 0) goto B48;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B146;
        // cmp w22, w8
        if (ArmCondition.LT) goto B19;
        goto B153;

    B146:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.GE) goto B153;

    B19:
        if (x0 == 0) goto B48;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 != 0) goto B149;
        UnresolvedCall();

    B149:
        // cmp w22, w8
        if (ArmCondition.LE) goto B153;
        CheerfulCarnival.MatchingRoom.StartVersusFixTimeoutCount(/* … */);
        goto B153;

    B178:
        UnresolvedCall();
        // cmp w0, w8
        if (ArmCondition.LE) goto B153;

    B179:
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (x20 == 0) goto B48;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B29:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (w8 != 0) goto B182;
        UnresolvedCall();

    B182:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B184;
        goto B185;

    B153:
        if (x22 == 0) goto B154;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        CallIndirect(x8);

    B154:
        CP.Realtime.Room.GetPlayer(/* … */);
        // cmp w21, #1
        if (ArmCondition.HI) goto B45;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        if (w0 != 0) goto B45;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #6
        if (ArmCondition.NE) goto B45;
        CheerfulCarnival.MatchingRoom.CheckVersusFixed(/* … */);

    B45:
        if (x8 == 0) goto B185;

    B184:
        CallIndirect(x9);

    B185:
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishLiveIdAPI(APICore<PostUserLiveRequest, PostUserLiveResponce> param)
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
        if (x20 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CheerfulCarnival.MatchingRoom.GenerateVersusMusicId(/* … */);
        if (x21 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        MultiLive.MultiLiveRoomBase.CreateRandomSeed(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnFinishUserPartyAPI(PartyNameLotteryResult nameData, APICore<PostUserPartyRequest, PostUserPartyResponce> param)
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
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x22 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnJoinRandomRoomFailed(Room.JoinFailedCause cause)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnJoinRoom()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.JoinComplete);
    }

    protected override void OnJoinRoomFailed(Room.JoinFailedCause cause)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnLeavePlayer(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B87:
        UnresolvedCall();
        if (x0 == 0) goto B108;
        if (x0 == 0) goto B90;
        UnresolvedCall();
        if (x0 == 0) goto B107;

    B90:
        if (w8 == 0) goto B106;
        UnresolvedCall();
        if (x21 == 0) goto B93;
        UnresolvedCall();
        if (x0 == 0) goto B107;

    B93:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B106;
        UnresolvedCall();
        if (x0 == 0) goto B108;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (x0 == 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B107;

    B97:
        // cmp w8, #2
        if (ArmCondition.LS) goto B106;
        UnresolvedCall();
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B100;
        UnresolvedCall();
        if (x0 == 0) goto B107;

    B100:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B106;
        UnresolvedCall();
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        CP.LogUtility.WriteLog(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B77;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        CallIndirect(x8);

    B77:
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B80;
        if (w0 != 0) goto B21;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #6
        if (ArmCondition.HI) goto B19;
        // tst w8, w9
        if (ArmCondition.NE) goto B21;
        // tst w8, #0x30
        if (ArmCondition.NE) goto B18;
        goto B19;

    B80:
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        if (w0 == 0) goto B18;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B21;
        // cmp w0, #6
        if (ArmCondition.NE) goto B19;
        CheerfulCarnival.MatchingRoom.CheckAllResultReady(/* … */);
        goto B21;

    B18:
        CheerfulCarnival.MatchingRoom.StartMoveTimeoutCount(/* … */);
        goto B21;

    B19:
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        if (x8 == 0) goto B105;
        CallIndirect(x9);

    B105:
        return;

    B106:
        UnresolvedCall();

    B107:
        UnresolvedCall();
        UnresolvedCall();

    B108:
        UnresolvedCall();
    }

    private void OnLeaveRoomAnnounce(byte[] payload)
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
        // cmp w8, #5
        if (ArmCondition.NE) goto B27;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Equality(/* … */);
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (x24 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B6:
        if (w8 == 0) goto B30;
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B9:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B12:
        // cmp w8, #2
        if (ArmCondition.LS) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B15:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.WriteLog(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B27;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        CheerfulCarnival.MatchingRoom.ResetAnnouncedLeftStateIfRoomChanged(/* … */);
        CheerfulCarnival.MatchingRoom.ConsumeLeftCount(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CP.Realtime.Room.RemoveLeftMember(/* … */);

    B27:
        return;

    B28:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x19 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    protected override void OnMatchingMoveOrScaleUp(bool isMoved)
    {
        return;
    }

    protected override void OnMatchingMoveRoomFailed(Room.JoinFailedCause cause)
    {
        // cmp w1, #3
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B4;

    B2:
        TailJumpIndirect(x2);

    B3:
        if (x8 != 0) goto B2;

    B4:
        return;
    }

    protected override void OnMatchmakeConditionChanged(uint statusCode, bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #5
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B19;
        TailJumpIndirect(x2);

    B5:
        // cmp w21, #0x64
        if (ArmCondition.NE) goto B19;
        if ((w20 & (1UL << 0)) != 0) goto B19;
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B70;
        if (w0 != 0) goto B19;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B19:
        return;

    B70:
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        if (w0 != 0) goto B19;
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;

    B23:
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        return;

    B26:
        UnresolvedCall();
    }

    protected override void OnMemberLeaveInernal(byte[] msg)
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
        if (x20 == 0) goto B13;
        // cmp w8, #0x34
        if (ArmCondition.LE) goto B14;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        CheerfulCarnival.MatchingRoom.ResetAnnouncedLeftStateIfRoomChanged(/* … */);
        CheerfulCarnival.MatchingRoom.ConsumeLeftCount(/* … */);
        if (w0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B9:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.WriteLog);

    B13:
        UnresolvedCall();
        goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x21 == 0) goto B34;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B18:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.WriteLog(/* … */);
        return;

    B26:
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B33;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x22 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B33:
        CP.Realtime.Room.OnMemberLeaveInernal(/* … */);
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnMoveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B19;
        // cmp w8, #1
        if (ArmCondition.HI) goto B19;
        CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        CheerfulCarnival.MatchingRoom.StartVersusMatchingBackgroundProcess(/* … */);

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B18:
        CheerfulCarnival.MatchingRoom.StartMoveTimeoutCount(/* … */);

    B19:
        if (x8 == 0) goto B71;
        CallIndirect(x9);
        UnresolvedCall();

    B71:
        return;

    B22:
        UnresolvedCall();
    }

    protected override void OnMoveRoomFailed(Room.JoinFailedCause cause)
    {
        if (x8 == 0) goto B3;
        CallIndirect(x9);
        UnresolvedCall();
        return;

    B3:
        // cmp w1, #3
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B12;

    B11:
        TailJumpIndirect(x2);

    B4:
        if (x8 != 0) goto B11;

    B12:
        return;
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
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
        if (x21 == 0) goto B37;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B91;
        if (x19 == 0) goto B37;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B37;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B91;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);

    B91:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B31;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #7
        if (ArmCondition.GT) goto B96;
        // cmp w0, #3
        if (ArmCondition.GT) goto B99;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B53;
        // cmp w0, #3
        if (ArmCondition.NE) goto B31;
        if (x8 == 0) goto B31;
        if (x19 == 0) goto B37;
        CallIndirect(x9);
        goto B31;

    B96:
        // cmp w0, #0xa
        if (ArmCondition.GT) goto B101;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B55;
        // cmp w0, #9
        if (ArmCondition.NE) goto B31;
        if (x24 == 0) goto B28;
        if (x19 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        MultiLive.MultiLiveRoomBase.GetSelectedDifficulty(/* … */);
        CallIndirect(x8);

    B28:
        CheerfulCarnival.MatchingRoom.CheckAllReadyFinal(/* … */);
        goto B31;

    B99:
        // cmp w0, #4
        if (ArmCondition.EQ) goto B58;
        // cmp w0, #6
        if (ArmCondition.NE) goto B31;
        CheerfulCarnival.MatchingRoom.CheckVersusFixed(/* … */);
        goto B31;

    B101:
        // cmp w0, #0xb
        if (ArmCondition.EQ) goto B60;
        // cmp w0, #0xe
        if (ArmCondition.NE) goto B31;
        CheerfulCarnival.MatchingRoom.CheckAllResultReady(/* … */);
        goto B31;

    B53:
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B37;
        CallIndirect(x9);

    B11:
        CheerfulCarnival.MatchingRoom.CheckPartyFixed(/* … */);
        goto B31;

    B55:
        if (x24 == 0) goto B31;
        if (x19 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        MultiLive.MultiLiveRoomBase.GetSelectedDifficulty(/* … */);
        CallIndirect(x8);
        goto B31;

    B58:
        if (x8 == 0) goto B18;
        if (x19 == 0) goto B37;
        CallIndirect(x9);

    B18:
        CheerfulCarnival.MatchingRoom.CheckAllReadyVersusMatching(/* … */);
        goto B31;

    B60:
        CheerfulCarnival.MatchingRoom.CheckLoadCompleted(/* … */);

    B31:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B36;
        if (x20 == 0) goto B36;
        if (x19 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        _ = UnityEngine.Time.realtimeSinceStartup;
        CheerfulCarnival.CarnivalRoomBase.OnPush(/* … */);
        // cmp w21, #0xfd2
        if (ArmCondition.HI) goto B6;
        // cmp w21, #0xfa1
        if (ArmCondition.EQ) goto B103;
        // cmp w21, #0xfa2
        if (ArmCondition.EQ) goto B22;
        // cmp w21, #0xfd2
        if (ArmCondition.EQ) goto B15;
        goto B104;

    B6:
        // cmp w21, #0xfd3
        if (ArmCondition.EQ) goto B28;
        // cmp w21, #0xfe6
        if (ArmCondition.EQ) goto B15;
        // cmp w21, w8
        if (ArmCondition.NE) goto B104;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B104;

    B11:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        CheerfulCarnival.MatchingRoom.ReleaseCheerfulPrivateRoom(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B11;
        goto B104;

    B15:
        // cmp w8, #5
        if (ArmCondition.NE) goto B104;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B104;

    B18:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.ExecuteOnAnnounceMoveRoomHandler(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B18;
        goto B104;

    B22:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B104;

    B85:
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B89;
        CheerfulCarnival.MatchingRoom.OnLeaveRoomAnnounce(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B85;
        goto B104;

    B89:
        UnresolvedCall();
        goto B70;
        goto B91;

    B91:
        // cmp w8, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B108;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B109;
        UnresolvedCall();
        if (x27 == 0) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B99;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        CP.LogUtility.LogError(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B85;
        goto B104;

    B103:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B104;

    B24:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B24;
        goto B104;

    B28:
        // cmp w8, #5
        if (ArmCondition.NE) goto B104;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B104;

    B31:
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B105;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B31;

    B104:
        return;

    B35:
        UnresolvedCall();
        goto B70;

    B36:
        UnresolvedCall();
        goto B70;

    B37:
        UnresolvedCall();
        goto B70;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        UnresolvedCall();
        goto B70;

    B40:
        UnresolvedCall();
        goto B70;

    B41:
        UnresolvedCall();
        goto B70;

    B42:
        UnresolvedCall();
        goto B70;

    B105:
        UnresolvedCall();
        goto B70;

    B106:
        UnresolvedCall();
        UnresolvedCall();
        goto B70;

    B107:
        UnresolvedCall();
        goto B70;

    B108:
        UnresolvedCall();
        goto B70;

    B109:
        UnresolvedCall();
        goto B70;
        goto B129;
        goto B129;
        goto B129;
        goto B125;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B125:
        UnresolvedCall();
        goto B130;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B129:

    B130:
        // cmp w8, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        if (x20 == 0) goto B71;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        CP.LogUtility.LogError(/* … */);
        goto B104;

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:

    B71:
        UnresolvedCall();
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnReceiveMessage(ref MessagePacketData receiveData)
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        TailCall(CP.Realtime.Room.OnReceiveMessage);
    }

    protected override void OnRecreateRoom()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.JoinComplete);
    }

    protected override void OnRecreateRoomFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnRejoinRoomFailed()
    {
        CP.Realtime.Room.OnRejoinRoomFailed(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnResultAPIErrorExit()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        // Generated implementations: 1, 4 bytes total.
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

    B2:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B179;
        CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B40;
        if (w0 != 0) goto B179;
        if (x20 == 0) goto B73;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B73;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.GetCurrentTimestamp(/* … */);

    B15:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B73;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);

    B18:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B30;
        if (x23 == 0) goto B30;
        CheerfulCarnival.CarnivalRoomBase.GetTeamNameData(/* … */);
        CallIndirect(x8);

    B30:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B179;
        if (x0 == 0) goto B73;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B119;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B181;
        // cmp w8, #1
        if (ArmCondition.NE) goto B179;
        if (x8 == 0) goto B177;
        CallIndirect(x9);

    B177:
        CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (w8 != 0) goto B178;
        UnresolvedCall();

    B178:
        TimeUtility.GetCurrentTimestamp(/* … */);

    B179:
        return;

    B40:
        if (x20 == 0) goto B73;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B62;
        if (x0 == 0) goto B73;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #4
        if (ArmCondition.GT) goto B112;
        if (w8 == 0) goto B183;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B62;
        if (x8 != 0) goto B61;
        goto B62;

    B112:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B59;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B60;
        // cmp w8, #7
        if (ArmCondition.NE) goto B62;
        if (x8 != 0) goto B61;
        goto B62;

    B181:
        CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus(/* … */);
        if (x8 == 0) goto B51;
        CallIndirect(x9);

    B51:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B73;
        // cmp w8, #1
        if (ArmCondition.NE) goto B68;
        if (x0 == 0) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        CheerfulCarnival.MatchingRoom.MatchingVersusRoom(/* … */);
        goto B185;

    B119:
        if (x8 == 0) goto B179;
        CallIndirect(x9);
        return;

    B183:
        CheerfulCarnival.CarnivalRoomBase.GetVersusTeamId(/* … */);
        if (x8 != 0) goto B61;
        goto B62;

    B59:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CheerfulCarnival.MatchingRoom.ExecuteLiveResultAPI(/* … */);
        goto B62;

    B55:
        if (x8 != 0) goto B61;
        goto B62;

    B60:
        if (x8 == 0) goto B62;

    B61:
        CallIndirect(x9);

    B62:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B179;
        if (x0 == 0) goto B73;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B179;
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        return;

    B68:
        UnresolvedCall();

    B185:
        CheerfulCarnival.CarnivalRoomBase.PartySaveToLocal(/* … */);
        if (w8 != 0) goto B186;
        UnresolvedCall();

    B186:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return;

    B73:
        UnresolvedCall();
    }

    protected override void OnRoomSyncComplete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnRoomSyncComplete(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CheerfulCarnival.MatchingRoom.IsReceivedDissolutionMessage(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        if ((w20 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        _ = CP.Realtime.Room.MasterClient;
        MultiLive.MultiLiveRoomBase.OnSwitchMasterClient(/* … */);
        CheerfulCarnival.MatchingRoom.ExecuteMasterTakeover(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B25;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogException);

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        // cmp w8, #4
        if (ArmCondition.EQ) goto B105;
        MultiLive.MultiLiveRoomBase.OnSwitchMasterClient(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B99;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B100;
        if ((w8 & (1UL << 0)) == 0) goto B105;
        CheerfulCarnival.MatchingRoom.ExecuteMasterTakeover(/* … */);

    B105:
        return;

    B99:
        UnresolvedCall();
        goto B43;

    B100:
        UnresolvedCall();
        goto B43;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        TailCall(CP.LogUtility.LogException);

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CheerfulCarnival.MatchingRoom.SetupMatchmakeConditions(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B13;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.AddMatchmakeCondition);

    B5:
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if (w0 == 0) goto B7;
        CheerfulCarnival.MatchingRoom.AddMatchmakeCondition(/* … */);

    B7:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B15;

    B13:
        return;

    B14:

    B15:
        TailJumpIndirect(x5);

    B16:
        UnresolvedCall();
    }

    public void PartyReady()
    {
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #3
        if (ArmCondition.GT) goto B2;
        TailCall(Sekai.CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus);

    B2:
        return;
    }

    public void PublishRoom(int lobbyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        _ = CheerfulCarnival.CarnivalRoomBase.IsTeamOwner;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;

    B7:
        if (x0 == 0) goto B32;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B32;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterMultiLiveLobby(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        MasterMultiLiveLobby.ConvertMultiLiveMatchingModeTypeToMultiLiveModeType(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B32;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B22;

    B21:

    B22:
        MultiLive.MultiLiveRoomBase.SetTotalPowerLimit(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B32;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B32;
        CallIndirect(x9);

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    public void ReadyFinal(string difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();

    B46:
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomStep(/* … */);
        // cmp w0, #2
        if (ArmCondition.GT) goto B48;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B48:
        return;

    B15:
        UnresolvedCall();
    }

    public void RecreateRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        CP.Realtime.Room.Recreate(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void RejectAfterJoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private void ReleaseCheerfulPrivateRoom(byte[] payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if (w0 == 0) goto B7;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MultiLive.MultiLiveRoomBase.StartMatchingBackgroundProcess(/* … */);

    B7:
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected void ReregistrationFreeMatch()
    {
        CheerfulCarnival.MatchingRoom.SetupMatchmakeConditions(/* … */);
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        CallIndirect(x9);
        return;
        goto B3;
        goto B3;

    B3:
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.LogUtility.LogException(/* … */);
        return;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReserveRoom()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.Create);
    }

    private void ResetAnnouncedLeftStateIfRoomChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void ResetVsTeamId()
    {
        CheerfulCarnival.CarnivalRoomBase.GetOriginalVersusTeamId(/* … */);
        return;
    }

    private void RestartMatchingRoom(MatchingRoom.RoomResetType resetType)
    {
        // Generated implementations: 1, 140 bytes total.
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

    B2:
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (ArmCondition.EQ) goto B26;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B14;
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);

    B14:
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);

    B26:
        CallIndirect(x9);
        // cmp w21, #1
        if (ArmCondition.HI) goto B19;
        CheerfulCarnival.MatchingRoom.Open(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MultiLive.MultiLiveRoomBase.WaitRoomStep(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign ResultLiveAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B9;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.LiveResultAlreadyEndErrorHandler);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void ResultReady(CheerfulCarnivalLiveBootData bootData, CheerfulCarnivalLiveResultData resultData)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B118;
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

    B118:
        UnresolvedCall();
        CheerfulCarnival.CarnivalRoomBase.GetLiveId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
        if (x27 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B13;

    B122:
        // cmp x28, x8
        if (ArmCondition.GE) goto B22;

    B13:
        if (x21 == 0) goto B122;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B17;
        System.Int64.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B122;
        UnresolvedCall();
        goto B122;

    B17:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B122;
        System.Int64.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B122;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PutUserFinishLiveRequest.UserCheerfulCarnivalLiveDisconnect>(/* … */);
        if (x24 == 0) goto B34;
        UnresolvedCall();
        goto B122;

    B22:
        if (x24 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x8 == 0) goto B32;

    B7:
        if (x23 == 0) goto B41;
        if (x9 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PutUserFinishLiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B43;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);

    B29:
        return;

    B30:
        if (x8 != 0) goto B7;

    B32:
        UnresolvedCall();
        goto B77;

    B33:
        UnresolvedCall();
        goto B77;

    B34:
        UnresolvedCall();
        goto B77;

    B35:
        UnresolvedCall();
        goto B77;

    B36:
        UnresolvedCall();
        goto B77;

    B37:
        UnresolvedCall();
        goto B77;

    B38:
        UnresolvedCall();
        goto B77;

    B39:
        UnresolvedCall();
        goto B77;

    B40:
        UnresolvedCall();
        goto B77;

    B41:
        UnresolvedCall();
        goto B77;

    B42:
        UnresolvedCall();
        goto B77;

    B43:
        UnresolvedCall();
        goto B77;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B29;
        CallIndirect(x9);
        goto B29;

    B76:
        UnresolvedCall();
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ReturnPartyRoom(PlayerPropertyConst.Status enterStatus, Action<bool> callback)
    {
        // Async MoveNext: 1704 bytes, 106 blocks, 36 conditional branches.
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.Realtime.SyncProperty.AddSendData x10
        // Async call: CP.Realtime.SyncProperty.ClearSendData x3
        // Async call: Sekai.CheerfulCarnival.CarnivalRoomBase.GetJoinedRoomType x1
        // Async call: Sekai.CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsPrivateRoom x1
        // Async call: System.Enum.ToString x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 2, 1716 bytes total.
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

    public override void SendLoadingProgress(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MultiLive.MultiLiveRoomBase.SendLoadingProgress(/* … */);
        // fcmp s8, s0
        if (ArmCondition.LT) goto B37;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w8, #2
        if (ArmCondition.HI) goto B37;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B37:
        return;

    B13:
        UnresolvedCall();
    }

    private void SendPrivateRoomInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PrivateRoomNumberPayload>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PatchPrivateRoomInfoAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
        goto B20;

    B6:
        UnresolvedCall();
        goto B20;
        goto B14;
        goto B14;
        goto B14;
        goto B14;
        goto B14;
        goto B14;
        goto B14;

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogException(/* … */);
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUnreadPlayedCutInVoiceGroupIds(IReadOnlyList<int> unreadPlayedCutInVoiceGroupIds)
    {
        TailCall(Unresolved);
    }

    private void SetupMatchmakeConditions()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiplayCore.CreateMatchingId(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B14:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupMoveRoomPlayerProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.SetupSendDataCurrentAll(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private bool SetupPartySettingCommon(int eventId, int teamId, int masterMultiLiveLobbyId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B32;
        EventUtility.TryGetCheerfulCarnivalTeams(/* … */);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B7;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CheerfulCarnival.MatchingRoom.CreatePartyRoomProperty(/* … */);
        CheerfulCarnival.MatchingRoom.CreatePlayerPropaties(/* … */);
        return Result();

    B32:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B28;
        UnresolvedCall();
        goto B28;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:

    B28:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPrivateMatchingCodition(int roomNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B13;
        goto B11;

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B13;

    B11:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public bool SetupPrivatePartyMatching(MultiLiveRoomBase.PrivateRoomBehaviour behaviour, int roomNumber, int eventId, int teamId, int masterMultiLiveLobbyId, Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (w25 != 0) goto B4;
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        if (x8 == 0) goto B8;

    B4:
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.SetupPartySettingCommon);

    B8:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
    }

    public bool SetupPublicPartyMatching(int eventId, int teamId, int masterMultiLiveLobbyId)
    {
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        if (x8 == 0) goto B2;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.SetupPartySettingCommon);

    B2:
        return Result();
    }

    public bool SetupRecreateRoom(MatchingRoom beforeRoom)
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
        if (x20 == 0) goto B26;
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.SetupSendDataCurrentAll(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        UnresolvedCall();
        if (x2 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        goto B21;

    B13:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        if (w8 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);

    B21:
        // cmp x23, #0
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B26:
        UnresolvedCall();
    }

    public bool SetupReserveRoom(int eventId, int teamId, int masterMultiLiveLobbyId, LiveRuleType ruleType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        if (x8 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.SetupPartySettingCommon);

    B4:
        return Result();
    }

    private void StartMoveTimeoutCount()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private void StartResult(PutUserLiveResultResponce response)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    private void StartVersusFixTimeoutCount()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private void StartVersusMatchingBackgroundProcess()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    public override void StopBackgroundProcess()
    {
        MultiLive.MultiLiveRoomBase.StopBackgroundProcess(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        TailCall(CP.SystemUtility.StopCoroutine);
    }

    private void StopVersusMatchingBackgroundProcess()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        TailCall(CP.SystemUtility.StopCoroutine);
    }

    public void UnLockJoin(string roomId, int privateRoomNumber, Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B18;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B15;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        if (x0 == 0) goto B18;
        if (x24 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B18;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B17;

    B15:
        TailCall(CP.Realtime.Room.ExecuteOnJoinRoomFailedHandler);

    B16:

    B17:
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private IEnumerator VersusMatchingBackgroundProcess()
    {
        // Generated implementations: 6, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void VersusRoomToVersusRoom(int count, bool isFellow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B64:
        CheerfulCarnival.MatchingRoom.SetupMoveRoomPlayerProperty(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetPartyTotalPower(/* … */);
        if (x21 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MultiplayCore.CreateMatchingId(/* … */);
        UnresolvedCall();
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetPartyTotalPower(/* … */);
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        UnresolvedCall();
        CheerfulCarnival.MatchingRoom.MatchingMoveOrScaleUp(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private IEnumerator VersusSameTeamMatchingBackgroundProcess()
    {
        // Generated implementations: 6, 496 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_IsPartyRoomFull()
    {
        MultiLive.MultiLiveRoomBase.GetPartyMemberCount(/* … */);
        // cmp w0, #4
        return Result();
    }

    public bool get_IsRecreate()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public Action<PartyNameLotteryResult> get_OnChangeRoomName()
    {
        return Result();
    }

    public Action get_OnLoadCompleteAll()
    {
        return Result();
    }

    public Action get_OnMoveFailed()
    {
        return Result();
    }

    public Action<string> get_OnPlayerPartyMatchingStart()
    {
        return Result();
    }

    public Action<string, bool> get_OnPlayerPartyReady()
    {
        return Result();
    }

    public Action<string, int, bool, string> get_OnPlayerReadyFinal()
    {
        return Result();
    }

    public Action get_OnReadyFinalAll()
    {
        return Result();
    }

    public Action get_OnResultAlreadyEnd()
    {
        return Result();
    }

    public Action get_OnResultAlreadyEndError()
    {
        return Result();
    }

    public Action get_OnResultError()
    {
        return Result();
    }

    public Action<PutUserLiveResultResponce> get_OnStartResult()
    {
        return Result();
    }

    public Action get_OnStartVersusMatching()
    {
        return Result();
    }

    public Action get_OnTeamOwnerChanged()
    {
        return Result();
    }

    public Action<string, LiveBonusInfo> get_OnUpdateLiveBonus()
    {
        return Result();
    }

    public Action get_OnVersusFixedParty()
    {
        return Result();
    }

    public Action get_OnVersusScaleUpFinished()
    {
        return Result();
    }

    public void set_OnChangeRoomName(Action<PartyNameLotteryResult> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLoadCompleteAll(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnMoveFailed(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerPartyMatchingStart(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerPartyReady(Action<string, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerReadyFinal(Action<string, int, bool, string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReadyFinalAll(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnResultAlreadyEnd(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnResultAlreadyEndError(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnResultError(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStartResult(Action<PutUserLiveResultResponce> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStartVersusMatching(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnTeamOwnerChanged(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateLiveBonus(Action<string, LiveBonusInfo> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnVersusFixedParty(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnVersusScaleUpFinished(Action value)
    {
        TailCall(Unresolved);
    }

}
