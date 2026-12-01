// Sekai.Mysekai.Multi.OnlineMysekaiRoom
namespace Sekai.Mysekai.Multi;

class OnlineMysekaiRoom
{
    public OnlineMysekaiRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(CP.Realtime.Room..ctor);
    }

    private void AddLastUseTimelineFixtureData(UseTimelineFixtureResponsePayload data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public override void DestroyNetworkObject(int viewId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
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

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void DestroySpawnedNetworkNPCObject()
    {
        TailCall(Sekai.Mysekai.Multi.RoomBase.DestroySpawnedNetworkObject);
    }

    public void DestroySpawnedNetworkObjectByOtherUser()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x20 == 0) goto B47;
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
        if (x0 == 0) goto B43;
        goto B13;

    B12:
        if (x20 == 0) goto B43;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B44;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        Mysekai.Multi.RoomBase.DestroySpawnedNetworkObject(/* … */);
        goto B12;

    B30:
        if (x21 == 0) goto B38;

    B31:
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

    B38:
        if (x20 != 0) goto B48;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        Mysekai.AvatarDataStore.DisposeNPCAll(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B31;
        goto B38;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UseTimelineFixtureResponsePayload GetLastUseTimelineFixtureData(string uid, int slotId)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
    {
        // Generated implementations: 1, 16 bytes total.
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
        if (x21 == 0) goto B13;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.UserDataManager.GetMusicPlayFixtureSetting);

    B6:
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B15;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiMusicPlayFixtureSetting>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B15:
        return Result();

    B13:
        UnresolvedCall();
    }

    public MysekaiNPCAvatarAITalkPayloadDictionary GetMysekaiNPCAvatarAITalkPayloadDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        return Result();

    B14:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public NPCFixtureTimelineOccuredPayload GetNPCFixtureTimelineOccuredPayload(NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B10;
        if (x20 == 0) goto B11;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private NPCFixtureTimelineOccuredPayloadDictionary GetNPCFixtureTimelineOccuredPayloadDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public Dictionary<int, int> GetNpcPlace()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiPhotoModeTripodSyncData GetPhotoModeTripodSyncData(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public PlayerFixtureTimelineOccuredPayload GetPlayerFixtureTimelineOccuredPayload(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public PlayerInfoData GetPlayerInfo(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x21 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B19;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x20 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B14;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x20 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool HasLastUseTimelineFixtureData(string uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public bool HasLastUseTimelineFixtureData(string uid, int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public bool HasNpcSpawned(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        CP.Realtime.Room.GetPlayer(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B16:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool HasVisiblePlayer(string playerId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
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
        UnresolvedCall();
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
        Mysekai.Multi.RoomBase.Initialize(/* … */);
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
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        TailCall(CP.Realtime.Room.RegisterMessageReceiver);
    }

    public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, Vector3 position, Quaternion rotation, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetNPCAvatarAssetBandleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.Int64.ToString(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.Multi.RoomBase.InstantiateNetworkObject(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.Multi.OnlineMysekaiRoom.InstantiateNPCNetworkObject);
    }

    public void InstantiatePlayerNetworkObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.Multi.RoomBase.InstantiateNetworkObject(/* … */);
        return;
    }

    private void MarkAITalkDataDictionarySent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = System.DateTime.Now;
        if (x0 != 0) goto B6;
        goto B19;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = System.DateTime.Now;
        if (x0 == 0) goto B19;

    B6:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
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
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnEnterPlayer(string userId)
    {
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B2:
        return;
    }

    protected override void OnLeavePlayer(string userId)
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

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B44;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        _ = Mysekai.MysekaiMultiplayController.MysekaiUserName;
        if (x22 == 0) goto B44;
        Mysekai.MysekaiMultiplayPlayerController.OnLeaveOwnerNotice(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x22 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI(/* … */);

    B17:
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B21:
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B41;
        if (x0 == 0) goto B42;
        Mysekai.Multi.MysekaiMultiplayNPCController.IsPlayerTalkingToNpc(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        Mysekai.NPCAvatarPresenter.SetEnableSyncTransformRotate(/* … */);
        goto B28;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        Mysekai.Multi.OnlineMysekaiRoom.RemoveLastUseTimelineFixtureData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        Mysekai.Multi.MysekaiMultiplayNPCController.ForceRemoveTalkingNPCData(/* … */);
        return;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x20 == 0) goto B21;
        if (ArmCondition.LT) goto B20;
        Diarkis.Lib.Packet.Slice(/* … */);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        System.String.op_Inequality(/* … */);
        Mysekai.Multi.RoomBase.DestroySpawnedNetworkObject(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B15;

    B9:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w22 == 0) goto B13;
        if (x21 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B15;

    B13:
        if (x21 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B15:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B19:
        CP.Realtime.Room.ExecuteOnLeavePlayerHandler(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void OnMessageReceiveAllNPCWarpAndDestroy(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B12:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnMessageReceiveAllNPCWarpImmediatelyAndDestroy(ref MessagePacketData receiveData)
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
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.Multi.NpcLeavePayload.LeaveType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B34;
        goto B43;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B34;

    B43:
        Mysekai.Multi.MysekaiMultiplayNPCController.NoticeLeave(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B44;
        goto B34;

    B24:
        UnresolvedCall();
        _ = Mysekai.Multi.NpcLeavePayload.LeaveType;
        UnresolvedCall();
        if (x19 == 0) goto B34;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B27:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;

    B44:
        Mysekai.Multi.MysekaiMultiplayNPCController.ShowNpcWarpEffectAllImmediately(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.Multi.MysekaiMultiplayRoomController.DestroySpawnedNpcImmediately(/* … */);

    B45:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMessageReceiveChat(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B7;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMessageReceiveMysekaiRoomMigrate(ref MessagePacketData receiveData)
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Diarkis.Modules.Room.Move(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private void OnMessageReceiveNPCEmotion(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B9;
        if ((w21 & (1UL << 8)) != 0) goto B7;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        goto B8;

    B7:
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);

    B8:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnMessageReceiveNPCFixtureTimelineCancelOccured(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnMessageReceiveNPCPhotoShotCall(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.IsInFixtureTimeline;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B10;
        if (x10 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.LO) goto B10;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B11;

    B10:
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        if (x8 == 0) goto B15;

    B11:
        if (x0 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        Mysekai.PhotoShotLowerState.PlayRemoteCall(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnMessageReceiveNPCStateChanges(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnMessageReceiveNPCTalkDataChanges(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnMessageReceiveNPCTalkEndRequest(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    private void OnMessageReceiveNPCTalkRequest(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    private void OnMessageReceiveNPCTalkResponse(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if ((x20 & (1UL << 32)) == 0) goto B12;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.Multi.MysekaiMultiplayNPCController.RotateNpcTowardTalkingPlayer(/* … */);

    B12:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;

    B13:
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

    private void OnMessageReceivePlayerGimmickTimelineOcuured(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    private void OnMessageReceiveStamp(ref MessagePacketData receiveData)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    private void OnMessageReceiveUseRoomDoor(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnMessageReceiveUseTimelineFixtureRequest(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        Mysekai.Multi.OnlineMysekaiRoom.HasLastUseTimelineFixtureData(/* … */);
        if (w0 == 0) goto B8;
        Mysekai.Multi.OnlineMysekaiRoom.GetLastUseTimelineFixtureData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B11:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnMessageReceiveUseTimelineFixtureResponse(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.Multi.OnlineMysekaiRoom.HasLastUseTimelineFixtureData(/* … */);
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.ExistsPlayer(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B10;
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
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
        Mysekai.Multi.RoomBase.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B104;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B9;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B15;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B104;
        Mysekai.Multi.MysekaiMultiplayNPCController.OnReceiveNPCTalkDataChanges(/* … */);

    B15:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B27;
        if (x19 == 0) goto B104;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B104;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B27;
        goto B26;

    B24:
        if (x8 == 0) goto B27;

    B26:
        CallIndirect(x9);

    B27:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B35;
        if (x19 == 0) goto B104;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B104;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        CallIndirect(x9);

    B35:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B40;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B40;
        CallIndirect(x9);

    B40:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B45;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B45;
        CallIndirect(x9);

    B45:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B108;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B104;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B108;
        CallIndirect(x9);

    B108:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B69;
        if (x19 == 0) goto B104;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B104;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B69;
        Mysekai.Multi.OnlineMysekaiRoom.GetNPCFixtureTimelineOccuredPayloadDictionary(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B69;
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        if (x22 == 0) goto B104;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.NE) goto B69;
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        if (x22 == 0) goto B104;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        if (x10 == 0) goto B67;
        if (x9 == 0) goto B67;
        if (x11 == 0) goto B69;
        CallIndirect(x8);
        goto B69;

    B67:
        if (x11 == 0) goto B69;
        CallIndirect(x8);

    B69:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B77;
        if (x19 == 0) goto B104;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B104;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        if (x25 == 0) goto B77;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);

    B77:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B84;
        if (x19 == 0) goto B104;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B104;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B84;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B84;
        CallIndirect(x9);

    B84:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B97;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B97;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B121;
        // cmp w8, #1
        if (ArmCondition.NE) goto B121;
        if ((w24 & (1UL << 0)) == 0) goto B93;
        if (x8 == 0) goto B121;
        CallIndirect(x9);
        goto B121;

    B93:
        if (x8 == 0) goto B121;
        CallIndirect(x9);

    B121:
        if ((w24 & (1UL << 0)) == 0) goto B97;
        Mysekai.Multi.OnlineMysekaiRoom.RemoveLastUseTimelineFixtureData(/* … */);

    B97:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B123;
        // cmp w8, #1
        if (ArmCondition.NE) goto B123;
        if (x20 == 0) goto B123;
        if (x19 == 0) goto B104;
        if (x0 == 0) goto B104;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);

    B123:
        return;

    B104:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        // Generated implementations: 1, 228 bytes total.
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
        // cmp w22, w8
        if (ArmCondition.HI) goto B12;
        // cmp w22, #0x14
        if (ArmCondition.EQ) goto B25;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B6;
        // cmp w22, w8
        if (ArmCondition.NE) goto B24;

    B6:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B63;

    B8:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        CP.Realtime.Room.OnNetworkObjectInstatiateInternal(/* … */);
        // cmp w20, w21
        if (ArmCondition.NE) goto B8;
        goto B63;

    B12:
        // cmp w22, w8
        if (ArmCondition.HI) goto B22;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B28;
        // cmp w22, w8
        if (ArmCondition.NE) goto B24;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B63;
        goto B18;

    B17:
        // cmp w20, w21
        if (ArmCondition.EQ) goto B63;

    B18:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        goto B17;

    B22:
        // cmp w22, w8
        if (ArmCondition.EQ) goto B39;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B63;

    B24:
        Mysekai.Multi.RoomBase.OnPush(/* … */);
        goto B63;

    B25:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        CP.Realtime.Room.set_RoomId(/* … */);

    B27:
        UnresolvedCall();
        goto B63;

    B28:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B63;
        goto B31;

    B30:
        // cmp w20, w21
        if (ArmCondition.EQ) goto B63;

    B31:
        if (x0 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B69;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B72;
        CP.Realtime.NetworkView.OnPush<__Il2CppFullySharedGenericType>(/* … */);
        goto B30;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x0 == 0) goto B75;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #6
        if (ArmCondition.NE) goto B52;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B78;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B79;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B52;
        CallIndirect(x9);

    B52:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x22 != 0) goto B61;
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B61:
        if (x19 == 0) goto B77;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();
        goto B125;

    B65:
        UnresolvedCall();
        goto B125;

    B66:
        UnresolvedCall();
        goto B125;

    B67:
        UnresolvedCall();
        goto B125;

    B68:
        UnresolvedCall();
        goto B125;

    B69:
        UnresolvedCall();
        goto B125;

    B70:
        UnresolvedCall();
        goto B125;

    B71:
        UnresolvedCall();
        goto B125;

    B72:
        UnresolvedCall();
        goto B125;

    B73:
        UnresolvedCall();
        goto B125;

    B74:
        UnresolvedCall();
        goto B125;

    B75:
        UnresolvedCall();
        goto B125;

    B76:
        UnresolvedCall();
        goto B125;

    B77:
        UnresolvedCall();
        goto B125;

    B78:
        UnresolvedCall();
        goto B125;

    B79:
        UnresolvedCall();
        goto B125;

    B80:
        UnresolvedCall();
        goto B125;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B126;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B123;
        UnresolvedCall();

    B123:
        CP.LogUtility.LogException(/* … */);
        goto B63;

    B124:
        UnresolvedCall();
        UnresolvedCall();

    B125:
        UnresolvedCall();

    B126:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnRejoinRoom()
    {
        UnresolvedCall();
        CP.Realtime.Room.RestoreMyNetworkObjects(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        Mysekai.Multi.RoomBase.OnResponse(/* … */);
        // cmp w22, w8
        if (ArmCondition.NE) goto B3;
        // cmp w21, #1
        if (ArmCondition.NE) goto B4;
        TailJumpIndirect(x4);

    B3:
        return;

    B4:
        CP.Realtime.Room.Reset(/* … */);
        TailCall(CP.Realtime.Room.ExecuteOnRoomSyncErrorHandler);
    }

    protected override void OnRestorePlayer(string userId)
    {
        CP.Realtime.Room.OnRestorePlayer(/* … */);
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected override void OnRoomSyncComplete()
    {
        CP.Realtime.Room.OnRoomSyncComplete(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void OnRoomSyncError()
    {
        CP.Realtime.Room.OnRoomSyncError(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public override void Rejoin()
    {
        // Generated implementations: 1, 64 bytes total.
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

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.SetupSendDataCurrentAll(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B44;
        if (x22 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B30;
        if (x10 == 0) goto B30;
        if (x11 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);

    B30:
        if (x8 == 0) goto B37;
        if (x21 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B37;
        if (x0 == 0) goto B37;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        return;

    B37:
        UnresolvedCall();
    }

    public void RemoveLastUseTimelineFixtureData(string userId)
    {
        // Generated implementations: 1, 20 bytes total.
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
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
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
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B21;
        Mysekai.FixtureController.SetActionSlot(/* … */);
        goto B5;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B37;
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveNPCAITalkData(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.DateTime.Now;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        if (w8 == 0) goto B16;
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        if (ArmCondition.PL) goto B17;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        if (ArmCondition.MI) goto B11;

    B17:
        Mysekai.Multi.OnlineMysekaiRoom.SendAITalkDataDictionary(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public UniTask<bool> RequestSyncRoom(Room.RoomSyncType syncType, CancellationToken ct)
    {
        // Async MoveNext: 1220 bytes, 68 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1312 bytes total.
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
        UnresolvedCall();
        return Result();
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
        goto B13;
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

    private void ScheduleAITalkDataTrailingSend()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B4:
        return;
    }

    private void SendAITalkDataDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        Mysekai.Multi.OnlineMysekaiRoom.MarkAITalkDataDictionarySent(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTaskVoid SendAITalkDataTrailingAsync()
    {
        // Async MoveNext: 1668 bytes, 109 blocks, 42 conditional branches.
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.Multi.OnlineMysekaiRoom.SendAITalkDataDictionary x1
        // Async call: System.DateTime.get_Now x1
        // Async call: System.DateTime.op_Subtraction x1
        // Async call: System.Math.Max x1
        // Async call: System.String.op_Inequality x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: System.TimeSpan.get_TotalSeconds x1
        // Generated implementations: 2, 1680 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SendAllNPCWarpAndDestroy()
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    public void SendAllNpcWarpImmediatelyAndDestroy(NpcLeavePayload npcLeavePayload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendMessage(/* … */);
        return;
    }

    public void SendAvatarVisible(bool isVisible)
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

    public void SendChangeRoomBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        Mysekai.MysekaiBGMSelectUtility.ConvertMusicPlaySettingsToFixtureSettingList(/* … */);
        if (x20 == 0) goto B5;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        return;

    B5:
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

    public void SendLastUseTimelineFixtureRequest(string userId, string uid, int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendLastUseTimelineFixtureResponse(string userId, string uid, int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendMysekaiRoomMigrate(string roomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendNPCAITalkData(int characterId, NPCAvatarAITalkDataPayload data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        if (x21 == 0) goto B9;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 != 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B36:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = System.DateTime.Now;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        if (w8 == 0) goto B10;
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        if (ArmCondition.PL) goto B43;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        if (ArmCondition.MI) goto B39;

    B43:
        Mysekai.Multi.OnlineMysekaiRoom.SendAITalkDataDictionary(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SendNPCFixtureTimelineLoopEndOccuredMessage(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B14;
        Mysekai.Multi.OnlineMysekaiRoom.GetNPCFixtureTimelineOccuredPayloadDictionary(/* … */);
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B5:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void SendNPCFixtureTimelineOccuredMessage(string assetBundleName, string assetName, MysekaiUniqueID fixtureUniqueId, int[] characterIds, List<FixtureNpcActionLocateData> fixtureNpcActionLocateData, NPCAvatarAITalkDataPayload npcAvatarAITalkDataPayload, bool isImmediatelyPlayTimeline)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        Mysekai.Multi.OnlineMysekaiRoom.GetNPCFixtureTimelineOccuredPayloadDictionary(/* … */);
        if (x0 != 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B28;
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x24 != 0) goto B30;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 != 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B21:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        Mysekai.Multi.OnlineMysekaiRoom.MarkAITalkDataDictionarySent(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public void SendNPCStateChangesMessage(string userId, int characterId, NPCActionStateType stateType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendNPCTalkDataChangedPayload(int[] talkIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void SendNPCTalkDataMessage(string userId, int[] talkIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendNPCTalkEndRequest(string userId, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendNPCTalkRequest(string userId, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendNPCTalkResponse(string userId, int characterId, bool talkableNpc)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 != 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B2;

    B4:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendNpcEmoticon(int characterId, string emotionName, bool isHideEmoticon, bool isPlaySE = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B4:
        return;
    }

    public void SendNpcPhotoShotCall(int characterId, Vector3 cameraPosition, int seqNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B4;
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B4:
        return;
    }

    public void SendNpcPlace(int characterId, int place)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B12;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SendNpcSpawnFlagPayload(int characterId, bool npcSpawnFlag, bool showsEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SendNpcSpawnFlagsPayload(int[] characterIds, bool npcSpawnFlag, bool showsEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B12:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void SendPlayerActionState(PlayerActionState state)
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

    public void SendPlayerActionState(int id)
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

    public void SendPlayerActionSubState(PlayerActionState state)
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

    public void SendPlayerAvatarUpdated()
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
        if (x0 == 0) goto B34;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B34;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B34;
        if (x22 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B41;

    B40:

    B41:
        if (x20 == 0) goto B34;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B46;

    B45:

    B46:
        if (x20 == 0) goto B34;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B50;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B51;

    B50:

    B51:
        if (x20 == 0) goto B34;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B56;

    B55:

    B56:
        if (x20 == 0) goto B34;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public void SendPlayerFixtureTimelineLoopEndOccuredMessage(string userId, string fixtureUniqueId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void SendPlayerFixtureTimelineOccuredMessage(string userId, string assetBundleName, FixturePlayerActionLocateData fixturePlayerActionLocateData, MysekaiUniqueID fixtureUniqueId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void SendPlayerGimmickFixtureOccuredMessage(string userId, MysekaiUniqueID fixtureUniqueId, string triggerName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B4;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SendPlayerPhotoModeTripodMessage(bool isActive, string userId, Vector3 position, Vector3 rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void SendPlayerPlace(MysekaiSiteType place)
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

    public void SendPlayerStatusIconType(PlayerPropertyConst.PlayerStatusIconType playerStatusIconType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B10;
        CallIndirect(x8);

    B5:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CP.Realtime.Room.SendPlayerProperty(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SendStamp(int stampId)
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    public void SendTimelineFixtureCancel(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        UnresolvedCall();
        Mysekai.Multi.OnlineMysekaiRoom.SendNPCFixtureTimelineLoopEndOccuredMessage(/* … */);
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SendToActionPeer(string userId, PeerMessageData.MessageType messageType, bool reliable = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendUpdateMysekaiSiteLayout(int mysekaiSiteId)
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

    public void SendUseRoomDoor(int siteId, bool isOpen)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SetPlayerStateSyncEnabled(bool enabled)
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
        // cmp w8, w20
        if (ArmCondition.EQ) goto B21;
        if (w20 == 0) goto B21;
        if (x0 == 0) goto B25;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        goto B7;

    B18:
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        goto B7;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B31;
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

    private bool ShouldRotateNpcOnTalkResponse(NpcTalkResponsePayload payload)
    {
        if ((x2 & (1UL << 32)) != 0) goto B2;
        return Result();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        return Result();
    }

    public bool get_IsSyncPlayer()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 2.
}
