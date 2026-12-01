// Sekai.MultiLive.MatchingRoom
namespace Sekai.MultiLive;

class MatchingRoom
{
    public MatchingRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MultiLive.MultiLiveRoomBase..ctor);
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

    public void AttachCancellationToken(CancellationToken cancellationToken)
    {
        TailCall(Unresolved);
    }

    public bool CheckAllPlayerMatchingState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue);
    }

    private bool CheckAllPlayerStatus(PlayerStatus targetStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue);
    }

    private void CheckPartyFixed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B11;
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;
        goto B38;

    B11:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B38;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B38;
        if (x8 == 0) goto B38;
        TailJumpIndirect(x2);

    B38:
        return;

    B17:
        UnresolvedCall();
    }

    public override void ClearEvents()
    {
        MultiLive.MultiLiveRoomBase.ClearEvents(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MultiLive.MultiLiveMatchingRoomAdapter.ClearEvents);

    B2:
        UnresolvedCall();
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

    private UserMultiLiveClearScoreRequest ConvertInGameDataToResultData(long userId, string difficulty, string customScoreId, LiveResultDataBase inGameData)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B57;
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

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearScoreRequest>(/* … */);
        if (x19 == 0) goto B54;
        if (x24 == 0) goto B54;
        if (x8 == 0) goto B54;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        _ = MasterDataManager.IsValid;
        if (w0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B54;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        goto B47;

    B46:

    B47:

    B16:
        return Result();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B54;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B20:
        if (w8 == 0) goto B55;
        UnresolvedCall();
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        goto B53;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:

    B53:
        CP.LogUtility.LogError(/* … */);
        goto B16;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void Create(Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = ClientConfig.MultiLive.CustomLiveRoomTTL;
        goto B6;

    B5:
        _ = ClientConfig.MultiLive.MultiLiveRoomTTL;

    B6:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private RoomCreateOption CreatePartyRoomOption()
    {
        return Result();
    }

    private void CreatePartyRoomProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        MultiLive.MultiLiveRoomBase.CreateCommonRoomProperty(/* … */);
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private bool CreatePlayerProperties(PlayerPropertyConstCommon.JoinRoute joinRoute)
    {
        MultiLive.MultiLiveRoomBase.CreateCommonPlayerProperty(/* … */);
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreatePrivate(string roomId, int privateRoomNumber, Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B18;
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
        if (x25 == 0) goto B18;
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

    public void CreatePrivateRoom(string roomId, Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit)
    {
        TailCall(Sekai.MultiLive.MatchingRoom.CreatePrivate);
    }

    private MultiLiveRoomResult CreateRoomResult()
    {
        // Generated implementations: 1, 56 bytes total.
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
        if (x0 == 0) goto B97;
        if (x0 == 0) goto B97;
        MultiLiveResultData.LoadDisconnectUserIds(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        UnresolvedCall();
        CallConstructor<Multiplay.MultiLiveRoomResult>(/* … */);
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearRequest>(/* … */);
        if (x26 == 0) goto B97;
        if (x22 == 0) goto B97;
        if (x24 == 0) goto B97;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        if (x27 == 0) goto B97;
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        if (x22 == 0) goto B97;
        UnresolvedCall();
        if (x8 == 0) goto B97;
        if (x22 == 0) goto B97;
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        if (x1 != 0) goto B149;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B149:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x8 == 0) goto B97;
        goto B23;

    B100:
        CP.LogUtility.LogError(/* … */);

    B22:
        if (x8 == 0) goto B97;

    B23:
        if (x8 == 0) goto B97;
        // cmp x22, x9
        if (ArmCondition.GE) goto B95;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B97;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x8 == 0) goto B97;
        if (x0 == 0) goto B97;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B31;
        // cmp w22, #1
        if (ArmCondition.LE) goto B122;

    B103:
        // cmp w22, #2
        if (ArmCondition.EQ) goto B57;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B59;
        // cmp w22, #4
        if (ArmCondition.NE) goto B68;
        if (x0 == 0) goto B97;
        UnresolvedCall();
        if (x23 != 0) goto B67;
        goto B97;

    B44:
        System.Int64.Parse(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MultiLive.MatchingRoom.ConvertInGameDataToResultData(/* … */);
        // cmp w22, #1
        if (ArmCondition.LE) goto B115;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B126;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B128;
        // cmp w22, #4
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B97;
        UnresolvedCall();
        goto B22;

    B115:
        if (w22 == 0) goto B47;
        // cmp w22, #1
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B97;
        UnresolvedCall();
        goto B22;

    B31:
        if (x8 == 0) goto B97;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B83;
        if ((w8 & (1UL << 0)) == 0) goto B84;

    B34:
        if (w8 == 0) goto B85;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B144;

    B36:
        UnresolvedCall();

    B144:
        if (w8 == 0) goto B146;
        CP.LogUtility.LogError(/* … */);
        // cmp w22, #1
        if (ArmCondition.GT) goto B103;

    B122:
        if (w22 == 0) goto B61;
        // cmp w22, #1
        if (ArmCondition.NE) goto B68;
        if (x0 == 0) goto B97;
        UnresolvedCall();
        if (x23 != 0) goto B67;
        goto B97;

    B126:
        if (x0 == 0) goto B97;
        UnresolvedCall();
        goto B22;

    B128:
        if (x0 == 0) goto B97;
        UnresolvedCall();
        goto B22;

    B47:
        if (x0 == 0) goto B97;
        UnresolvedCall();
        goto B22;

    B49:
        if (x8 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B88;

    B51:
        if (w8 == 0) goto B89;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B100;
        UnresolvedCall();
        goto B100;

    B57:
        if (x0 == 0) goto B97;
        UnresolvedCall();
        if (x23 != 0) goto B67;
        goto B97;

    B59:
        if (x0 == 0) goto B97;
        UnresolvedCall();
        if (x23 != 0) goto B67;
        goto B97;

    B61:
        if (x0 == 0) goto B97;
        UnresolvedCall();
        if (x23 != 0) goto B67;
        goto B97;

    B68:
        if (x8 == 0) goto B91;
        if ((w8 & (1UL << 0)) == 0) goto B92;

    B70:
        if (w8 == 0) goto B93;

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        CP.LogUtility.LogError(/* … */);
        if (x23 == 0) goto B97;

    B67:
        goto B22;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B84:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B85:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B144;

    B146:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        // cmp w22, #1
        if (ArmCondition.GT) goto B103;
        goto B122;

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B88:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B91:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B92:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B93:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B95:
        if (x8 == 0) goto B97;
        return Result();

    B97:
        UnresolvedCall();
    }

    protected override byte[] CreateSearchRandomJoinData(SearchMatchmakeConditionPayload searchCondition, RoomProperty roomProp, PlayerProperty playerProp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B11;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B11;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MasterMultiLiveLobby.ConvertMultiLiveMatchingModeTypeToMultiLiveModeType(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private ValueTuple<string, int> DecideLiveMusicId()
    {
        // Generated implementations: 4, 1288 bytes total.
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

    B2:
        if (x0 == 0) goto B55;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B64;
        if (x1 == 0) goto B7;

    B63:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B11;
        goto B55;

    B64:
        UnresolvedCall();
        if (x1 != 0) goto B63;

    B7:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B55;

    B11:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        if (x24 == 0) goto B54;
        if (x0 == 0) goto B54;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B97;
        if (x1 != 0) goto B81;
        goto B79;

    B27:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B95:
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B46;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B46;
        if (x0 == 0) goto B55;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        if (x19 != 0) goto B77;
        if (w10 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B77:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B46;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B53;

    B46:
        UnityEngine.Random.Range(/* … */);
        goto B52;

    B97:
        UnresolvedCall();
        if (x1 != 0) goto B81;

    B79:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Random.Range(/* … */);

    B52:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);

    B53:
        return Result();

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B95;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FinishedLive()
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

    public void FixedParty()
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
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        _ = MultiLive.MultiLiveRoomBase.CurrentRoomStep;
        // cmp w0, #2
        if (ArmCondition.GE) goto B34;
        MultiLive.MultiLiveRoomBase.Close(/* … */);
        if (x0 == 0) goto B41;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B41;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B41;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B41;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        MultiLive.MultiLiveRoomBase.CreateRandomSeed(/* … */);
        if (x0 == 0) goto B41;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B34:
        UnresolvedCall();
        _ = MultiLive.MultiLiveRoomBase.CurrentRoomStep;
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B37:
        if (w8 == 0) goto B42;
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.WriteLog(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetConnectingPlayerCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count);

    B4:
        UnresolvedCall();
    }

    public int GetDecidedPartyMusicId()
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

    private EntrustStatus GetPlayerEntrustStatus(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public int GetPlayerSelectedMusicId(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private PlayerStatus GetPlayerStatus(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        MultiLive.MultiLiveRoomBase.GetPlayerProperty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public PlayerStatus GetPlayerStatus(string userId)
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
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    public IEnumerable<int> GetShuffleMusicIds()
    {
        // Generated implementations: 4, 1056 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B45:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B46:
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B49;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsRandom(/* … */);
        if (w0 == 0) goto B49;
        UnresolvedCall();
        goto B45;

    B49:
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        TailCall(Sekai.Multiplay.MultiLiveUtility.GetValidMusicIdArray);
    }

    public int GetWaitResultMemberCount()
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
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #0xb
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
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        MultiLive.MultiLiveRoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B7;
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
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B7;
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
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.AllocatePartyMemberEntities(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public bool IsAllPlayerEntrust()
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;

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

    public EntrustStatus IsEntrustSelection(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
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
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B5;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B31;

    B3:
        TailCall(CP.Realtime.Room.Leave);

    B23:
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
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B3;

    B31:
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B9;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        MultiLive.MultiLiveRoomBase.SendLobbyIdAndTotalPowerLimit(/* … */);

    B9:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B33;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMultiLiveLobby(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x8 != 0) goto B18;
        goto B19;

    B33:
        _ = CP.Realtime.Room.MyPlayer;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B18:
        CallIndirect(x9);

    B19:
        return;

    B20:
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
        MultiLive.MatchingRoom.SetupMatchMakeConditions(/* … */);
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        CallConstructor<CP.Realtime.SearchMatchmakeConditionPayload>(/* … */);
        goto B7;

    B6:
        CallConstructor<CP.Realtime.SearchMatchmakeConditionPayload>(/* … */);

    B7:
        CallIndirect(x9);
        return;

    B8:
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

    private void MoveToLiveRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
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

    private void MoveToLoadingRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B7;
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

    public void MoveToMatchingRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B6:
        UnresolvedCall();
    }

    public void MoveToReadyFinalRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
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

    public void MoveToShuffleRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        MultiLive.MatchingRoom.DecideLiveMusicId(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnCreateRoom()
    {
        CP.Realtime.Room.OnCreateRoom(/* … */);
        TailCall(Sekai.MultiLive.MatchingRoom.JoinComplete);
    }

    protected override void OnCreateRoomFailed()
    {
        CP.Realtime.Room.OnCreateRoomFailed(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.WriteLog(/* … */);
        CP.Realtime.Room.OnEnterPlayer(/* … */);
        if (x20 == 0) goto B20;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        TailJumpIndirect(x3);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B19:
        UnresolvedCall();
        goto B11;

    B20:
        return;
    }

    protected override void OnJoinRandomRoomFailed(Room.JoinFailedCause cause)
    {
        CP.Realtime.Room.OnJoinRandomRoomFailed(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnJoinRoom()
    {
        CP.Realtime.Room.OnJoinRoom(/* … */);
        TailCall(Sekai.MultiLive.MatchingRoom.JoinComplete);
    }

    protected override void OnJoinRoomFailed(Room.JoinFailedCause cause)
    {
        CP.Realtime.Room.OnJoinRoomFailed(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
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
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x23 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B5:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B17:
        // cmp w8, #4
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        if (w8 == 0) goto B21;
        CP.LogUtility.WriteLog(/* … */);
        if (w20 != 0) goto B22;

    B20:
        return;

    B21:
        UnresolvedCall();
        CP.LogUtility.WriteLog(/* … */);
        if (w20 == 0) goto B20;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B26;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        return;

    B26:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B28:
        if (w8 == 0) goto B34;

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B30:
        if (w8 == 0) goto B36;

    B31:
        CP.LogUtility.WriteLog(/* … */);
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B36:
        UnresolvedCall();
        goto B31;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private void OnLeaveMultiRoomAnnounce(byte[] payload)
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
        if (ArmCondition.NE) goto B35;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Equality(/* … */);
        System.String.op_Equality(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B7;

    B5:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x25 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B10:
        if (w8 == 0) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B19:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B22:
        // cmp w8, #4
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.WriteLog(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B35;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        MultiLive.MatchingRoom.ResetAnnouncedLeftStateIfRoomChanged(/* … */);
        MultiLive.MatchingRoom.ConsumeLeftCount(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if ((w21 & (1UL << 0)) == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CP.Realtime.Room.RemoveLeftMember(/* … */);
        goto B35;

    B33:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x19 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    protected override void OnLeavePlayer(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B64:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B75;

    B66:
        if (w8 == 0) goto B76;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CP.LogUtility.WriteLog(/* … */);
        CP.Realtime.Room.OnLeavePlayer(/* … */);
        if (x20 == 0) goto B55;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        CallIndirect(x8);

    B55:
        MultiLive.MultiLiveRoomBase.GetRoomStepAsPrimitiveInt(/* … */);
        // cmp w0, #7
        if (ArmCondition.LO) goto B10;
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B73;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B73;
        TailJumpIndirect(x2);

    B73:
        return;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B66;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B67;

    B76:
        UnresolvedCall();
        goto B67;

    B28:
        UnresolvedCall();
    }

    protected override void OnLeaveRoom()
    {
        TailCall(CP.Realtime.Room.OnLeaveRoom);
    }

    protected override void OnLeaveRoomFailed()
    {
        TailCall(CP.Realtime.Room.OnLeaveRoomFailed);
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
        MultiLive.MatchingRoom.ResetAnnouncedLeftStateIfRoomChanged(/* … */);
        MultiLive.MatchingRoom.ConsumeLeftCount(/* … */);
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

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        MultiLive.MultiLiveRoomBase.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnPlayerStatusChanged(string userId, int newStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0xe
        if (ArmCondition.HI) goto B100;
        TailJumpIndirect(x10);
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        TailCall(Sekai.MultiLive.MatchingRoom.CheckPartyFixed);
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B93;

    B10:
        return;
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B93;
        goto B10;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B17;
        CallIndirect(x9);

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B149;
        UnresolvedCall();

    B149:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B10;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B98;
        goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();

    B151:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B98;
        goto B10;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B50;
        CallIndirect(x9);

    B50:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B99;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B54;
        if (x0 == 0) goto B99;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatus(/* … */);

    B54:
        if (x0 == 0) goto B99;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B99;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        return;
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B93;
        goto B10;
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B93;
        goto B10;
        if (x8 == 0) goto B99;
        if (x8 != 0) goto B93;
        goto B10;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B10;

    B93:
        TailJumpIndirect(x3);
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B82;
        CallIndirect(x9);

    B82:
        if ((w8 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();

    B153:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B99;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B99;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B99;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B114;
        CallIndirect(x9);

    B114:
        if ((w8 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();

    B155:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B10;
        TailCall(Sekai.MultiLive.MatchingRoom.MoveToLoadingRoomStep);
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B120;
        CallIndirect(x9);

    B120:
        if ((w8 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();

    B156:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B69;
        CallIndirect(x9);

    B69:
        TailCall(Sekai.MultiLive.MatchingRoom.MoveToLiveRoomStep);
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B128;
        CallIndirect(x9);

    B128:
        if ((w8 & (1UL << 0)) != 0) goto B157;
        UnresolvedCall();

    B157:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B10;

    B98:
        TailJumpIndirect(x2);

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        MultiLive.MultiLiveRoomBase.OnPush(/* … */);
        // cmp w21, #0xbbb
        if (ArmCondition.GT) goto B31;
        // cmp w21, #0xbba
        if (ArmCondition.EQ) goto B34;
        // cmp w21, #0xbbb
        if (ArmCondition.NE) goto B55;
        MultiLive.MatchingRoom.OnResendPlayerStatusRequest(/* … */);
        goto B55;

    B31:
        // cmp w21, #0xbbc
        if (ArmCondition.EQ) goto B54;
        // cmp w21, #0xc12
        if (ArmCondition.NE) goto B55;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B55;

    B5:
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        MultiLive.MatchingRoom.ReleaseMultiPrivateRoom(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B5;
        goto B55;

    B34:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B55;

    B36:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B40;
        MultiLive.MatchingRoom.OnLeaveMultiRoomAnnounce(/* … */);
        // cmp w23, w24
        if (ArmCondition.NE) goto B36;
        goto B55;

    B40:
        UnresolvedCall();
        goto B22;
        goto B42;

    B42:
        // cmp w8, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x21 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CP.LogUtility.LogError(/* … */);
        // cmp w23, w24
        if (ArmCondition.NE) goto B36;
        goto B55;

    B54:
        MultiLive.MatchingRoom.OnKickPlayerAnnounce(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();
        goto B22;

    B57:
        UnresolvedCall();
        goto B22;

    B58:
        UnresolvedCall();
        goto B22;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        goto B22;

    B60:
        UnresolvedCall();
        goto B22;

    B9:
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B22;
        goto B129;
        goto B129;
        goto B129;
        goto B72;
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

    B72:
        UnresolvedCall();
        goto B130;
        // cmp w1, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B84;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B79;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        CP.LogUtility.LogError(/* … */);
        goto B55;

    B82:
        UnresolvedCall();
        UnresolvedCall();
        goto B22;

    B83:
        UnresolvedCall();
        goto B22;

    B84:
        UnresolvedCall();
        goto B22;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        UnresolvedCall();
        goto B130;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        // cmp w1, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B111;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B106;

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        CP.LogUtility.LogError(/* … */);
        goto B55;

    B109:
        UnresolvedCall();
        UnresolvedCall();
        goto B22;

    B110:
        UnresolvedCall();
        goto B22;

    B111:
        UnresolvedCall();
        goto B22;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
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

    B129:

    B130:
        // cmp w8, #1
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
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        CP.LogUtility.LogError(/* … */);
        goto B55;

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

    protected override void OnReceiveInvokeMessageCommand(int invokeMessageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        MultiLive.MultiLiveRoomBase.OnReceiveInvokeMessageCommand(/* … */);
        // cmp w20, #1
        if (ArmCondition.GT) goto B25;
        if (w20 == 0) goto B11;
        // cmp w20, #1
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        TailCall(Sekai.Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus);

    B25:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B27;
        // cmp w20, #4
        if (ArmCondition.NE) goto B21;
        MultiLive.MatchingRoom.CreateRoomResult(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B27:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnRecreateRoom()
    {
        CP.Realtime.Room.OnRecreateRoom(/* … */);
        TailCall(Sekai.MultiLive.MatchingRoom.JoinComplete);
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
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        if (x23 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B5:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B17:
        // cmp w8, #4
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        if (w8 == 0) goto B21;
        CP.LogUtility.WriteLog(/* … */);
        if (w20 != 0) goto B22;

    B20:
        return;

    B21:
        UnresolvedCall();
        CP.LogUtility.WriteLog(/* … */);
        if (w20 == 0) goto B20;

    B22:
        if (x0 == 0) goto B24;
        MultiLive.MyPlayerStatusHandler.ResendPlayerStatus(/* … */);
        return;

    B24:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B26:
        if (w8 == 0) goto B32;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B28:
        if (w8 == 0) goto B34;

    B29:
        CP.LogUtility.WriteLog(/* … */);
        return;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B34:
        UnresolvedCall();
        goto B29;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        MultiLive.MultiLiveRoomBase.OnRoomPropertyChanged(/* … */);
        if (x20 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        MultiLive.MatchingRoom.OnRoomStepChanged(/* … */);

    B6:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnRoomStepChanged(RoomStepType roomStepType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        // cmp w20, #3
        if (ArmCondition.GT) goto B31;
        // cmp w20, #1
        if (ArmCondition.GT) goto B34;
        if (w20 == 0) goto B4;
        // cmp w20, #1
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B41;
        CallIndirect(x9);

    B41:
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.StartMatchingBackgroundProcess);

    B31:
        // cmp w8, #2
        if (ArmCondition.LO) goto B4;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B36;
        // cmp w20, #5
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B23;
        if (x8 != 0) goto B22;
        goto B4;

    B34:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w20, #3
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B23;
        if (x8 != 0) goto B22;
        goto B4;

    B20:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B4;

    B22:
        TailJumpIndirect(x2);

    B36:
        if (x8 == 0) goto B23;
        if (x8 != 0) goto B22;

    B4:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B50:
        MultiLive.MultiLiveRoomBase.OnSwitchMasterClient(/* … */);
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MultiLive.MultiLiveRoomBase.StartMatchingBackgroundProcess(/* … */);

    B12:
        if (x20 == 0) goto B14;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        CallIndirect(x8);

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B23;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B23;
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void PublishRoom(int lobbyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B28;
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMultiLiveLobby(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        MasterMultiLiveLobby.ConvertMultiLiveMatchingModeTypeToMultiLiveModeType(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B38;

    B18:

    B38:
        MultiLive.MultiLiveRoomBase.SetTotalPowerLimit(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B29;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B29;
        CallIndirect(x9);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void ReStartLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if (w0 == 0) goto B7;
        MultiLive.MultiLiveRoomBase.GetMasterMultiLiveLobby(/* … */);
        MultiLive.MatchingRoom.SetupMatchMakeConditions(/* … */);
        if (x20 == 0) goto B19;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        goto B15;

    B7:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B18;

    B13:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);

    B15:
        CallIndirect(x9);

    B16:
        return;

    B17:

    B18:
        TailJumpIndirect(x5);

    B19:
        UnresolvedCall();
    }

    public void ReadyResult(UserMultiLiveClearScoreRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B9:
        UnresolvedCall();
    }

    private void RegistrationFreeMatch()
    {
        MultiLive.MatchingRoom.SetupMatchMakeConditions(/* … */);
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        CallIndirect(x9);
        MultiLive.MatchingRoom.ReportInvalidMatchingIdToSmartBeat(/* … */);
        return;
        goto B4;
        goto B4;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogException(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ReleaseMultiPrivateRoom(byte[] payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if (w0 == 0) goto B13;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MultiLive.MultiLiveRoomBase.StartMatchingBackgroundProcess(/* … */);

    B13:
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void ReportInvalidMatchingIdToSmartBeat(EntryMatchmakeConditionPayload payload)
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
        if (x0 == 0) goto B30;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B35;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B29;
        // cmp x0, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B36;
        MasterMultiLiveLobby.ToStringForSmartBeat(/* … */);
        if (x20 == 0) goto B29;
        // cmp x0, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = System.Environment.StackTrace;
        if (x20 == 0) goto B29;
        // cmp x0, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CP.JsonSerializer.ToJson(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B71;

    B30:
        UnresolvedCall();
        goto B71;

    B31:
        UnresolvedCall();
        goto B71;

    B32:
        UnresolvedCall();
        goto B71;

    B33:
        UnresolvedCall();
        goto B71;

    B34:
        UnresolvedCall();
        goto B71;

    B35:
        UnresolvedCall();
        goto B71;

    B36:
        UnresolvedCall();
        goto B71;

    B37:
        UnresolvedCall();
        goto B71;

    B38:
        UnresolvedCall();
        goto B71;

    B39:
        UnresolvedCall();
        goto B71;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B70;
        UnresolvedCall();
        if (x21 == 0) goto B69;
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B69;
        CallIndirect(x9);
        if (x19 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogException(/* … */);
        return;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ReregistrationFreeMatch()
    {
        MultiLive.MatchingRoom.SetupMatchMakeConditions(/* … */);
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        CallIndirect(x9);
        MultiLive.MatchingRoom.ReportInvalidMatchingIdToSmartBeat(/* … */);
        return;
        goto B4;
        goto B4;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogException(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReserveRoom()
    {
        TailCall(Sekai.MultiLive.MatchingRoom.Create);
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

    public void ResetSelectedMusicProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B9:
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
        if (ArmCondition.NE) goto B6;
        // cmp w8, #0xbb8
        if (ArmCondition.NE) goto B7;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        MultiLive.MatchingRoom.SetupRoomSyncData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        // cmp w20, #0xbb8
        goto B8;

    B6:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B7:
        CP.Realtime.Room.ResponseJoinPostProcess(/* … */);

    B8:
        CP.Realtime.Room.CallJoinPatternProcessInternal(/* … */);
        return;

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        CP.Realtime.Room.InvokeJoinError(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;
    }

    public override void SendLoadingProgress(float progress)
    {
        MultiLive.MultiLiveRoomBase.SendLoadingProgress(/* … */);
        // fcmp s8, s0
        if (ArmCondition.MI) goto B13;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        MultiLive.MultiLiveRoomBase.GetPlayerProperty<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #8
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B14;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatus(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupMatchMakeConditions()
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
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MultiplayCore.CreateMatchingId(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private bool SetupPartySettingCommon()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MultiLive.MatchingRoom.CreatePartyRoomProperty(/* … */);
        MultiLive.MatchingRoom.CreatePlayerProperties(/* … */);
        return Result();
    }

    public bool SetupPrivatePartyMatching(MultiLiveRoomMatchingController.PrivateRoomStartOptions options)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        if (w8 != 0) goto B38;
        if (x8 == 0) goto B8;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MultiLive.MatchingRoom.CreatePartyRoomProperty(/* … */);
        MultiLive.MatchingRoom.CreatePlayerProperties(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    public bool SetupPublicPartyMatching(int masterMultiLiveLobbyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MultiLive.MatchingRoom.CreatePartyRoomProperty(/* … */);
        MultiLive.MatchingRoom.CreatePlayerProperties(/* … */);
        goto B15;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B18;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        // cmp x21, #0
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    public void SetupReserveRoom(int masterMultiLiveLobbyId, LiveRuleType ruleType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.SetupMasterLobby(/* … */);
        MultiLive.MatchingRoom.CreatePartyRoomProperty(/* … */);
        TailCall(Sekai.MultiLive.MatchingRoom.CreatePlayerProperties);
    }

    protected bool SetupRoomSyncData(ref MultiLiveRoomSyncData data, Room.SyncReason reason)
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

    public void SuccessPrepareAPI(string liveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B38;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B38:
        UnresolvedCall();
        goto B36;

    B20:
        UnresolvedCall();
    }

    public override void TakeOver(Room source, MonoBehaviour executor)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        CP.Realtime.Room.TakeOver(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = CP.Realtime.Room.MyPlayer;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.set_RoomId(/* … */);
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        UnresolvedCall();
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        return;

    B6:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidCastException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UnLockJoin(string roomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B17;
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

    public void UnLockJoinPrivateRoom(string roomId)
    {
        TailCall(Sekai.MultiLive.MatchingRoom.UnLockJoin);
    }

    public MultiLiveMatchingRoomAdapter get_Adapter()
    {
        return Result();
    }

    public PlayerStatus get_CurrentMyStatus()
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

    public bool get_IsRoomFull()
    {
        MultiLive.MultiLiveRoomBase.GetPartyMemberCount(/* … */);
        // cmp w0, #4
        return Result();
    }

    public MyPlayerStatusHandler get_MyPlayerStatusHandler()
    {
        return Result();
    }

    public Func<bool> get_OnKicked()
    {
        return Result();
    }

    protected override bool get_WriteMemberLogToFile()
    {
        return Result();
    }

    private void set_MyPlayerStatusHandler(MyPlayerStatusHandler value)
    {
        TailCall(Unresolved);
    }

    public void set_OnKicked(Func<bool> value)
    {
        TailCall(Unresolved);
    }

}
