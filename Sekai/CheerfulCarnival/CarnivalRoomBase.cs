// Sekai.CheerfulCarnival.CarnivalRoomBase
namespace Sekai.CheerfulCarnival;

class CarnivalRoomBase
{
    public CarnivalRoomBase()
    {
        TailCall(Sekai.MultiLive.MultiLiveRoomBase..ctor);
    }

    public override void AddMatchmakeCondition(EntryMatchmakeConditionPayload data)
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

    public bool CheckAllPlayerStatus(PlayerPropertyConst.Status targetStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue);
    }

    public override void ClearEvents()
    {
        MultiLive.MultiLiveRoomBase.ClearEvents(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void CloseMatchmake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B4;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B17;

    B10:
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B19;

    B16:

    B17:
        TailJumpIndirect(x5);

    B18:

    B19:
        TailJumpIndirect(x5);

    B20:
        UnresolvedCall();
    }

    public MultiplayConst.RoomType GetJoinedRoomType()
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

    public LiveBonusInfo GetLiveBonusInfo(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public string GetLiveId()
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

    public int GetMusicId()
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

    public int GetOriginalVersusTeamId()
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
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B16;
        EventUtility.TryGetCheerfulCarnivalTeams(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B7;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B19:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected int GetPartyTotalPower(string uniqueTeamId)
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
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        goto B5;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        goto B24;

    B20:
        UnresolvedCall();
        goto B24;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetPatyId()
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

    protected PlayerPropertyConst.Status GetPlayerStatus(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        MultiLive.MultiLiveRoomBase.GetPlayerProperty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public PlayerPropertyConst.Status GetPlayerStatus(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        MultiLive.MultiLiveRoomBase.GetPlayerProperty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public int GetPointBonusId()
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

    public PartyRoomPropertyConst.RoomStepType GetRoomStep()
    {
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.GetRoomStepAsPrimitiveInt);
    }

    public PartyNameLotteryResult GetTeamNameData()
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

    public Player GetTeamOwner(int targetTeamId)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;
        goto B62;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B62;

    B6:
        if (x0 == 0) goto B93;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 == 0) goto B89;
        if (x1 == 0) goto B90;

    B86:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;

    B87:
        if (x9 == 0) goto B88;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B88:
        UnresolvedCall();
        goto B94;

    B89:
        UnresolvedCall();
        if (x1 != 0) goto B86;

    B90:
        if (w10 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B87;

    B93:
        UnresolvedCall();

    B20:

    B94:
        CallIndirect(x9);

    B22:
        if (x20 == 0) goto B67;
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
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x20 == 0) goto B68;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B70;
        if (x0 == 0) goto B69;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w19
        if (ArmCondition.NE) goto B22;
        if (x21 != 0) goto B43;
        goto B50;

    B42:
        if (x21 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x19 != 0) goto B73;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B53;
        if (w22 != 0) goto B62;

    B53:
        if (x20 != 0) goto B62;
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B64;

    B56:
        if (w8 == 0) goto B65;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        CP.LogUtility.LogError(/* … */);

    B62:
        return Result();

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B64:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B73:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B43;
        goto B50;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetVersusRoomMemberCount(string targetUniqueTeamId)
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
        System.String.op_Inequality(/* … */);
        goto B5;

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
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<PlayerInfo> GetVersusRoomMembers(string targetUniqueTeamId)
    {
        // Generated implementations: 1, 216 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B11;
        if (x22 == 0) goto B12;

    B5:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B85:
        if (x9 == 0) goto B86;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B86:
        UnresolvedCall();
        goto B87;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B85;

    B15:
        UnresolvedCall();

    B16:

    B87:
        CallIndirect(x9);

    B88:
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        if (x0 == 0) goto B57;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        WordingManager.Get(/* … */);
        goto B41;

    B40:

    B41:
        UnresolvedCall();
        if (x0 == 0) goto B61;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B62;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B60;
        UnresolvedCall();
        goto B88;

    B45:
        if (x21 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x20 != 0) goto B59;
        return Result();

    B55:
        UnresolvedCall();
        goto B63;

    B56:
        UnresolvedCall();
        goto B63;

    B57:
        UnresolvedCall();
        goto B63;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();
        goto B63;

    B62:
        UnresolvedCall();

    B63:
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B53;

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public VersusRoomPropertyConst.RoomStepType GetVersusRoomStep()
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

    public int GetVersusTeamId()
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
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B24;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B27;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public PartyRoomMeta GetVerususRoomPartyMeta(string targetUniqueTeamId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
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
        MultiLive.MultiLiveRoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B43;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B43;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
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

    B43:
        UnresolvedCall();
    }

    private void OnKickPlayerAnnounce(byte[] payload)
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
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B26;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B27;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B5:
        if (x23 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B7:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (x23 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B16:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B19:
        // cmp w8, #4
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B22:
        // cmp w8, #5
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        if (w8 == 0) goto B28;
        CP.LogUtility.WriteLog(/* … */);
        if (w20 != 0) goto B29;

    B25:
        return;

    B26:
        UnresolvedCall();
        if (x0 != 0) goto B5;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CP.LogUtility.WriteLog(/* … */);
        if (w20 == 0) goto B25;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B33;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        return;

    B33:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B35:
        if (w8 == 0) goto B41;

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B37:
        if (w8 == 0) goto B43;

    B38:
        CP.LogUtility.WriteLog(/* … */);
        return;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B43:
        UnresolvedCall();
        goto B38;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMessageReceiveAnnounce(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnMessageReceiveCountDown(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B22;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B16;

    B10:
        _ = CP.Realtime.Room.MasterClient;
        if (x0 == 0) goto B19;
        _ = CP.Realtime.Room.MasterClient;
        if (x0 == 0) goto B21;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B40:
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        MultiLive.MultiLiveRoomBase.ApplyReceivedCountDown(/* … */);
        return;

    B16:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B10;

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B38;

    B21:
        UnresolvedCall();
        goto B38;

    B22:
        UnresolvedCall();
        goto B38;

    B23:
        UnresolvedCall();
        goto B38;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogException(/* … */);
        goto B40;

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMessageReceiveLiveBonusPresent(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMessageReceiveTeamMeta(ref MessagePacketData receiveData)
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
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        MultiLive.MultiLiveRoomBase.OnPush(/* … */);
        // cmp w20, #0xfa4
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #0xfa3
        if (ArmCondition.NE) goto B3;
        CheerfulCarnival.CarnivalRoomBase.OnResendPlayerStatusRequest(/* … */);

    B3:
        return;

    B4:
        CheerfulCarnival.CarnivalRoomBase.OnKickPlayerAnnounce(/* … */);
        goto B3;
        goto B6;

    B6:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B16;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B12:

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnResendPlayerStatusRequest(byte[] payload)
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
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B42;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B7;
        goto B42;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B7:
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B9:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B40;
        UnresolvedCall();
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B15:
        // cmp w8, #2
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B18:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B21:
        // cmp w8, #4
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B24:
        // cmp w8, #5
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        if (w8 == 0) goto B28;
        CP.LogUtility.WriteLog(/* … */);
        if (w20 != 0) goto B29;
        goto B39;

    B28:
        UnresolvedCall();
        CP.LogUtility.WriteLog(/* … */);
        if (w20 == 0) goto B39;

    B29:
        // cmp w8, #5
        if (ArmCondition.NE) goto B39;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        MultiLive.MultiLiveRoomBase.GetPlayerProperty<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B42;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B35:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.WriteLog(/* … */);
        MultiLive.MultiLiveRoomBase.SendPlayerProperty(/* … */);

    B39:
        return;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B113;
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

    B113:
        MultiLive.MultiLiveRoomBase.OnResponse(/* … */);
        // cmp w22, #0xfdc
        if (ArmCondition.HI) goto B10;
        // cmp w22, #0xfbe
        if (ArmCondition.HI) goto B16;
        // cmp w8, #0xfa0
        if (ArmCondition.NE) goto B24;
        // cmp w20, #1
        if (ArmCondition.NE) goto B27;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.MoveRoomProcess(/* … */);
        // cmp w22, #0xfa0
        CallIndirect(x9);
        if (x20 == 0) goto B107;
        if (x0 == 0) goto B109;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B109;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        goto B107;

    B10:
        // cmp w22, #0xffa
        if (ArmCondition.HI) goto B126;
        // cmp w22, #0xfe6
        if (ArmCondition.EQ) goto B38;
        // cmp w22, #0xff0
        if (ArmCondition.EQ) goto B41;
        // cmp w22, #0xffa
        if (ArmCondition.NE) goto B107;
        // cmp w20, #1
        if (ArmCondition.NE) goto B100;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        CP.Realtime.Room.ExecuteOnEmptyRoomCreatedHandler(/* … */);
        goto B107;

    B16:
        // cmp w22, #0xfc8
        if (ArmCondition.EQ) goto B41;
        // cmp w8, #0xfd2
        if (ArmCondition.NE) goto B40;
        // cmp w20, #1
        if (ArmCondition.NE) goto B72;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.MoveRoomProcess(/* … */);
        CallIndirect(x9);
        goto B107;

    B126:
        // cmp w22, w8
        if (ArmCondition.HI) goto B128;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B57;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B41;
        goto B107;

    B24:
        // cmp w22, #0xfaa
        if (ArmCondition.EQ) goto B41;
        // cmp w22, #0xfbe
        if (ArmCondition.EQ) goto B41;
        goto B107;

    B128:
        // cmp w22, w8
        if (ArmCondition.EQ) goto B41;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B41;
        goto B107;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B109;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B30:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B34:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B105;

    B38:
        // cmp w20, #1
        if (ArmCondition.NE) goto B86;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.ExecuteOnMatchingMoveOrScaleUpHandler(/* … */);
        CP.Realtime.Room.ExecuteOnMatchmakeConditionChangedHandler(/* … */);
        goto B107;

    B40:
        // cmp w22, #0xfdc
        if (ArmCondition.NE) goto B107;

    B41:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B109;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B45:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B48:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B52:
        // cmp w8, #2
        if (ArmCondition.LS) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:

    B56:
        goto B106;

    B57:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B107;
        // cmp w20, #0x66
        if (ArmCondition.EQ) goto B60;
        // cmp w20, #5
        if (ArmCondition.NE) goto B125;

    B60:
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.InvokeJoinWithErrorCode);

    B72:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B109;
        if (x0 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B75:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B78:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B82:
        // cmp w8, #2
        if (ArmCondition.LS) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        goto B56;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B109;
        if (x0 == 0) goto B89;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B89:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B92;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B92:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B96:
        // cmp w8, #2
        if (ArmCondition.LS) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        goto B105;

    B100:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B109;
        if (x0 == 0) goto B117;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B117:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B121;
        UnresolvedCall();
        if (x0 == 0) goto B110;

    B121:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        goto B105;

    B125:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:

    B105:

    B106:
        CP.LogUtility.WriteLog(/* … */);
        CP.Realtime.Room.InvokeJoinError(/* … */);

    B107:
        return;

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected CheerfulCarnivalLocalStoragePartyCache PartyLoadToLocal()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w8 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w8 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TemporaryCacheDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected void PartySaveToLocal()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B10;

    B3:
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLive.CheerfulCarnivalLocalStoragePartyCache>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x21 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.TemporaryCacheDataUtility.Save<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void ResponseJoinPostProcess(uint cmd, uint status, byte[] payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.NE) goto B11;
        // cmp w8, #0xfa0
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0x14
        if (ArmCondition.HI) goto B33;
        // tst w8, w9
        if (ArmCondition.EQ) goto B33;

    B29:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        CheerfulCarnival.CarnivalRoomBase.SetupRoomSyncData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        // cmp w20, #0xfa0
        if (ArmCondition.EQ) goto B24;
        // cmp w20, #0xfa1
        if (ArmCondition.NE) goto B26;
        if (x8 == 0) goto B28;
        System.String.op_Equality(/* … */);
        goto B32;

    B11:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B12:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B18:
        if (w8 == 0) goto B15;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        CP.Realtime.Room.InvokeJoinError(/* … */);
        return;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B24:
        goto B32;

    B26:

    B32:
        CP.Realtime.Room.CallJoinPatternProcessInternal(/* … */);
        CP.Realtime.Room.ExecuteOnRoomSyncCompleteHandler(/* … */);
        return;

    B33:
        CP.Realtime.Room.ResponseJoinPostProcess(/* … */);
        TailCall(CP.Realtime.Room.CallJoinPatternProcessInternal);

    B28:
        UnresolvedCall();
    }

    public override void ScaleUpMatchmakeCondition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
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

    public void SendAnnounce(CarnivalAnnoucePayload payload)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendLiveBonusInfo(int boost, int receiveCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w21
        if (ArmCondition.NE) goto B7;
        // cmp w8, w20
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SendLiveBonusPresent(string targetUserId, int boostPresentId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendTeamName(PartyNameLotteryResult result)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B6:
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        return;

    B8:
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public void SetPlayerStatus(PlayerPropertyConst.Status status, bool isImmediate = true)
    {
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.SendPlayerProperty);
    }

    protected bool SetupRoomSyncData(ref CheerfulRoomSyncData data, Room.SyncReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        CP.Realtime.Room.SetupMasterClient(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        CP.Realtime.Room.SetupPlayerProperty(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        CP.Realtime.Player.ImportSyncData(/* … */);
        CP.Realtime.Room.RestoreRoomSyncPlayer(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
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
        UnresolvedCall();
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        CP.Realtime.Room.TakeOver(/* … */);
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.SetupMasterLobby);

    B6:
        UnresolvedCall();
    }

    public int get_EventId()
    {
        return Result();
    }

    public bool get_IsDissolutionToRestart()
    {
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w0 == 0) goto B3;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        return Result();

    B9:
        MultiLive.MultiLiveRoomBase.GetRoomStepAsPrimitiveInt(/* … */);
        // cmp w0, #1
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_IsSameTeamMatch()
    {
        // cmp w8, w9
        return Result();
    }

    public bool get_IsTeamOwner()
    {
        CheerfulCarnival.CarnivalRoomBase.GetTeamOwner(/* … */);
        if (x0 == 0) goto B3;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B3;
        TailCall(System.String.op_Equality);

    B3:
        UnresolvedCall();
    }

    public int get_MyTeamWinCount()
    {
        return Result();
    }

    public Func<bool> get_OnKicked()
    {
        return Result();
    }

    public Action<CarnivalAnnoucePayload> get_OnReceiveAnnounce()
    {
        return Result();
    }

    public Action<string, LiveBonusPresentPayload> get_OnReceiveLiveBoostPresent()
    {
        return Result();
    }

    public string get_PartyRoomId()
    {
        return Result();
    }

    public int get_TeamId()
    {
        return Result();
    }

    public string get_UniqueTeamId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_UniqueVsTeamId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 != 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B26;

    B6:
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_VsTeamId()
    {
        return Result();
    }

    protected override bool get_WriteMemberLogToFile()
    {
        return Result();
    }

    protected void set_EventId(int value)
    {
        return;
    }

    protected void set_MyTeamWinCount(int value)
    {
        return;
    }

    public void set_OnKicked(Func<bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveAnnounce(Action<CarnivalAnnoucePayload> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveLiveBoostPresent(Action<string, LiveBonusPresentPayload> value)
    {
        TailCall(Unresolved);
    }

    protected void set_PartyRoomId(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_TeamId(int value)
    {
        return;
    }

    protected void set_VsTeamId(int value)
    {
        return;
    }

}
