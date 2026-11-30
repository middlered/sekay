// Sekai.Mysekai.Multi.RoomBase
namespace Sekai.Mysekai.Multi;

class RoomBase
{
    public RoomBase()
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

    public void AttachCancellationToken(CancellationToken cancellationToken)
    {
        TailCall(Unresolved);
    }

    public void ClearCallbacks()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    protected override GameObject CreateNetworkObjectPrefab(NetworkObject nobj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        Utility.AvatarUtility.GetNPCAvatarPath(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B7:
        TailCall(UnityEngine.Resources.Load<object>);

    B8:
        UnresolvedCall();
    }

    protected void DestroySpawnedNetworkObject(string userId, bool destroyUser, bool destroyNpc)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B61;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B61;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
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
        if (x24 == 0) goto B49;
        if (x0 == 0) goto B50;
        _ = CP.Realtime.NetworkView.OwnerUserId;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w22 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B54;
        if (w9 == 0) goto B5;

    B17:
        if ((w21 & (1UL << 0)) == 0) goto B20;
        if (x8 != 0) goto B22;
        goto B56;

    B20:
        if (x8 == 0) goto B55;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B5;

    B22:
        if (x20 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (w9 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x24 == 0) goto B60;
        Mysekai.AvatarDataStore.DisposeNPC(/* … */);
        goto B5;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B58;
        Mysekai.AvatarDataStore.DisposeAvatar(/* … */);
        goto B5;

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x20 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x0 == 0) goto B51;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        CP.Realtime.Room.ExecuteOnNetworkObjectDestroyHandler(/* … */);
        CallIndirect(x9);
        goto B35;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        // cmp x9, x8
        if (ArmCondition.NE) goto B63;
        return;

    B48:
        UnresolvedCall();
        goto B100;

    B49:
        UnresolvedCall();
        goto B100;

    B50:
        UnresolvedCall();
        goto B100;

    B51:
        UnresolvedCall();
        goto B100;

    B52:
        UnresolvedCall();
        goto B100;

    B53:
        UnresolvedCall();
        goto B100;

    B54:
        UnresolvedCall();
        goto B100;

    B55:
        UnresolvedCall();
        goto B100;

    B56:
        UnresolvedCall();
        goto B100;

    B57:
        UnresolvedCall();
        goto B100;

    B58:
        UnresolvedCall();
        goto B100;

    B59:
        UnresolvedCall();
        goto B100;

    B60:
        UnresolvedCall();
        goto B100;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B100;

    B63:
        UnresolvedCall();
        goto B85;
        goto B91;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B91;
        goto B85;
        goto B85;
        goto B91;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B91;
        goto B85;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B91;
        goto B85;

    B85:
        goto B92;
        goto B91;
        goto B97;
        goto B97;
        goto B91;
        goto B97;

    B91:

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        goto B100;

    B96:
        UnresolvedCall();
        goto B104;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B100:

    B101:
        UnresolvedCall();
        goto B104;
        if (w1 == 0) goto B104;
        UnresolvedCall();

    B104:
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

    B2:
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.AvatarInfoData>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.AvatarInfoData>(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        Mysekai.Multi.RoomBase.ClearCallbacks(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x19 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x19 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public void InstantiateNetworkObject(string prefabName, byte[] data, string[] scenes, Vector3 position, Quaternion rotate, Vector3 scale, string userId, MultiplayConst.ObjectType objectType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B19;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B19;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B11:
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CallConstructor<CP.Realtime.Vec4D>(/* … */);
        CallConstructor<CP.Realtime.Vec3D>(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        return;

    B19:
        UnresolvedCall();
    }

    public override void Join(string roomId, Room.RoomSyncType roomSyncType = (Room.RoomSyncType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.Multi.RoomBase.JoinMysekai(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private UniTask JoinAfterAsync(CancellationToken token, byte[] payload)
    {
        // Async MoveNext: 1044 bytes, 56 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void JoinMysekai(byte[] message, Room.RoomSyncType syncType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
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
        TailCall(CP.Realtime.Room.SetupStatusPreJoining);

    B12:
        UnresolvedCall();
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

    B2:
        CP.Realtime.Room.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B17;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B15:
        Mysekai.Multi.RoomBase.GetAvatarInfo(/* … */);
        if (x8 == 0) goto B17;
        CallIndirect(x9);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnPush(/* … */);
        // cmp w21, w8
        if (ArmCondition.EQ) goto B4;
        // cmp w21, w8
        if (ArmCondition.NE) goto B9;

    B4:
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

    protected override void OnRejoinRoomFailed()
    {
        CP.Realtime.Room.OnRejoinRoomFailed(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnResponse(/* … */);
        // cmp w8, #0xfa0
        if (ArmCondition.HI) goto B6;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B12;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B8;
        goto B11;

    B6:
        // cmp w21, w8
        if (ArmCondition.EQ) goto B16;
        // cmp w21, w8
        if (ArmCondition.NE) goto B11;

    B8:
        // cmp w22, #1
        if (ArmCondition.NE) goto B15;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        CallIndirect(x9);

    B11:
        return;

    B12:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        // cmp w22, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B17;
        _ = System.Threading.CancellationTokenSource.Token;
        Mysekai.Multi.RoomBase.JoinAfterAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B15:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B16:
        TailJumpIndirect(x4);

    B17:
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
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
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
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B5;
        // cmp w22, w8
        if (ArmCondition.NE) goto B11;

    B5:
        // cmp w22, w8
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        if (w8 == 0) goto B12;
        if (x24 != 0) goto B16;
        goto B13;

    B9:
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B11:
        goto B24;

    B12:
        UnresolvedCall();
        if (x24 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B23;

    B17:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B19:
        if (w8 == 0) goto B28;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SetupRoomSyncData(/* … */);
        CP.Realtime.Room.set_RoomId(/* … */);

    B24:
        CP.Realtime.Room.CallJoinPatternProcessInternal(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B30:
        UnresolvedCall();
    }

    public void SetRoomId(string roomId)
    {
        UnresolvedCall();
        TailCall(CP.Realtime.Room.set_RoomId);
    }

    public override void TakeOver(Room source, MonoBehaviour executor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        TailCall(CP.Realtime.Room.TakeOver);

    B6:
        UnresolvedCall();
    }

    public override void UpdateNetworkObject(NetworkObject nobj)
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

    public string get_CachedRoomName()
    {
        return Result();
    }

    public MultiplayConst.MatchingStep get_CurrentStep()
    {
        return Result();
    }

    public string get_MysekaiOwnerId()
    {
        return Result();
    }

    public Action<NetworkObject, GameObject> get_OnAvatarInstantiated()
    {
        return Result();
    }

    public Action<MysekaiMusicPlayFixtureSettingList> get_OnBGMChange()
    {
        return Result();
    }

    public Action<string, PlayerPropertyConst.PlayerStatusIconType> get_OnChangePlayerStatusIconType()
    {
        return Result();
    }

    public Action get_OnError()
    {
        return Result();
    }

    public Action<string, PlayerActionState> get_OnPlayerChangeActionState()
    {
        return Result();
    }

    public Action<string, PlayerActionState> get_OnPlayerChangeActionSubState()
    {
        return Result();
    }

    public Action<string, AvatarInfoData> get_OnPlayerChangeAvatar()
    {
        return Result();
    }

    public Action<string, MysekaiSiteType> get_OnPlayerChangePlace()
    {
        return Result();
    }

    public Action<NetworkObject> get_OnPlayerDestroyed()
    {
        return Result();
    }

    public Action<Player> get_OnPlayerRestored()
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

    public Action<string, MasterAvatarMotion> get_OnUpdateAvatarMotion()
    {
        return Result();
    }

    protected void set_CachedRoomName(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_CurrentStep(MultiplayConst.MatchingStep value)
    {
        return;
    }

    protected void set_MysekaiOwnerId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OnAvatarInstantiated(Action<NetworkObject, GameObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnBGMChange(Action<MysekaiMusicPlayFixtureSettingList> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnChangePlayerStatusIconType(Action<string, PlayerPropertyConst.PlayerStatusIconType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnError(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangeActionState(Action<string, PlayerActionState> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangeActionSubState(Action<string, PlayerActionState> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangeAvatar(Action<string, AvatarInfoData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerChangePlace(Action<string, MysekaiSiteType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerDestroyed(Action<NetworkObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayerRestored(Action<Player> value)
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

    public void set_OnUpdateAvatarMotion(Action<string, MasterAvatarMotion> value)
    {
        TailCall(Unresolved);
    }

}
