// Sekai.Mysekai.MatchingRoom
namespace Sekai.Mysekai;

class MatchingRoom
{
    public MatchingRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Multi.RoomBase..ctor);
    }

    public static bool CreatePlayerProperties(Player player)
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
        UnresolvedCall();

    B2:
        if (x27 == 0) goto B120;
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserBasicInfo>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B120;
        if (x8 == 0) goto B35;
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
        if (x21 == 0) goto B50;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w23, w8
        if (ArmCondition.GE) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x0 == 0) goto B171;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x2 == 0) goto B173;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B28;

    B35:
        if (x22 == 0) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        if (x21 == 0) goto B120;
        if (x22 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B132;

    B39:
        if (w8 == 0) goto B131;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B132;

    B42:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B131;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B120;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        goto B116;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w8, #1
        if (ArmCondition.GE) goto B168;

    B53:
        if (x20 == 0) goto B151;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B152;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B167;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();

    B62:
        UnresolvedCall();
        if (x0 == 0) goto B153;
        if (w1 == 0) goto B154;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;
        goto B68;

    B67:
        // cmp x19, x8
        if (ArmCondition.GE) goto B83;

    B68:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B78;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B126;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B127;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        if (x27 == 0) goto B125;
        if (x24 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B129;

    B76:
        // cmp x19, x8
        if (ArmCondition.HS) goto B123;
        UnresolvedCall();
        goto B67;

    B78:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        if (x25 == 0) goto B128;
        if (x24 == 0) goto B81;
        UnresolvedCall();
        if (x0 == 0) goto B130;

    B81:
        // cmp x19, x8
        if (ArmCondition.HS) goto B124;
        UnresolvedCall();
        goto B67;

    B83:
        if (x0 == 0) goto B156;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B157;
        if (x8 == 0) goto B158;
        if (x8 == 0) goto B159;
        if (x20 == 0) goto B160;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B161;
        if (x23 == 0) goto B162;
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        if (w8 == 0) goto B95;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B96;
        goto B119;

    B95:
        if (x20 == 0) goto B119;

    B96:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        if (w8 == 0) goto B101;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B102;
        goto B119;

    B101:
        if (x20 == 0) goto B119;

    B102:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        if (w8 == 0) goto B107;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B108;
        goto B119;

    B107:
        if (x20 == 0) goto B119;

    B108:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        if (w8 == 0) goto B118;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B119;

    B112:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B163;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B164;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B165;
        CP.Realtime.SyncProperty.AddSendData(/* … */);

    B116:

    B117:
        return Result();

    B118:
        if (x20 != 0) goto B112;

    B119:
        UnresolvedCall();
        goto B269;

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        goto B269;

    B122:
        UnresolvedCall();
        goto B269;

    B123:
        UnresolvedCall();
        goto B269;

    B124:
        UnresolvedCall();
        goto B269;

    B125:
        UnresolvedCall();
        goto B269;

    B126:
        UnresolvedCall();
        goto B269;

    B127:
        UnresolvedCall();
        goto B269;

    B128:
        UnresolvedCall();
        goto B269;

    B129:
        UnresolvedCall();
        UnresolvedCall();
        goto B269;

    B130:
        UnresolvedCall();
        UnresolvedCall();
        goto B269;

    B131:
        UnresolvedCall();

    B132:
        UnresolvedCall();
        UnresolvedCall();

    B133:
        UnresolvedCall();
        goto B269;

    B134:
        UnresolvedCall();
        goto B269;

    B135:
        UnresolvedCall();
        goto B269;

    B136:
        UnresolvedCall();
        goto B269;

    B137:
        UnresolvedCall();
        goto B269;

    B138:
        UnresolvedCall();
        goto B269;

    B139:
        UnresolvedCall();
        goto B269;

    B140:
        UnresolvedCall();
        goto B269;

    B141:
        UnresolvedCall();
        goto B269;

    B142:
        UnresolvedCall();
        goto B269;

    B143:
        UnresolvedCall();
        goto B269;

    B144:
        UnresolvedCall();
        goto B269;

    B145:
        UnresolvedCall();
        goto B269;

    B146:
        UnresolvedCall();
        goto B269;

    B147:
        UnresolvedCall();
        goto B269;

    B148:
        UnresolvedCall();
        goto B269;

    B149:
        UnresolvedCall();
        goto B269;

    B150:
        UnresolvedCall();
        goto B269;

    B151:
        UnresolvedCall();
        goto B269;

    B152:
        UnresolvedCall();
        goto B269;

    B153:
        UnresolvedCall();
        goto B269;

    B154:
        UnresolvedCall();
        goto B269;

    B155:
        UnresolvedCall();
        goto B269;

    B156:
        UnresolvedCall();
        goto B269;

    B157:
        UnresolvedCall();
        goto B269;

    B158:
        UnresolvedCall();
        goto B269;

    B159:
        UnresolvedCall();
        goto B269;

    B160:
        UnresolvedCall();
        goto B269;

    B161:
        UnresolvedCall();
        goto B269;

    B162:
        UnresolvedCall();
        goto B269;

    B163:
        UnresolvedCall();
        goto B269;

    B164:
        UnresolvedCall();
        goto B269;

    B165:
        UnresolvedCall();
        goto B269;

    B166:
        UnresolvedCall();
        goto B269;

    B167:
        UnresolvedCall();
        goto B269;

    B168:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B170;

    B169:
        UnresolvedCall();
        goto B269;

    B170:
        if (x0 != 0) goto B172;

    B171:
        UnresolvedCall();
        goto B269;

    B172:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B174;

    B173:
        UnresolvedCall();
        goto B269;

    B174:
        UnresolvedCall();
        goto B269;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;

    B263:
        // cmp w1, #1
        if (ArmCondition.NE) goto B270;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B268;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B267;
        UnresolvedCall();

    B267:
        CP.LogUtility.LogException(/* … */);
        goto B117;

    B268:
        UnresolvedCall();
        UnresolvedCall();

    B269:
        UnresolvedCall();

    B270:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateRoomProperty()
    {
        if (x0 == 0) goto B3;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CP.Realtime.SyncProperty.ClearSendData);

    B3:
        UnresolvedCall();
    }

    private void JoinComplete()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B3;

    B7:
        CP.Realtime.Room.StopSync(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void JoinError()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void JoinOrCreateRoom(string roomId)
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

    protected override void OnCreateRoom()
    {
        TailCall(Sekai.Mysekai.MatchingRoom.JoinComplete);
    }

    protected override void OnCreateRoomFailed()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnJoinRoom()
    {
        TailCall(Sekai.Mysekai.MatchingRoom.JoinComplete);
    }

    protected override void OnJoinRoomFailed(Room.JoinFailedCause cause)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnRoomSyncComplete()
    {
        UnresolvedCall();
        if (w8 == 0) goto B2;
        TailCall(Sekai.Mysekai.MatchingRoom.JoinComplete);

    B2:
        return;
    }

    protected override void OnRoomSyncError()
    {
        return;
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        return;
    }

    public void SetupJoinMysekai(Action onJoined, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        Mysekai.MatchingRoom.CreatePlayerProperties(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected void SetupStatusPreJoining()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    public void StartComeback(Action onJoined, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        Mysekai.MatchingRoom.CreatePlayerProperties(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public string get_CachedRoomName()
    {
        return Result();
    }

    protected void set_CachedRoomName(string value)
    {
        TailCall(Unresolved);
    }

}
