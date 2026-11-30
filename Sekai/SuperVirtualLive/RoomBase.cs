// Sekai.SuperVirtualLive.RoomBase
namespace Sekai.SuperVirtualLive;

class RoomBase
{
    public RoomBase()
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

    public void ChangePlace(PlayerPropertyConst.Place place)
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

    public bool CheckPlayerFlag(Player player, int checkFlag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool CheckRoomFlag(int checkFlag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    protected void ClearAvatarProperties(Player player)
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B27;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x0 == 0) goto B32;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B34;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B35;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B36;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B63;

    B26:
        UnresolvedCall();
        goto B63;

    B27:
        UnresolvedCall();
        goto B63;

    B28:
        UnresolvedCall();
        goto B63;

    B29:
        UnresolvedCall();
        goto B63;

    B30:
        UnresolvedCall();
        goto B63;

    B31:
        UnresolvedCall();
        goto B63;

    B32:
        UnresolvedCall();
        goto B63;

    B33:
        UnresolvedCall();
        goto B63;

    B34:
        UnresolvedCall();
        goto B63;

    B35:
        UnresolvedCall();
        goto B63;

    B36:
        UnresolvedCall();
        goto B63;

    B37:
        UnresolvedCall();
        goto B63;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        CP.LogUtility.LogException(/* … */);
        return;

    B62:
        UnresolvedCall();
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void ClearCallbacks()
    {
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

    protected void Create(Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        if (x22 == 0) goto B12;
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
        // cmp w24, #4
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B12:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B20;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B20;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B18;

    B12:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B20;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B20;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        goto B19;

    B17:

    B18:

    B19:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public AvatarInfoData GetAvatarInfo(Player player)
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
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public PlayerInfoData GetPlayerInfo(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B13;
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public int GetPrivateMemberCountInLive()
    {
        // Generated implementations: 1, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;
        if (x0 == 0) goto B8;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetPrivateRoomNumber()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetScheduleId()
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B3;

    B2:
        return Result();

    B3:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    public void InvokeError()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public bool IsPurePrivateRoomMember(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #1
        // ccmp w8, #1, #0, eq
        return Result();

    B5:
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

    protected override void JoinRandomOrCreate(SearchMatchmakeConditionPayload searchCondition, Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x21 == 0) goto B16;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MultiplayCore.CreateMatchingId(/* … */);
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        // cmp w22, #0
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnCreateRoom()
    {
        return;
    }

    protected override void OnCreateRoomFailed()
    {
        return;
    }

    protected override void OnCustomMemberJoinInternal(byte[] msg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s9
        if (ArmCondition.LE) goto B9;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B13;

    B9:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B11:
        CP.Realtime.Room.GetPushedPlayer(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.Player.ImportSyncData(/* … */);
        CP.Realtime.Room.ExecuteOnEnterPlayerHandler(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B38;

    B15:
        UnresolvedCall();
        goto B38;

    B16:
        UnresolvedCall();
        goto B38;

    B17:
        UnresolvedCall();
        goto B38;

    B18:
        UnresolvedCall();
        goto B38;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogException(/* … */);
        goto B13;

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnLeaveRoom()
    {
        return;
    }

    protected override void OnLeaveRoomFailed()
    {
        return;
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
        if (x21 == 0) goto B55;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B16;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B14:
        SuperVirtualLive.RoomBase.GetAvatarInfo(/* … */);
        if (x8 == 0) goto B16;
        CallIndirect(x9);

    B16:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B22;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B22;
        CallIndirect(x9);

    B22:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B28;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        CallIndirect(x9);

    B28:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B34;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        CallIndirect(x9);

    B34:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B39;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B39;
        CallIndirect(x9);

    B39:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B44;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B44;
        CallIndirect(x9);

    B44:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B49;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B49;
        CallIndirect(x9);

    B49:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B54;
        if (x19 == 0) goto B55;
        if (x0 == 0) goto B55;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B54;
        CallIndirect(x9);

    B54:
        return;

    B55:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnPush(/* … */);
        // cmp w21, #0x672
        if (ArmCondition.EQ) goto B11;
        // cmp w21, #0x668
        if (ArmCondition.EQ) goto B11;
        // cmp w21, #0x5dd
        if (ArmCondition.NE) goto B10;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B7;

    B10:
        return;

    B11:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B10;

    B13:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B13;
        goto B10;

    B17:
        UnresolvedCall();
        goto B37;

    B18:
        UnresolvedCall();
        goto B37;

    B19:
        UnresolvedCall();
        goto B37;

    B20:
        UnresolvedCall();
        goto B37;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B38;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);
        return;

    B36:
        UnresolvedCall();
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnRejoinRoom()
    {
        UnresolvedCall();
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        CP.Realtime.Room.RestoreMyNetworkObjects(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailCall(Sekai.SuperVirtualLive.RoomBase.SendReJoinAfter);
    }

    protected override void OnRejoinRoomFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnResponse(/* … */);
        // cmp w21, #0x654
        if (ArmCondition.HI) goto B9;
        // cmp w21, #0x5f0
        if (ArmCondition.HI) goto B12;
        // cmp w8, #2
        if (ArmCondition.LO) goto B21;
        // cmp w21, #0x5e6
        if (ArmCondition.EQ) goto B21;
        // cmp w21, #0x5f0
        if (ArmCondition.NE) goto B24;
        // cmp w22, #1
        if (ArmCondition.NE) goto B29;
        goto B28;

    B9:
        // cmp w21, #0x67c
        if (ArmCondition.HI) goto B16;
        if (ArmCondition.EQ) goto B19;
        goto B24;

    B12:
        // cmp w21, #0x636
        if (ArmCondition.EQ) goto B25;
        // cmp w21, #0x640
        if (ArmCondition.EQ) goto B27;
        // cmp w21, #0x654
        if (ArmCondition.NE) goto B24;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        CP.Realtime.Room.ExecuteOnEmptyRoomCreatedHandler(/* … */);
        goto B24;

    B16:
        // cmp w8, #0xdac
        if (ArmCondition.EQ) goto B19;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B25;
        // cmp w21, w8
        if (ArmCondition.NE) goto B24;

    B19:
        // cmp w22, #1
        if (ArmCondition.NE) goto B26;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        goto B23;

    B21:
        // cmp w22, #1
        if (ArmCondition.NE) goto B26;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        // cmp w21, #0x5dc

    B23:
        CallIndirect(x9);

    B24:
        return;

    B25:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B24;

    B26:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B27:

    B28:
        TailJumpIndirect(x4);

    B29:
        CP.Realtime.Room.Reset(/* … */);
        TailCall(CP.Realtime.Room.ExecuteOnRoomSyncErrorHandler);
    }

    protected override void OnRestorePlayer(string userId)
    {
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;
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
        TailCall(Sekai.SuperVirtualLive.RoomBase.SetupMasterData);
    }

    protected override void OnRoomSyncError()
    {
        return;
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        CP.Realtime.Room.OnSwitchMasterClient(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void ParsePlayerInfo(byte[] payload, uint status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.NE) goto B18;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.GetPushedPlayer(/* … */);
        if ((w25 & (1UL << 0)) == 0) goto B5;
        CP.Realtime.Room.UpdateMasterClient(/* … */);

    B5:
        if (x20 == 0) goto B22;
        CP.Realtime.Player.ImportSyncData(/* … */);
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        CP.Realtime.Room.CreateNetworkObject(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B9;

    B10:
        if (x8 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B14:
        if (x8 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        CP.Realtime.Room.ExecuteOnRestorePlayerHandler(/* … */);

    B18:
        if (x8 == 0) goto B39;

    B19:
        // cmp w9, #1
        if (ArmCondition.NE) goto B21;

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B41;

    B23:
        UnresolvedCall();
        goto B41;

    B24:
        UnresolvedCall();
        goto B41;

    B25:
        UnresolvedCall();
        goto B41;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogException(/* … */);
        if (x8 != 0) goto B19;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void PlyerPropertyChanged(byte[] msg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        CP.Realtime.Room.GetPushedPlayer(/* … */);
        if (x0 == 0) goto B12;
        CP.Realtime.Player.UnpackProperty(/* … */);
        if (x8 == 0) goto B13;
        CP.Realtime.Room.ExecuteOnRestorePlayerHandler(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearChangeProps(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
        goto B28;

    B12:
        UnresolvedCall();
        goto B28;

    B13:
        UnresolvedCall();
        goto B28;

    B14:
        UnresolvedCall();
        goto B28;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogException(/* … */);
        return;

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Rejoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SuperVirtualLive.RoomBase.SetupRejoinProp(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetRoomSyncType(/* … */);
        TailJumpIndirect(x4);
    }

    protected override void RequestPlayerInfo(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.NE) goto B7;
        // cmp w21, #0x5e6
        if (ArmCondition.HI) goto B8;
        // cmp w8, #0xa
        if (ArmCondition.HI) goto B13;
        // tst w8, w9
        if (ArmCondition.NE) goto B12;
        goto B13;

    B7:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B8:
        // cmp w8, #2
        if (ArmCondition.LO) goto B11;
        // cmp w21, #0x65e
        if (ArmCondition.EQ) goto B12;
        // cmp w21, w8
        if (ArmCondition.NE) goto B13;

    B11:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        // cmp w21, w8
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SetupRoomSyncData(/* … */);
        CP.Realtime.Room.set_RoomId(/* … */);
        goto B14;

    B12:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        // cmp w21, #0x5dd
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SetupRoomSyncData(/* … */);
        CP.Realtime.Room.set_RoomId(/* … */);
        goto B14;

    B13:
        CP.Realtime.Room.ResponseJoinPostProcess(/* … */);

    B14:
        CP.Realtime.Room.CallJoinPatternProcessInternal(/* … */);
        return;
    }

    protected override void RoomSynced(byte[] msg, Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B5;
        // cmp w21, #1
        if (ArmCondition.NE) goto B6;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SetupRoomSyncData(/* … */);
        goto B6;

    B5:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.Realtime.Room.set_RoomId(/* … */);
        CP.Realtime.Room.SetupRoomSyncData(/* … */);

    B6:
        CP.Realtime.Room.ExecuteOnRoomSyncCompleteHandler(/* … */);
        return;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogException(/* … */);
        return;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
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

    protected void SendCustomMove(uint cmd, byte[] payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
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

    public void SendReJoinAfter(string roomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #4
        if (x22 == 0) goto B14;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B13;

    B11:
        TailCall(CP.Realtime.Room.ExecuteOnJoinRoomFailedHandler);

    B12:

    B13:
        CallIndirect(x8);
        return;

    B14:
        UnresolvedCall();
    }

    protected bool SetupMasterData(int virtualLiveId, int virtualLiveScheduleId)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        if (w21 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x19 == 0) goto B12;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.NE) goto B13;
        if (x21 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B17;
        goto B20;

    B11:
        if (x19 != 0) goto B6;

    B12:
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B19;
        goto B20;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B17:
        goto B19;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B19:
        return Result();

    B20:
        return Result();
    }

    public void SetupMasterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    protected void SetupPropertiesForMove()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.SetupSendDataCurrentAll(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.SetupSendDataCurrentAll(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupRejoinProp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.SetupSendDataCurrentAll(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void UnLockJoin(string roomId, int privateRoomNumber, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B17;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B17;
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

    public void UpdatePlayerFlag(int setFlag, bool immediateSelf = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.AddFlag(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateRoomFlag(int setFlag, bool immediateSelf = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.AddFlag(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateSingleIdProperty(string key, bool data)
    {
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B4:
        UnresolvedCall();
    }

    public void UpdateSingleIdProperty(string key, int id)
    {
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B4:
        UnresolvedCall();
    }

    protected void VirtualLiveJoinRandomCustom(byte[] message, Room.RoomSyncType syncType, bool isCheerful)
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
        // cmp w20, #0
        TailJumpIndirect(x5);

    B10:
        UnresolvedCall();
    }

    public string get_CachedRoomName()
    {
        return Result();
    }

    public RoomBase.MatchingStep get_CurrentStep()
    {
        return Result();
    }

    public bool get_IsBeginnerLive()
    {
        return Result();
    }

    public bool get_IsPrivateRoomPublished()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        return Result();

    B8:
        UnresolvedCall();
    }

    public PlayerPropertyConst.JoinRoute get_JoinRoute()
    {
        return Result();
    }

    public MasterVirtualLive get_MasterVirtualLive()
    {
        return Result();
    }

    public MasterVirtualLiveBeginnerSchedule get_MasterVirtualLiveBeginnerSchedule()
    {
        return Result();
    }

    public MasterVirtualLiveSchedule get_MasterVirtualLiveSchedule()
    {
        return Result();
    }

    public bool get_MyPlayerIsPurePrivateRoomMember()
    {
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #1
        // ccmp w8, #1, #0, eq
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public Action get_OnError()
    {
        return Result();
    }

    public Action<string, AvatarInfoData> get_OnPlayerChangeAvatar()
    {
        return Result();
    }

    public Action<string, PlayerPropertyConst.Place> get_OnPlayerChangePlace()
    {
        return Result();
    }

    public Action<NetworkObject> get_OnPlayerDestroyed()
    {
        return Result();
    }

    public Action<NetworkObject, GameObject> get_OnPlayerInstantiated()
    {
        return Result();
    }

    public Action<Player> get_OnPlayerRestored()
    {
        return Result();
    }

    public Action<CarnivalAnnoucePayload> get_OnReceiveAnnounce()
    {
        return Result();
    }

    public Action get_OnRejoin()
    {
        return Result();
    }

    public Action get_OnRejoinFailed()
    {
        return Result();
    }

    public Action get_OnRequireAnnounceOwner()
    {
        return Result();
    }

    public Action<string, MasterAvatarMotion> get_OnUpdateAvatarMotion()
    {
        return Result();
    }

    public Action<string, NavigationPropertyConst.AreaType> get_OnUpdateCurrentArea()
    {
        return Result();
    }

    public Action<string, int, bool> get_OnUpdateLeftPenlight()
    {
        return Result();
    }

    public Action<string, int, bool> get_OnUpdateRightPenlight()
    {
        return Result();
    }

    public Action<string, int> get_OnUpdateSittingBench()
    {
        return Result();
    }

    public Action<string, bool> get_OnUpdateSittingSlide()
    {
        return Result();
    }

    public Action<string, int> get_OnUpdateSittingSwing()
    {
        return Result();
    }

    public RoomBase.PrivateRoomBehaviour get_PrivateRoomJoinBehaviour()
    {
        return Result();
    }

    public RoomPropertyConst.RoomEnterType get_RoomEnterType()
    {
        return Result();
    }

    protected void set_CachedRoomName(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_CurrentStep(RoomBase.MatchingStep value)
    {
        return;
    }

    protected void set_IsBeginnerLive(bool value)
    {
        return;
    }

    protected void set_JoinRoute(PlayerPropertyConst.JoinRoute value)
    {
        return;
    }

    protected void set_MasterVirtualLive(MasterVirtualLive value)
    {
        TailCall(Unresolved);
    }

    protected void set_MasterVirtualLiveBeginnerSchedule(MasterVirtualLiveBeginnerSchedule value)
    {
        TailCall(Unresolved);
    }

    protected void set_MasterVirtualLiveSchedule(MasterVirtualLiveSchedule value)
    {
        TailCall(Unresolved);
    }

    public void set_OnError(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangeAvatar(Action<string, AvatarInfoData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangePlace(Action<string, PlayerPropertyConst.Place> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerDestroyed(Action<NetworkObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerInstantiated(Action<NetworkObject, GameObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerRestored(Action<Player> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveAnnounce(Action<CarnivalAnnoucePayload> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRejoin(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRejoinFailed(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRequireAnnounceOwner(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateAvatarMotion(Action<string, MasterAvatarMotion> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateCurrentArea(Action<string, NavigationPropertyConst.AreaType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateLeftPenlight(Action<string, int, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateRightPenlight(Action<string, int, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateSittingBench(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateSittingSlide(Action<string, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateSittingSwing(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    protected void set_PrivateRoomJoinBehaviour(RoomBase.PrivateRoomBehaviour value)
    {
        return;
    }

    protected void set_RoomEnterType(RoomPropertyConst.RoomEnterType value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 2.
}
