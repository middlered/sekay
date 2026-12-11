// Sekai.SuperVirtualLive.MatchingRoom
namespace Sekai.SuperVirtualLive;

class MatchingRoom
{
    public MatchingRoom()
    {
        TailCall(Sekai.SuperVirtualLive.RoomBase..ctor);
    }

    public void AttachCancellationToken(CancellationToken cancellationToken)
    {
        TailCall(Unresolved);
    }

    private bool CanAllowMissingBootData(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.VirtualLiveUtility.IsSoloVirtualLive);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.IsSoloVirtualLive);
    }

    public void ChangeMatchingName(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B9;
        goto B7;

    B5:
        if (x0 == 0) goto B9;

    B7:
        MultiplayCore.CreateMatchingId(/* … */);
        if (x19 == 0) goto B9;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item);

    B9:
        UnresolvedCall();
    }

    protected void CheckTemporaryVirtualLiveBootData()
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
        if (x0 == 0) goto B29;
        if (x8 != 0) goto B62;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B29;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B47;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B62;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        if (w8 == 0) goto B53;
        VirtualLiveUtility.IsSoloVirtualLive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        goto B62;

    B53:
        UnresolvedCall();
        VirtualLiveUtility.IsSoloVirtualLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;

    B54:
        if ((w20 & (1UL << 0)) == 0) goto B57;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        goto B59;

    B57:
        if (x8 == 0) goto B29;
        UnresolvedCall();

    B59:
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B18:
        if (w8 == 0) goto B27;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        CP.LogUtility.LogError(/* … */);

    B62:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x0 == 0) goto B29;
        UserDataManager.RemoveTemporaryCache(/* … */);
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B29:
        UnresolvedCall();
    }

    public static bool CreatePlayerPropaties(Player player, PlayerPropertyConst.JoinRoute joinRoute)
    {
        // Generated implementations: 2, 60 bytes total.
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
        UnresolvedCall();

    B2:
        if (x27 == 0) goto B138;
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserBasicInfo>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B138;
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B151;
        if (x8 == 0) goto B152;
        if (x8 == 0) goto B153;
        if (x21 == 0) goto B154;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B155;
        if (x8 == 0) goto B156;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B157;
        if (x0 == 0) goto B158;
        UserDataManager.GetCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B159;
        if (x0 == 0) goto B160;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B161;
        if (x0 == 0) goto B162;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B163;
        if (x8 == 0) goto B164;
        if (x8 == 0) goto B165;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        if (x21 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B167;
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B55;

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B139;
        if (x8 == 0) goto B140;
        // cmp w23, w8
        if (ArmCondition.GE) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B193;
        if (x0 == 0) goto B195;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x2 == 0) goto B197;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B32;

    B39:
        if (x22 == 0) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        if (x21 == 0) goto B138;
        if (x22 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B150;

    B43:
        if (w8 == 0) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        if (x22 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B150;

    B46:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B138;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        goto B134;

    B55:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B139;
        if (x8 == 0) goto B140;
        // cmp w8, #1
        if (ArmCondition.GE) goto B192;

    B58:
        if (x20 == 0) goto B169;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        CardMemorialUtility.ShouldPlayMemorialAnimation(/* … */);
        if (x21 == 0) goto B170;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B190;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B191;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();

    B67:
        UnresolvedCall();
        if (x0 == 0) goto B171;
        if (w1 == 0) goto B172;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B88;
        goto B73;

    B311:
        // cmp x19, x8
        if (ArmCondition.GE) goto B88;

    B73:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B144;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B145;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        if (x28 == 0) goto B143;
        if (x24 == 0) goto B312;
        UnresolvedCall();
        if (x0 == 0) goto B147;

    B312:
        // cmp x19, x8
        if (ArmCondition.HS) goto B141;
        UnresolvedCall();
        goto B311;

    B83:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.RoomUserHonorInfo>(/* … */);
        if (x25 == 0) goto B146;
        if (x24 == 0) goto B313;
        UnresolvedCall();
        if (x0 == 0) goto B148;

    B313:
        // cmp x19, x8
        if (ArmCondition.HS) goto B142;
        UnresolvedCall();
        goto B311;

    B88:
        if (x0 == 0) goto B174;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B175;
        if (x8 == 0) goto B176;
        if (x8 == 0) goto B177;
        if (x20 == 0) goto B178;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B179;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B180;
        if (w8 == 0) goto B98;
        if (x21 != 0) goto B314;
        goto B99;

    B98:
        UnresolvedCall();
        if (x21 != 0) goto B314;

    B99:
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B314:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B181;
        if (x0 == 0) goto B182;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x23 == 0) goto B183;
        if ((w8 & (1UL << 0)) != 0) goto B316;
        UnresolvedCall();

    B316:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B318;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B319;

    B318:

    B319:
        if (x21 == 0) goto B332;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B320;
        UnresolvedCall();

    B320:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B322;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B323;

    B322:

    B323:
        if (x21 == 0) goto B332;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B324;
        UnresolvedCall();

    B324:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B326;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B327;

    B326:

    B327:
        if (x21 == 0) goto B332;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B328;
        UnresolvedCall();

    B328:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B330;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B331;

    B330:

    B331:
        if (x21 == 0) goto B332;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B184;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x20 == 0) goto B185;
        if (x0 == 0) goto B186;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B187;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B188;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B189;
        CP.Realtime.SyncProperty.AddSendData(/* … */);

    B134:

    B135:
        return Result();

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        goto B305;

    B140:
        UnresolvedCall();
        goto B305;

    B141:
        UnresolvedCall();
        goto B305;

    B142:
        UnresolvedCall();
        goto B305;

    B143:
        UnresolvedCall();
        goto B305;

    B144:
        UnresolvedCall();
        goto B305;

    B145:
        UnresolvedCall();
        goto B305;

    B146:
        UnresolvedCall();
        goto B305;

    B147:
        UnresolvedCall();
        UnresolvedCall();
        goto B305;

    B148:
        UnresolvedCall();
        UnresolvedCall();
        goto B305;

    B149:
        UnresolvedCall();

    B332:
        UnresolvedCall();
        goto B305;

    B150:
        UnresolvedCall();
        UnresolvedCall();

    B151:
        UnresolvedCall();
        goto B305;

    B152:
        UnresolvedCall();
        goto B305;

    B153:
        UnresolvedCall();
        goto B305;

    B154:
        UnresolvedCall();
        goto B305;

    B155:
        UnresolvedCall();
        goto B305;

    B156:
        UnresolvedCall();
        goto B305;

    B157:
        UnresolvedCall();
        goto B305;

    B158:
        UnresolvedCall();
        goto B305;

    B159:
        UnresolvedCall();
        goto B305;

    B160:
        UnresolvedCall();
        goto B305;

    B161:
        UnresolvedCall();
        goto B305;

    B162:
        UnresolvedCall();
        goto B305;

    B163:
        UnresolvedCall();
        goto B305;

    B164:
        UnresolvedCall();
        goto B305;

    B165:
        UnresolvedCall();
        goto B305;

    B166:
        UnresolvedCall();
        goto B305;

    B167:
        UnresolvedCall();
        goto B305;

    B168:
        UnresolvedCall();
        goto B305;

    B169:
        UnresolvedCall();
        goto B305;

    B170:
        UnresolvedCall();
        goto B305;

    B171:
        UnresolvedCall();
        goto B305;

    B172:
        UnresolvedCall();
        goto B305;

    B173:
        UnresolvedCall();
        goto B305;

    B174:
        UnresolvedCall();
        goto B305;

    B175:
        UnresolvedCall();
        goto B305;

    B176:
        UnresolvedCall();
        goto B305;

    B177:
        UnresolvedCall();
        goto B305;

    B178:
        UnresolvedCall();
        goto B305;

    B179:
        UnresolvedCall();
        goto B305;

    B180:
        UnresolvedCall();
        goto B305;

    B181:
        UnresolvedCall();
        goto B305;

    B182:
        UnresolvedCall();
        goto B305;

    B183:
        UnresolvedCall();
        goto B305;

    B184:
        UnresolvedCall();
        goto B305;

    B185:
        UnresolvedCall();
        goto B305;

    B186:
        UnresolvedCall();
        goto B305;

    B187:
        UnresolvedCall();
        goto B305;

    B188:
        UnresolvedCall();
        goto B305;

    B189:
        UnresolvedCall();
        goto B305;

    B190:
        UnresolvedCall();
        goto B305;

    B191:
        UnresolvedCall();
        goto B305;

    B192:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B194;

    B193:
        UnresolvedCall();
        goto B305;

    B194:
        if (x0 != 0) goto B196;

    B195:
        UnresolvedCall();
        goto B305;

    B196:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B198;

    B197:
        UnresolvedCall();
        goto B305;

    B198:
        UnresolvedCall();
        goto B305;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;
        goto B299;

    B299:
        // cmp w1, #1
        if (ArmCondition.NE) goto B306;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B304;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B303;
        UnresolvedCall();

    B303:
        CP.LogUtility.LogException(/* … */);
        goto B135;

    B304:
        UnresolvedCall();
        UnresolvedCall();

    B305:
        UnresolvedCall();

    B306:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreatePrivateRoom(string roomId)
    {
        TailCall(Sekai.SuperVirtualLive.RoomBase.UnLockJoin);
    }

    private RoomCreateOption CreateRoomOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        // cmp w0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    private void CreateRoomProperty()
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
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 != 0) goto B26;
        if (x8 == 0) goto B25;

    B26:
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B25;
        // cmp w8, #4
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B25;
        goto B24;

    B22:
        if (x0 == 0) goto B25;

    B24:
        TailCall(CP.Realtime.SyncProperty.AddSendData);

    B25:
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

    B2:
        SuperVirtualLive.RoomBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MultiplayCore.CreateMatchingId(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MultiplayCore.CreateMatchingId(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void JoinComeback()
    {
        SuperVirtualLive.ConnectionStorageCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailJumpIndirect(x4);

    B2:
        UnresolvedCall();
    }

    private void JoinComplete()
    {
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (w8 == 0) goto B40;

    B36:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B7;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        TailJumpIndirect(x2);

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B40:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B37;

    B7:
        if (x0 == 0) goto B33;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        CP.Realtime.Room.StopSync(/* … */);
        if (w8 == 0) goto B42;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        if (x0 == 0) goto B53;

    B17:
        UnresolvedCall();
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        if (x0 == 0) goto B33;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.MatchingRoom.CheckTemporaryVirtualLiveBootData(/* … */);
        if (x8 == 0) goto B47;
        CallIndirect(x9);
        goto B47;

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x0 == 0) goto B33;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        // cmp w8, #1
        if (ArmCondition.NE) goto B53;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        VirtualLiveUtility.IsSoloVirtualLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B47;
        CallIndirect(x9);

    B47:
        return;

    B33:
        UnresolvedCall();
    }

    private void JoinError()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void JoinOrCreatePublicRoom()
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
        SuperVirtualLive.MatchingRoom.CreateRoomOption(/* … */);
        if (x8 == 0) goto B19;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #3
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MultiplayCore.CreateMatchingId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B19;
        goto B17;

    B11:
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.LobbyJoinOrCreate);

    B12:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        if (x20 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B18;

    B16:

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B18:
        CallConstructor<CP.Realtime.EntryMatchmakeConditionPayload>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.SearchMatchmakeConditionPayload>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
    }

    public void JoinPrivateRoom(string roomId)
    {
        TailJumpIndirect(x4);
    }

    private void LobbyJoinOrCreate(int virtualLiveId, int scheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B15;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        CP.Realtime.Room.SetupStatusPreJoining(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnCreateRoom()
    {
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.JoinComplete);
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
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected override void OnEnterPlayer(string userId)
    {
        return;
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
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.JoinComplete);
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
        TailCall(Sekai.SuperVirtualLive.RoomBase.OnLeavePlayer);
    }

    protected override void OnLeaveRoom()
    {
        return;
    }

    protected override void OnLeaveRoomFailed()
    {
        return;
    }

    protected override void OnNetworkObjectDestroy(NetworkObject nobj)
    {
        return;
    }

    protected override void OnNetworkObjectInstantiated(NetworkObject nobj, GameObject go)
    {
        return;
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        TailCall(Sekai.SuperVirtualLive.RoomBase.OnPlayerPropertyChanged);
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        SuperVirtualLive.RoomBase.OnPush(/* … */);
        // cmp w8, #0x15
        if (ArmCondition.HI) goto B9;
        // tst w8, w9
        if (ArmCondition.EQ) goto B9;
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

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        SuperVirtualLive.RoomBase.OnResponse(/* … */);
        // cmp w8, #0x6d8
        if (ArmCondition.HI) goto B6;
        // cmp w21, #0x5dd
        if (ArmCondition.EQ) goto B10;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B8;
        goto B15;

    B6:
        // cmp w21, w8
        if (ArmCondition.EQ) goto B10;
        // cmp w21, w8
        if (ArmCondition.NE) goto B15;

    B8:
        // cmp w22, #1
        if (ArmCondition.NE) goto B16;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        CallIndirect(x9);
        goto B15;

    B10:
        // cmp w22, #1
        if (ArmCondition.NE) goto B16;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B15:
        return;

    B16:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B17:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        return;
    }

    protected override void OnRoomSyncComplete()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.JoinComplete);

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

    private void RejectAfterJoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ReserveRoom()
    {
        SuperVirtualLive.MatchingRoom.CreateRoomOption(/* … */);
        TailCall(Sekai.SuperVirtualLive.RoomBase.Create);
    }

    protected override void ResponseJoinPostProcess(uint cmd, uint status, byte[] payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w20, #1
        if (ArmCondition.NE) goto B14;
        // cmp w19, w8
        if (ArmCondition.EQ) goto B13;
        // cmp w19, w8
        if (ArmCondition.NE) goto B15;

    B13:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Realtime.Room.SetupRoomSyncData(/* … */);
        CP.Realtime.Room.set_RoomId(/* … */);
        CP.Realtime.Room.CallJoinPatternProcessInternal(/* … */);
        return;

    B14:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B15:
        TailCall(Sekai.SuperVirtualLive.RoomBase.ResponseJoinPostProcess);
    }

    private void SendPrivateRoomInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PrivateRoomNumberPayload>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PatchPrivateRoomInfoAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
        goto B23;

    B7:
        UnresolvedCall();
        goto B23;

    B8:
        UnresolvedCall();
        goto B23;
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
        if (ArmCondition.NE) goto B24;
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

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupComeBack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.ConnectionStorageCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        SuperVirtualLive.MatchingRoom.CreateRoomProperty(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.CreatePlayerPropaties);

    B5:
        UnresolvedCall();
    }

    public void SetupCreatePrivateRoom(int virtualLiveId, int virtualLiveScheduleId, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.CreateRoomProperty);

    B5:
        if (x20 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupPrivateRoom(RoomBase.PrivateRoomBehaviour behaviour, int virtualLiveId, int virtualLiveScheduleId, int roomNumber, Action<int> onJoined, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.MatchingRoom.CreateRoomProperty(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        SuperVirtualLive.MatchingRoom.CreatePlayerPropaties(/* … */);
        goto B7;

    B5:
        if (x20 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupReserveRoom(Action onError)
    {
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(CP.Realtime.SyncProperty.ClearSendData);

    B7:
        UnresolvedCall();
    }

    public void StartComeback(Action<int> onJoined, Action onError)
    {
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.ConnectionStorageCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        TailCall(Sekai.SuperVirtualLive.MatchingRoom.SetupComeBack);

    B3:
        if (x19 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void StartPublicMaching(int virtualLiveId, int virtualLiveScheduleId, Action<int> onJoined, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        SuperVirtualLive.RoomBase.SetupMasterData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.MatchingRoom.CreateRoomProperty(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        SuperVirtualLive.MatchingRoom.CreatePlayerPropaties(/* … */);
        goto B7;

    B5:
        if (x20 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public Action<string> get_OnReserveComplete()
    {
        return Result();
    }

    public void set_OnReserveComplete(Action<string> value)
    {
        TailCall(Unresolved);
    }

}
