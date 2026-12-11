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
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B59:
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
        // Generated implementations: 1, 36 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if (ArmCondition.LT) goto B16;

    B10:
        if (x0 == 0) goto B15;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B16:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CallConstructor<CP.Realtime.Vec4D>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CP.Realtime.Room.CreateNetworkObject(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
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
        if (ArmCondition.LT) goto B19;

    B10:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B19:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<CP.Realtime.Vec4D>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CP.Realtime.Room.CreateNetworkObject(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void RemoveNPCAITalkData(int characterId)
    {
        return;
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

    public void SendNpcPhotoShotCall(int characterId, Vector3 cameraPosition, int seqNo)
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
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B347;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B347:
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
        if (x0 == 0) goto B133;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B135;
        if (x21 == 0) goto B136;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B137;
        if (x8 == 0) goto B138;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B139;
        if (x0 == 0) goto B140;
        UserDataManager.GetCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B141;
        if (x0 == 0) goto B142;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B143;
        if (x0 == 0) goto B144;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B145;
        if (x8 == 0) goto B146;
        if (x8 == 0) goto B147;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        if (x21 == 0) goto B148;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B149;
        if (x8 == 0) goto B150;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B317;

    B315:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w23, w8
        if (ArmCondition.GE) goto B318;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B183;
        if (x0 == 0) goto B185;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x2 == 0) goto B187;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B315;

    B317:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w8, #1
        if (ArmCondition.GE) goto B346;

    B318:
        if (x28 == 0) goto B151;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        CardMemorialUtility.ShouldPlayMemorialAnimation(/* … */);
        if (x21 == 0) goto B152;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B349;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B180;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B181;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B348;
        UnresolvedCall();

    B348:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();
        goto B48;

    B349:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B153;
        if (w1 == 0) goto B154;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B325;
        goto B54;

    B322:
        // cmp x20, x8
        if (ArmCondition.GE) goto B325;

    B54:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B351;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B128;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B350;
        UnresolvedCall();

    B350:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        if (x27 == 0) goto B126;
        if (x24 == 0) goto B323;
        UnresolvedCall();
        if (x0 == 0) goto B309;

    B323:
        // cmp x20, x8
        if (ArmCondition.HS) goto B123;
        UnresolvedCall();
        goto B322;

    B351:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B129;
        UnresolvedCall();
        if (x0 == 0) goto B352;
        // cmp x20, x8
        if (ArmCondition.HS) goto B130;
        UnresolvedCall();
        goto B322;

    B325:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B156;
        if (x0 == 0) goto B157;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B158;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B159;
        if (x8 == 0) goto B160;
        if (x8 == 0) goto B161;
        if (x20 == 0) goto B162;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B163;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B164;
        if (x22 == 0) goto B165;
        if ((w8 & (1UL << 0)) != 0) goto B329;
        UnresolvedCall();

    B329:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B331;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B332;

    B331:

    B332:
        if (x20 == 0) goto B345;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B166;
        if ((w8 & (1UL << 0)) != 0) goto B333;
        UnresolvedCall();

    B333:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B335;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B336;

    B335:

    B336:
        if (x20 == 0) goto B345;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B167;
        if ((w8 & (1UL << 0)) != 0) goto B337;
        UnresolvedCall();

    B337:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B339;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B340;

    B339:

    B340:
        if (x20 == 0) goto B345;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B168;
        if ((w8 & (1UL << 0)) != 0) goto B341;
        UnresolvedCall();

    B341:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B343;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B344;

    B343:

    B344:
        if (x20 == 0) goto B345;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B169;
        if (x0 == 0) goto B170;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B171;
        if (x0 == 0) goto B172;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B173;
        if (x0 == 0) goto B174;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B175;
        if (x0 == 0) goto B176;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B177;
        if (x0 == 0) goto B178;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        if (x20 == 0) goto B179;
        CP.Realtime.Player.UnpackProperty(/* … */);

    B118:
        return;

    B121:
        UnresolvedCall();
        goto B299;

    B122:
        UnresolvedCall();
        goto B299;

    B123:
        UnresolvedCall();
        goto B299;

    B352:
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

    B309:
        UnresolvedCall();
        UnresolvedCall();
        goto B299;

    B345:
        UnresolvedCall();
        goto B299;

    B131:
        UnresolvedCall();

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

    B346:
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
