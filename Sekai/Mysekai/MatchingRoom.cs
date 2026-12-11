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
        // Generated implementations: 1, 36 bytes total.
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
        if (x21 == 0) goto B277;

    B275:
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
        goto B275;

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

    B277:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w8, #1
        if (ArmCondition.GE) goto B303;

    B53:
        if (x20 == 0) goto B151;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        CardMemorialUtility.ShouldPlayMemorialAnimation(/* … */);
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

    B281:
        // cmp x28, x8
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
        if (x24 == 0) goto B282;
        UnresolvedCall();
        if (x0 == 0) goto B129;

    B282:
        // cmp x28, x8
        if (ArmCondition.HS) goto B123;
        UnresolvedCall();
        goto B281;

    B78:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.RoomUserHonorInfo>(/* … */);
        if (x25 == 0) goto B128;
        if (x24 == 0) goto B283;
        UnresolvedCall();
        if (x0 == 0) goto B130;

    B283:
        // cmp x28, x8
        if (ArmCondition.HS) goto B124;
        UnresolvedCall();
        goto B281;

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
        if (x19 == 0) goto B162;
        if ((w8 & (1UL << 0)) != 0) goto B286;
        UnresolvedCall();

    B286:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B288;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B289;

    B288:

    B289:
        if (x20 == 0) goto B302;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B290;
        UnresolvedCall();

    B290:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B292;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B293;

    B292:

    B293:
        if (x20 == 0) goto B302;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B294;
        UnresolvedCall();

    B294:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B296;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B297;

    B296:

    B297:
        if (x20 == 0) goto B302;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B298;
        UnresolvedCall();

    B298:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B300;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B301;

    B300:

    B301:
        if (x20 == 0) goto B302;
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

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        goto B307;

    B122:
        UnresolvedCall();
        goto B307;

    B123:
        UnresolvedCall();
        goto B307;

    B124:
        UnresolvedCall();
        goto B307;

    B125:
        UnresolvedCall();
        goto B307;

    B126:
        UnresolvedCall();
        goto B307;

    B127:
        UnresolvedCall();
        goto B307;

    B128:
        UnresolvedCall();
        goto B307;

    B129:
        UnresolvedCall();
        UnresolvedCall();
        goto B307;

    B130:
        UnresolvedCall();
        UnresolvedCall();
        goto B307;

    B131:
        UnresolvedCall();

    B302:
        UnresolvedCall();
        goto B307;

    B132:
        UnresolvedCall();
        UnresolvedCall();

    B133:
        UnresolvedCall();
        goto B307;

    B134:
        UnresolvedCall();
        goto B307;

    B135:
        UnresolvedCall();
        goto B307;

    B136:
        UnresolvedCall();
        goto B307;

    B137:
        UnresolvedCall();
        goto B307;

    B138:
        UnresolvedCall();
        goto B307;

    B139:
        UnresolvedCall();
        goto B307;

    B140:
        UnresolvedCall();
        goto B307;

    B141:
        UnresolvedCall();
        goto B307;

    B142:
        UnresolvedCall();
        goto B307;

    B143:
        UnresolvedCall();
        goto B307;

    B144:
        UnresolvedCall();
        goto B307;

    B145:
        UnresolvedCall();
        goto B307;

    B146:
        UnresolvedCall();
        goto B307;

    B147:
        UnresolvedCall();
        goto B307;

    B148:
        UnresolvedCall();
        goto B307;

    B149:
        UnresolvedCall();
        goto B307;

    B150:
        UnresolvedCall();
        goto B307;

    B151:
        UnresolvedCall();
        goto B307;

    B152:
        UnresolvedCall();
        goto B307;

    B153:
        UnresolvedCall();
        goto B307;

    B154:
        UnresolvedCall();
        goto B307;

    B155:
        UnresolvedCall();
        goto B307;

    B156:
        UnresolvedCall();
        goto B307;

    B157:
        UnresolvedCall();
        goto B307;

    B158:
        UnresolvedCall();
        goto B307;

    B159:
        UnresolvedCall();
        goto B307;

    B160:
        UnresolvedCall();
        goto B307;

    B161:
        UnresolvedCall();
        goto B307;

    B162:
        UnresolvedCall();
        goto B307;

    B163:
        UnresolvedCall();
        goto B307;

    B164:
        UnresolvedCall();
        goto B307;

    B165:
        UnresolvedCall();
        goto B307;

    B166:
        UnresolvedCall();
        goto B307;

    B167:
        UnresolvedCall();
        goto B307;

    B303:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B170;

    B169:
        UnresolvedCall();
        goto B307;

    B170:
        if (x0 != 0) goto B172;

    B171:
        UnresolvedCall();
        goto B307;

    B172:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B174;

    B173:
        UnresolvedCall();
        goto B307;

    B174:
        UnresolvedCall();
        goto B307;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;

    B304:
        // cmp w1, #1
        if (ArmCondition.NE) goto B306;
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

    B306:
        UnresolvedCall();

    B268:
        UnresolvedCall();
        UnresolvedCall();

    B307:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B6;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B12:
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
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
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
