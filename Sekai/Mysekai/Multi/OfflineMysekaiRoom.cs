// Sekai.Mysekai.Multi.OfflineMysekaiRoom
namespace Sekai.Mysekai.Multi;

class OfflineMysekaiRoom
{
    public OfflineMysekaiRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(CP.Realtime.Room..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(CP.Realtime.Room..ctor);
    }

    public void DestroySpawnedNetworkNPCObject()
    {
        return;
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
        if (x0 == 0) goto B44;
        if (x20 == 0) goto B44;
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
        if (x0 == 0) goto B40;
        goto B13;

    B12:
        if (x20 == 0) goto B40;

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
        if (x20 == 0) goto B42;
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
        if (x0 == 0) goto B41;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        Mysekai.Multi.RoomBase.DestroySpawnedNetworkObject(/* … */);
        goto B12;

    B30:
        if (x20 == 0) goto B38;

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
        if (x19 != 0) goto B45;
        return;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UseTimelineFixtureResponsePayload GetLastUseTimelineFixtureData(string uid, int slotId)
    {
        return Result();
    }

    public UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
    {
        // Generated implementations: 1, 40 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B9;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B10;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = Mysekai.MysekaiMultiplayController.UserMysekaiMusicPlayFixtureSettings;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 != 0) goto B5;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UserDataManager.GetMusicPlayFixtureSetting);

    B12:
        UnresolvedCall();
    }

    public MysekaiNPCAvatarAITalkPayloadDictionary GetMysekaiNPCAvatarAITalkPayloadDictionary()
    {
        return Result();
    }

    public NPCFixtureTimelineOccuredPayload GetNPCFixtureTimelineOccuredPayload(NPCAvatarPresenter npc)
    {
        return Result();
    }

    public NPCAvatarAITalkDataPayload GetNPCTalkDataChangedPayload(NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public Dictionary<int, int> GetNpcPlace()
    {
        return Result();
    }

    public MysekaiPhotoModeTripodSyncData GetPhotoModeTripodSyncData(PlayerAvatarPresenter player)
    {
        return Result();
    }

    public PlayerFixtureTimelineOccuredPayload GetPlayerFixtureTimelineOccuredPayload(PlayerAvatarPresenter player)
    {
        return Result();
    }

    public PlayerInfoData GetPlayerInfo(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public bool HasLastUseTimelineFixtureData(string uid)
    {
        return Result();
    }

    public bool HasLastUseTimelineFixtureData(string uid, int index)
    {
        return Result();
    }

    public bool HasNpcSpawned(int characterId)
    {
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner);
    }

    public bool HasVisiblePlayer(string playerId)
    {
        return Result();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        Mysekai.Multi.RoomBase.Initialize(/* … */);
        Mysekai.Multi.OfflineMysekaiRoom.SetupPlayerProperties(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
    }

    public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, Vector3 position, Quaternion rotation, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetNPCAvatarAssetBandleName(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B15;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B12:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CallConstructor<CP.Realtime.Vec4D>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CP.Realtime.Room.CreateNetworkObject(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, int visitCount)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.Multi.OfflineMysekaiRoom.InstantiateNPCNetworkObject);
    }

    public void InstantiatePlayerNetworkObject()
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
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B12:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<CP.Realtime.Vec4D>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CP.Realtime.Room.CreateNetworkObject(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public UniTask<bool> RequestSyncRoom(Room.RoomSyncType syncType, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Cysharp.Threading.Tasks.UniTask.FromResult<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SendAllNPCWarpAndDestroy()
    {
        return;
    }

    public void SendAllNpcWarpImmediatelyAndDestroy(NpcLeavePayload npcLeavePayload)
    {
        return;
    }

    public void SendAvatarVisible(bool isVisible)
    {
        return;
    }

    public void SendChangeRoomBGM()
    {
        return;
    }

    public void SendChat(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B8;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.GetCurrentTimestamp(/* … */);
        CallIndirect(x8);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SendLastUseTimelineFixtureRequest(string userId, string uid, int slotId)
    {
        return;
    }

    public void SendMysekaiRoomMigrate(string roomId)
    {
        return;
    }

    public void SendNPCAITalkData(int characterId, NPCAvatarAITalkDataPayload data)
    {
        return;
    }

    public void SendNPCFixtureTimelineLoopEndOccuredMessage(int characterId)
    {
        return;
    }

    public void SendNPCFixtureTimelineOccuredMessage(string assetBundleName, string assetName, MysekaiUniqueID fixtureUniqueId, int[] characterIds, List<FixtureNpcActionLocateData> fixtureNpcActionLocateData, NPCAvatarAITalkDataPayload npcAvatarAITalkDataPayload, bool isImmediatelyPlayTimeline)
    {
        return;
    }

    public void SendNPCStateChangesMessage(string userId, int characterId, NPCActionStateType stateType)
    {
        return;
    }

    public void SendNPCTalkDataChangedPayload(int[] talkIds)
    {
        return;
    }

    public void SendNPCTalkDataMessage(string userId, int[] talkIds)
    {
        return;
    }

    public void SendNPCTalkEndRequest(string userId, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SendNPCTalkRequest(string userId, int characterId)
    {
        return;
    }

    public void SendNPCTalkResponse(string userId, int characterId, bool talkableNpc)
    {
        return;
    }

    public void SendNpcEmoticon(int characterId, string emotionName, bool isHideEmoticon, bool isPlay = true)
    {
        return;
    }

    public void SendNpcPlace(int characterId, int place)
    {
        return;
    }

    public void SendNpcSpawnFlagPayload(int characterId, bool npcSpawnFlag, bool showsEffect = true)
    {
        return;
    }

    public void SendNpcSpawnFlagsPayload(int[] characterIds, bool npcSpawnFlag, bool showsEffect = true)
    {
        return;
    }

    public void SendPlayerActionState(PlayerActionState state)
    {
        return;
    }

    public void SendPlayerActionState(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x21 == 0) goto B6;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x4);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SendPlayerActionSubState(PlayerActionState state)
    {
        return;
    }

    public void SendPlayerAvatarUpdated()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.AvatarInfoData>(/* … */);
        if (x21 == 0) goto B6;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x4);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SendPlayerFixtureTimelineLoopEndOccuredMessage(string userId, string fixtureUniqueId)
    {
        return;
    }

    public void SendPlayerFixtureTimelineOccuredMessage(string userId, string assetBundleName, FixturePlayerActionLocateData fixturePlayerActionLocateData, MysekaiUniqueID fixtureUniqueId)
    {
        return;
    }

    public void SendPlayerGimmickFixtureOccuredMessage(string userId, MysekaiUniqueID fixtureUniqueId, string triggerName)
    {
        return;
    }

    public void SendPlayerPhotoModeTripodMessage(bool isActive, string userId, Vector3 position, Vector3 rotation)
    {
        return;
    }

    public void SendPlayerPlace(MysekaiSiteType place)
    {
        if (x20 == 0) goto B3;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SendPlayerStatusIconType(PlayerPropertyConst.PlayerStatusIconType playerStatusIconType)
    {
        if (x20 == 0) goto B3;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B4;
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SendStamp(int stampId)
    {
        return;
    }

    public void SendTimelineFixtureCancel(int characterUnitId)
    {
        return;
    }

    public void SendToActionPeer(string userId, PeerMessageData.MessageType messageType, bool reliable = true)
    {
        return;
    }

    public void SendUpdateMysekaiSiteLayout(int mysekaiSiteId)
    {
        return;
    }

    public void SendUseRoomDoor(int siteId, bool isOpen)
    {
        return;
    }

    public void SetPlayerStateSyncEnabled(bool enabled)
    {
        return;
    }

    public void SetupMysekaiOwnerId(string mysekaiOwnerId)
    {
        TailCall(Unresolved);
    }

    private void SetupPlayerProperties()
    {
        // Generated implementations: 1, 40 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B118;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B131;
        if (x8 == 0) goto B118;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B132;
        if (x8 == 0) goto B133;
        if (x8 == 0) goto B134;
        if (x21 == 0) goto B135;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B136;
        if (x8 == 0) goto B137;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B138;
        if (x0 == 0) goto B139;
        UserDataManager.GetCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B140;
        if (x0 == 0) goto B141;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B142;
        if (x0 == 0) goto B143;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B144;
        if (x8 == 0) goto B145;
        if (x8 == 0) goto B146;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        if (x21 == 0) goto B147;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B148;
        if (x8 == 0) goto B149;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w23, w8
        if (ArmCondition.GE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B183;
        if (x0 == 0) goto B185;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x2 == 0) goto B187;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B25;

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w8, #1
        if (ArmCondition.GE) goto B182;

    B35:
        if (x27 == 0) goto B150;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B151;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B179;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B180;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B181;
        _ = UserProfileHonor.Type;
        _ = UserProfileHonor.BondsViewType;
        if (x23 == 0) goto B46;
        goto B47;

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        goto B48;

    B46:

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B152;
        if (w1 == 0) goto B153;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B154;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;
        goto B54;

    B53:
        // cmp x19, x8
        if (ArmCondition.GE) goto B71;

    B54:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B126;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B127;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B123;
        _ = UserProfileHonor.Type;
        _ = UserProfileHonor.BondsViewType;
        if (x25 == 0) goto B67;
        if (x27 != 0) goto B68;
        goto B123;

    B63:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B128;
        UnresolvedCall();
        if (x0 == 0) goto B124;
        // cmp x19, x8
        if (ArmCondition.HS) goto B129;
        UnresolvedCall();
        goto B53;

    B67:
        if (x27 == 0) goto B123;

    B68:
        UnresolvedCall();
        if (x0 == 0) goto B125;
        // cmp x19, x8
        if (ArmCondition.HS) goto B130;
        UnresolvedCall();
        goto B53;

    B71:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B155;
        if (x0 == 0) goto B156;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B157;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B158;
        if (x8 == 0) goto B159;
        if (x8 == 0) goto B160;
        if (x20 == 0) goto B161;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B162;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B163;
        if (x23 == 0) goto B164;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        if (w8 == 0) goto B86;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B87;
        goto B120;

    B86:
        if (x20 == 0) goto B120;

    B87:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B165;
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        if (w8 == 0) goto B93;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B94;
        goto B120;

    B93:
        if (x20 == 0) goto B120;

    B94:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B166;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        if (w8 == 0) goto B100;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B101;
        goto B120;

    B100:
        if (x20 == 0) goto B120;

    B101:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B167;
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        if (w8 == 0) goto B119;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B120;

    B106:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B168;
        if (x0 == 0) goto B169;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B170;
        if (x0 == 0) goto B171;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B172;
        if (x0 == 0) goto B173;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B174;
        if (x0 == 0) goto B175;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B176;
        if (x0 == 0) goto B177;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        if (x20 == 0) goto B178;
        CP.Realtime.Player.UnpackProperty(/* … */);

    B118:
        return;

    B119:
        if (x20 != 0) goto B106;

    B120:
        UnresolvedCall();
        goto B299;

    B121:
        UnresolvedCall();
        goto B299;

    B122:
        UnresolvedCall();
        goto B299;

    B123:
        UnresolvedCall();
        goto B299;

    B124:
        UnresolvedCall();
        UnresolvedCall();
        goto B299;

    B125:
        UnresolvedCall();
        UnresolvedCall();
        goto B299;

    B126:
        UnresolvedCall();
        goto B299;

    B127:
        UnresolvedCall();
        goto B299;

    B128:
        UnresolvedCall();
        goto B299;

    B129:
        UnresolvedCall();
        goto B299;

    B130:
        UnresolvedCall();
        goto B299;

    B131:
        UnresolvedCall();

    B132:
        UnresolvedCall();
        goto B299;

    B133:
        UnresolvedCall();
        goto B299;

    B134:
        UnresolvedCall();
        goto B299;

    B135:
        UnresolvedCall();
        goto B299;

    B136:
        UnresolvedCall();
        goto B299;

    B137:
        UnresolvedCall();
        goto B299;

    B138:
        UnresolvedCall();
        goto B299;

    B139:
        UnresolvedCall();
        goto B299;

    B140:
        UnresolvedCall();
        goto B299;

    B141:
        UnresolvedCall();
        goto B299;

    B142:
        UnresolvedCall();
        goto B299;

    B143:
        UnresolvedCall();
        goto B299;

    B144:
        UnresolvedCall();
        goto B299;

    B145:
        UnresolvedCall();
        goto B299;

    B146:
        UnresolvedCall();
        goto B299;

    B147:
        UnresolvedCall();
        goto B299;

    B148:
        UnresolvedCall();
        goto B299;

    B149:
        UnresolvedCall();
        goto B299;

    B150:
        UnresolvedCall();
        goto B299;

    B151:
        UnresolvedCall();
        goto B299;

    B152:
        UnresolvedCall();
        goto B299;

    B153:
        UnresolvedCall();
        goto B299;

    B154:
        UnresolvedCall();
        goto B299;

    B155:
        UnresolvedCall();
        goto B299;

    B156:
        UnresolvedCall();
        goto B299;

    B157:
        UnresolvedCall();
        goto B299;

    B158:
        UnresolvedCall();
        goto B299;

    B159:
        UnresolvedCall();
        goto B299;

    B160:
        UnresolvedCall();
        goto B299;

    B161:
        UnresolvedCall();
        goto B299;

    B162:
        UnresolvedCall();
        goto B299;

    B163:
        UnresolvedCall();
        goto B299;

    B164:
        UnresolvedCall();
        goto B299;

    B165:
        UnresolvedCall();
        goto B299;

    B166:
        UnresolvedCall();
        goto B299;

    B167:
        UnresolvedCall();
        goto B299;

    B168:
        UnresolvedCall();
        goto B299;

    B169:
        UnresolvedCall();
        goto B299;

    B170:
        UnresolvedCall();
        goto B299;

    B171:
        UnresolvedCall();
        goto B299;

    B172:
        UnresolvedCall();
        goto B299;

    B173:
        UnresolvedCall();
        goto B299;

    B174:
        UnresolvedCall();
        goto B299;

    B175:
        UnresolvedCall();
        goto B299;

    B176:
        UnresolvedCall();
        goto B299;

    B177:
        UnresolvedCall();
        goto B299;

    B178:
        UnresolvedCall();
        goto B299;

    B179:
        UnresolvedCall();
        goto B299;

    B180:
        UnresolvedCall();
        goto B299;

    B181:
        UnresolvedCall();
        goto B299;

    B182:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B184;

    B183:
        UnresolvedCall();
        goto B299;

    B184:
        if (x0 != 0) goto B186;

    B185:
        UnresolvedCall();
        goto B299;

    B186:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B188;

    B187:
        UnresolvedCall();
        goto B299;

    B188:
        UnresolvedCall();
        goto B299;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;
        goto B293;

    B293:
        // cmp w1, #1
        if (ArmCondition.NE) goto B300;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B298;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B297;
        UnresolvedCall();

    B297:
        CP.LogUtility.LogException(/* … */);
        goto B118;

    B298:
        UnresolvedCall();
        UnresolvedCall();

    B299:
        UnresolvedCall();

    B300:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsSyncPlayer()
    {
        return Result();
    }

}
