// Sekai.Multiplay.MultiLiveUtility
namespace Sekai.Multiplay;

class MultiLiveUtility
{
    public static float CalcAddScore(float baseScore, FeverMode mode)
    {
        // cmp w8, #2
        return Result();
    }

    public static int CalcComboCountWhileFeverBegin(NoteBase[] noteBases, EventBase[] eventBases)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x24 == 0) goto B28;
        if (x20 == 0) goto B40;
        // cmp w9, #1
        if (ArmCondition.LT) goto B29;
        goto B36;

    B35:
        // cmp x26, x8
        if (ArmCondition.GE) goto B30;

    B36:
        if (x8 == 0) goto B35;
        // cmp w12, w11
        if (ArmCondition.LO) goto B35;
        // cmp x10, x9
        if (ArmCondition.NE) goto B35;
        // cmp w9, #1
        if (ArmCondition.LT) goto B35;
        goto B14;

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w19, w8
        if (ArmCondition.GE) goto B35;

    B14:
        if (x8 == 0) goto B28;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B35;
        if (w8 == 0) goto B19;
        if (x23 != 0) goto B38;
        goto B39;

    B19:
        UnresolvedCall();
        if (x23 != 0) goto B38;

    B39:
        if (w9 != 0) goto B37;
        UnresolvedCall();
        goto B37;

    B40:
        // cmp w9, #1
        if (ArmCondition.LT) goto B29;
        goto B41;

    B24:
        if (ArmCondition.EQ) goto B29;

    B41:
        if (x10 == 0) goto B24;
        // cmp w12, w11
        if (ArmCondition.LO) goto B24;
        // cmp x10, x8
        if (ArmCondition.NE) goto B24;

    B28:
        UnresolvedCall();

    B29:

    B30:
        return Result();
    }

    public static void CheckStatusAndReportOwn()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        MultiLiveLocalCacheData.LoadFromStorage(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<PostUserMultiLivePenaltyAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;

    B8:
        UnresolvedCall();
    }

    public static int CompareDescending(int lhs, int rhs)
    {
        // cmp w0, w1
        return Result();
    }

    public static int CompareRows(MultiLiveUtility.MemberRankRow lhs, MultiLiveUtility.MemberRankRow rhs)
    {
        // cmp w8, w9
        if (w8 == 0) goto B2;

    B1:
        return Result();

    B2:
        // cmp w8, w9
        if (w8 != 0) goto B1;
        // cmp w8, w9
        if (w8 != 0) goto B1;
        // cmp w8, w9
        return Result();
    }

    private static MultiLiveFormationData CreateFormationData(PlayerInfo member)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MultiLiveFormationData>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        return Result();

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveFormationData>(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MultiLiveFormationData CreateFormationDataBySelf(int characterId, int cardId)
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
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UserDataManager.GetCard(/* … */);
        if (w8 == 0) goto B21;
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        if (x0 == 0) goto B22;

    B8:
        UnresolvedCall();
        CallConstructor<MultiLiveFormationData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        _ = UserCharacterCostume3D.UnitType;
        if (x21 == 0) goto B31;
        goto B30;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B17:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B29;

    B21:
        UnresolvedCall();
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        if (x0 != 0) goto B8;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B25:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveFormationData>(/* … */);

    B30:
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MultiLiveFormationData[] CreateFormationDatas(List<PlayerInfo> members, int musicId, int maxPlayer)
    {
        // Generated implementations: 2, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B342;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B342:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B143;
        MasterDataManager.GetMasterMusicAll(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 == 0) goto B298;

    B297:
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x8 == 0) goto B143;
        goto B11;

    B8:
        if (w8 != 0) goto B297;

    B298:
        UnresolvedCall();
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 != 0) goto B6;

    B10:

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B143;
        if (x8 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B15:
        UnresolvedCall();
        CallConstructor<MultiLiveFormationData>(/* … */);
        if (x25 == 0) goto B300;
        UnresolvedCall();
        if (x0 == 0) goto B141;

    B300:
        // cmp x23, x8
        if (ArmCondition.HS) goto B140;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B15;

    B19:
        if (x21 == 0) goto B148;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B149;
        if (x8 == 0) goto B150;
        if (x8 == 0) goto B151;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B152;
        UnresolvedCall();
        if (x8 == 0) goto B153;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B345;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B345:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, w24
        // cmp w23, #1
        if (ArmCondition.LT) goto B350;
        if (x8 == 0) goto B348;
        goto B347;

    B346:
        // cmp w23, w21
        if (ArmCondition.EQ) goto B350;

    B347:
        // cmp w26, w21
        if (ArmCondition.EQ) goto B346;
        UnresolvedCall();
        goto B346;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        goto B111;

    B348:
        if (w26 != 0) goto B173;
        // cmp w8, w23
        if (ArmCondition.NE) goto B173;

    B350:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B159;
        // cmp w8, #1
        if (ArmCondition.LT) goto B315;
        goto B354;

    B353:
        // cmp w27, w8
        if (ArmCondition.GE) goto B356;

    B354:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B353;
        if (x24 == 0) goto B142;
        UnresolvedCall();
        goto B353;

    B356:

    B315:
        if (x24 == 0) goto B160;
        // cmp w9, w8
        if (ArmCondition.NE) goto B101;
        Multiplay.MultiLiveUtility.CreateFormationData(/* … */);
        if (x0 == 0) goto B359;
        UnresolvedCall();
        if (x0 == 0) goto B166;

    B359:
        // cmp w26, w8
        if (ArmCondition.HS) goto B163;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LT) goto B361;
        if (x22 == 0) goto B169;
        if (x21 == 0) goto B170;

    B322:
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Multiplay.MultiLiveUtility.CreateFormationData(/* … */);
        if (x0 == 0) goto B323;
        UnresolvedCall();
        if (x0 == 0) goto B145;

    B323:
        // cmp w28, w8
        if (ArmCondition.HS) goto B144;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B322;

    B361:
        // cmp w9, w8
        if (ArmCondition.LE) goto B111;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B171;
        if (x8 == 0) goto B172;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        if (x24 != 0) goto B362;
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B362:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x28 == 0) goto B120;
        UnresolvedCall();
        if (x0 == 0) goto B174;
        if (w1 == 0) goto B175;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B176;
        // cmp w1, #2
        if (ArmCondition.LS) goto B177;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B178;
        // cmp w1, #4
        if (ArmCondition.LS) goto B179;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B332;
        if (x23 == 0) goto B181;

    B329:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x21, x8
        if (ArmCondition.HS) goto B182;
        if (x0 == 0) goto B192;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B194;
        // cmp x21, x8
        if (ArmCondition.HS) goto B146;
        // cmp x21, x8
        if (ArmCondition.LT) goto B329;

    B332:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B112;
        goto B365;

    B364:
        // cmp w24, w8
        if (ArmCondition.GE) goto B112;

    B365:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B364;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B154;
        if (x26 == 0) goto B156;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B155;
        if (x25 == 0) goto B157;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B364;

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B162;
        if (x0 == 0) goto B104;
        UnresolvedCall();
        if (x0 == 0) goto B167;

    B104:
        if (w8 == 0) goto B164;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B107;
        UnresolvedCall();
        if (x0 == 0) goto B168;

    B107:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B165;
        UnresolvedCall();
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        CP.LogUtility.LogError(/* … */);

    B111:
        return Result();

    B112:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B180;
        // cmp w8, #1
        if (x25 == 0) goto B127;
        if (ArmCondition.LT) goto B366;
        goto B117;

    B337:
        // cmp x21, x8
        if (ArmCondition.GE) goto B366;

    B117:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B337;
        if (x24 == 0) goto B161;
        UnresolvedCall();
        goto B337;

    B120:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B183;
        if (x8 == 0) goto B184;
        if (x8 == 0) goto B185;
        UnresolvedCall();
        if (x20 == 0) goto B186;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        CP.LogUtility.LogError(/* … */);
        goto B111;

    B127:
        if (ArmCondition.GE) goto B190;

    B366:
        if (ArmCondition.LE) goto B111;
        if (x22 == 0) goto B187;
        if (x21 == 0) goto B188;
        if (x24 == 0) goto B340;

    B133:
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B135;
        UnresolvedCall();

    B135:
        DeckUtility.GetCardIdByGameCharacter(/* … */);
        Multiplay.MultiLiveUtility.CreateFormationDataBySelf(/* … */);
        if (x0 == 0) goto B137;
        UnresolvedCall();
        if (x0 == 0) goto B158;

    B137:
        // cmp w27, w8
        if (ArmCondition.HS) goto B147;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (ArmCondition.NE) goto B133;
        goto B111;

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();
        UnresolvedCall();

    B142:
        UnresolvedCall();
        goto B294;

    B143:
        UnresolvedCall();

    B144:
        UnresolvedCall();
        goto B294;

    B145:
        UnresolvedCall();
        UnresolvedCall();
        goto B294;

    B146:
        UnresolvedCall();
        goto B294;

    B147:
        UnresolvedCall();
        goto B294;

    B148:
        UnresolvedCall();
        UnresolvedCall();

    B149:
        UnresolvedCall();
        goto B294;

    B150:
        UnresolvedCall();
        goto B294;

    B151:
        UnresolvedCall();
        goto B294;

    B152:
        UnresolvedCall();
        goto B294;

    B153:
        UnresolvedCall();
        goto B294;

    B154:
        UnresolvedCall();
        goto B294;

    B155:
        UnresolvedCall();
        goto B294;

    B156:
        UnresolvedCall();
        goto B294;

    B157:
        UnresolvedCall();
        goto B294;

    B158:
        UnresolvedCall();
        UnresolvedCall();
        goto B294;

    B159:
        UnresolvedCall();
        goto B294;

    B160:
        UnresolvedCall();
        goto B294;

    B161:
        UnresolvedCall();
        goto B294;

    B162:
        UnresolvedCall();
        goto B294;

    B163:
        UnresolvedCall();
        goto B294;

    B164:
        UnresolvedCall();
        goto B294;

    B165:
        UnresolvedCall();
        goto B294;

    B166:
        UnresolvedCall();
        UnresolvedCall();
        goto B294;

    B167:
        UnresolvedCall();
        UnresolvedCall();
        goto B294;

    B168:
        UnresolvedCall();
        UnresolvedCall();
        goto B294;

    B169:
        UnresolvedCall();
        goto B294;

    B170:
        UnresolvedCall();
        goto B294;

    B171:
        UnresolvedCall();
        goto B294;

    B172:
        UnresolvedCall();
        goto B294;

    B173:
        UnresolvedCall();
        goto B294;

    B174:
        UnresolvedCall();
        goto B294;

    B175:
        UnresolvedCall();
        goto B294;

    B176:
        UnresolvedCall();
        goto B294;

    B177:
        UnresolvedCall();
        goto B294;

    B178:
        UnresolvedCall();
        goto B294;

    B179:
        UnresolvedCall();
        goto B294;

    B180:
        UnresolvedCall();
        goto B294;

    B181:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B191;

    B182:
        UnresolvedCall();
        goto B294;

    B183:
        UnresolvedCall();
        goto B294;

    B184:
        UnresolvedCall();
        goto B294;

    B185:
        UnresolvedCall();
        goto B294;

    B186:
        UnresolvedCall();
        goto B294;

    B187:
        UnresolvedCall();
        goto B294;

    B188:
        UnresolvedCall();
        goto B294;

    B340:
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B294;

    B190:
        UnresolvedCall();
        goto B294;

    B191:
        if (x0 != 0) goto B193;

    B192:
        UnresolvedCall();
        goto B294;

    B193:
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 != 0) goto B195;

    B194:
        UnresolvedCall();
        goto B294;

    B195:
        UnresolvedCall();
        goto B294;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;

    B288:
        // cmp w1, #1
        if (ArmCondition.NE) goto B295;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B293;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B292;
        UnresolvedCall();

    B292:
        CP.LogUtility.LogException(/* … */);
        goto B111;

    B293:
        UnresolvedCall();
        UnresolvedCall();

    B294:
        UnresolvedCall();

    B295:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static RoomUserBasicInfo CreateMyBasicInfo()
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

    B2:
        UnresolvedCall();
        CallConstructor<MultiLive.RoomUserBasicInfo>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B145;
        if (x8 == 0) goto B146;
        if (x8 == 0) goto B147;
        if (x20 == 0) goto B148;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B149;
        if (x8 == 0) goto B150;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B151;
        if (x0 == 0) goto B152;
        UserDataManager.GetCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B153;
        if (x0 == 0) goto B154;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B155;
        if (x0 == 0) goto B156;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B420;
        UnresolvedCall();

    B420:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B157;
        if (x0 == 0) goto B158;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B159;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B160;
        MasterDataManager.GetMasterCostume3D(/* … */);
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B161;
        if (x8 == 0) goto B162;
        if (x8 == 0) goto B163;
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        if (x20 == 0) goto B164;
        if (x21 == 0) goto B165;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        _ = TotalPowerDataModel.TotalPower;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B167;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B372;

    B370:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B125;
        if (x8 == 0) goto B126;
        // cmp w21, w8
        if (ArmCondition.GE) goto B373;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B199;
        if (x0 == 0) goto B203;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x2 == 0) goto B205;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B370;

    B372:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B125;
        if (x8 == 0) goto B126;
        // cmp w8, #1
        if (ArmCondition.GE) goto B410;

    B373:
        if (x23 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B42;
        if (x27 == 0) goto B191;
        UnresolvedCall();

    B42:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B45;
        if (x27 == 0) goto B192;
        UnresolvedCall();

    B45:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B48;
        if (x27 == 0) goto B193;
        UnresolvedCall();

    B48:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B379;
        if (x27 == 0) goto B194;
        UnresolvedCall();

    B379:
        // cmp w9, w8
        if (ArmCondition.NE) goto B381;
        if (x27 != 0) goto B423;
        UnresolvedCall();
        goto B360;

    B381:
        if (x27 == 0) goto B195;
        UnresolvedCall();

    B423:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B390;
        if (x21 == 0) goto B184;
        if (x28 == 0) goto B185;
        if (x22 == 0) goto B189;

    B386:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x23, x8
        if (ArmCondition.HS) goto B190;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B201;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B207;
        // cmp x23, x8
        if (ArmCondition.HS) goto B210;
        // cmp x23, x8
        if (ArmCondition.HS) goto B127;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B386;

    B390:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B169;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B393;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B197;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLive.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();
        goto B75;

    B393:
        UnresolvedCall();
        CallConstructor<MultiLive.RoomUserHonorInfo>(/* … */);
        UnresolvedCall();

    B75:
        UnresolvedCall();
        if (x0 == 0) goto B170;
        if (w1 == 0) goto B171;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B172;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B424;
        goto B81;

    B396:
        // cmp x23, x8
        if (ArmCondition.GE) goto B424;

    B81:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B141;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLive.RoomUserHonorInfo>(/* … */);
        if (x19 == 0) goto B139;
        if (x21 == 0) goto B397;
        UnresolvedCall();
        if (x0 == 0) goto B143;

    B397:
        // cmp x23, x8
        if (ArmCondition.HS) goto B137;
        UnresolvedCall();
        goto B396;

    B91:
        UnresolvedCall();
        CallConstructor<MultiLive.RoomUserHonorInfo>(/* … */);
        if (x19 == 0) goto B142;
        if (x21 == 0) goto B398;
        UnresolvedCall();
        if (x0 == 0) goto B144;

    B398:
        // cmp x23, x8
        if (ArmCondition.HS) goto B138;
        UnresolvedCall();
        goto B396;

    B424:
        _ = UserCharacterCostume3D.UnitType;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B174;
        if (x9 == 0) goto B175;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B176;
        if (x0 == 0) goto B177;
        _ = UserConfig.FriendRequestStatus;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B178;
        if (w8 == 0) goto B179;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B180;
        // cmp w8, #2
        if (ArmCondition.LS) goto B181;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B182;
        // cmp w8, #4
        if (ArmCondition.LS) goto B183;
        // cmp w8, #1
        if (ArmCondition.LT) goto B408;

    B425:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B135;
        if (x8 == 0) goto B132;
        // cmp x24, x9
        if (ArmCondition.HS) goto B130;
        if (x25 == 0) goto B133;
        // cmp x24, x8
        if (ArmCondition.HS) goto B129;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B131;
        UserDataManager.GetCharacter(/* … */);
        if (x0 == 0) goto B136;
        // cmp x24, x8
        if (ArmCondition.HS) goto B128;
        // cmp x24, x8
        if (ArmCondition.LT) goto B425;

    B408:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B409;
        UserDataManager.GetUserPlayerFrame(/* … */);
        if (x0 == 0) goto B416;
        goto B426;

    B416:

    B426:
        UnresolvedCall();
        CardMemorialUtility.ShouldPlayMemorialAnimation(/* … */);

    B124:
        return Result();

    B125:
        UnresolvedCall();
        goto B360;

    B126:
        UnresolvedCall();
        goto B360;

    B127:
        UnresolvedCall();
        goto B360;

    B128:
        UnresolvedCall();
        goto B360;

    B129:
        UnresolvedCall();
        goto B360;

    B130:
        UnresolvedCall();
        goto B360;

    B131:
        UnresolvedCall();
        goto B360;

    B132:
        UnresolvedCall();
        goto B360;

    B133:
        UnresolvedCall();
        goto B360;

    B134:
        UnresolvedCall();
        goto B360;

    B135:
        UnresolvedCall();
        goto B360;

    B136:
        UnresolvedCall();
        goto B360;

    B137:
        UnresolvedCall();
        goto B360;

    B138:
        UnresolvedCall();
        goto B360;

    B139:
        UnresolvedCall();
        goto B360;

    B140:
        UnresolvedCall();
        goto B360;

    B141:
        UnresolvedCall();
        goto B360;

    B142:
        UnresolvedCall();
        goto B360;

    B143:
        UnresolvedCall();
        UnresolvedCall();
        goto B360;

    B144:
        UnresolvedCall();
        UnresolvedCall();
        goto B360;

    B145:
        UnresolvedCall();
        goto B360;

    B146:
        UnresolvedCall();
        goto B360;

    B147:
        UnresolvedCall();
        goto B360;

    B148:
        UnresolvedCall();
        goto B360;

    B149:
        UnresolvedCall();
        goto B360;

    B150:
        UnresolvedCall();
        goto B360;

    B151:
        UnresolvedCall();
        goto B360;

    B152:
        UnresolvedCall();
        goto B360;

    B153:
        UnresolvedCall();
        goto B360;

    B154:
        UnresolvedCall();
        goto B360;

    B155:
        UnresolvedCall();
        goto B360;

    B156:
        UnresolvedCall();
        goto B360;

    B157:
        UnresolvedCall();
        goto B360;

    B158:
        UnresolvedCall();
        goto B360;

    B159:
        UnresolvedCall();
        goto B360;

    B160:
        UnresolvedCall();
        goto B360;

    B161:
        UnresolvedCall();
        goto B360;

    B162:
        UnresolvedCall();
        goto B360;

    B163:
        UnresolvedCall();
        goto B360;

    B164:
        UnresolvedCall();
        goto B360;

    B165:
        UnresolvedCall();
        goto B360;

    B166:
        UnresolvedCall();
        goto B360;

    B167:
        UnresolvedCall();
        goto B360;

    B168:
        UnresolvedCall();
        goto B360;

    B169:
        UnresolvedCall();
        goto B360;

    B170:
        UnresolvedCall();
        goto B360;

    B171:
        UnresolvedCall();
        goto B360;

    B172:
        UnresolvedCall();
        goto B360;

    B173:
        UnresolvedCall();
        goto B360;

    B174:
        UnresolvedCall();
        goto B360;

    B175:
        UnresolvedCall();
        goto B360;

    B176:
        UnresolvedCall();
        goto B360;

    B177:
        UnresolvedCall();
        goto B360;

    B178:
        UnresolvedCall();
        goto B360;

    B179:
        UnresolvedCall();
        goto B360;

    B180:
        UnresolvedCall();
        goto B360;

    B181:
        UnresolvedCall();
        goto B360;

    B182:
        UnresolvedCall();
        goto B360;

    B183:
        UnresolvedCall();
        goto B360;

    B409:
        UnresolvedCall();
        goto B360;

    B184:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B360;

    B185:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B190;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B201;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B207;
        UnresolvedCall();
        goto B360;

    B189:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B200;

    B190:
        UnresolvedCall();
        goto B360;

    B191:
        UnresolvedCall();
        goto B360;

    B192:
        UnresolvedCall();
        goto B360;

    B193:
        UnresolvedCall();
        goto B360;

    B194:
        UnresolvedCall();
        goto B360;

    B195:
        UnresolvedCall();
        goto B360;

    B196:
        UnresolvedCall();
        goto B360;

    B197:
        UnresolvedCall();
        goto B360;

    B410:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B202;

    B199:
        UnresolvedCall();
        goto B360;

    B200:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 != 0) goto B206;

    B201:
        UnresolvedCall();
        goto B360;

    B202:
        if (x0 != 0) goto B204;

    B203:
        UnresolvedCall();
        goto B360;

    B204:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B208;

    B205:
        UnresolvedCall();
        goto B360;

    B206:
        UserDataManager.GetCard(/* … */);
        if (x0 != 0) goto B209;

    B207:
        UnresolvedCall();
        goto B360;

    B208:
        UnresolvedCall();
        goto B360;

    B209:
        if (w8 != 0) goto B211;

    B210:
        UnresolvedCall();
        goto B360;

    B211:
        UnresolvedCall();
        goto B360;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;
        goto B354;

    B354:
        // cmp w1, #1
        if (ArmCondition.NE) goto B361;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B359;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B358;
        UnresolvedCall();

    B358:
        CP.LogUtility.LogException(/* … */);
        goto B124;

    B359:
        UnresolvedCall();
        UnresolvedCall();

    B360:
        UnresolvedCall();

    B361:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ValueTuple<int, string> DeterminePublishLobbyCore(MultiliveLobbyType lobbyType, MultiLiveRoomBase room, string freeKey, string veteranKey)
    {
        // Generated implementations: 3, 124 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterMultiLiveLobbyMap(/* … */);
        if (x0 == 0) goto B45;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x23 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x23 == 0) goto B17;

    B14:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B20;
        goto B45;

    B16:
        UnresolvedCall();
        if (x23 != 0) goto B14;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B45;

    B20:
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x26 == 0) goto B45;
        // cmp w9, w10
        if (ArmCondition.GE) goto B26;

    B25:
        if (x25 == 0) goto B45;

    B26:
        if (x0 == 0) goto B45;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x26 == 0) goto B41;

    B30:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B53;
        MultiLive.MultiLiveRoomBase.GetPlayerInfo(/* … */);
        if (x8 == 0) goto B55;
        // cmp w8, w9
        if (ArmCondition.GE) goto B30;
        if (x25 == 0) goto B48;
        goto B43;

    B41:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B46;

    B42:

    B43:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B45:
        UnresolvedCall();

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B57;

    B49:

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B54;

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        MultiLive.MultiLiveRoomBase.GetPlayerInfo(/* … */);
        if (x8 != 0) goto B56;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<int, string> DeterminePublishLobbyForCheerful(MultiLiveRoomBase room)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Multiplay.MultiLiveUtility.DeterminePublishLobbyCore);
    }

    public static ValueTuple<int, string> DeterminePublishLobbyForNormal(MultiLiveRoomBase room)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Multiplay.MultiLiveUtility.DeterminePublishLobbyCore);
    }

    public static void DisconnectMultiLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B7;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus);

    B7:
        UnresolvedCall();
    }

    public static bool ExecuteFeverEventProcess(EventBase execEvent, ref LiveScore score, int comboCountWhileFeverBegin, FeverMode feverMode, LiveViewBase[] views, ref bool isFeverTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:

    B6:
        // cmp w9, w11
        if (ArmCondition.LO) goto B10;
        // cmp x11, x10
        if (ArmCondition.NE) goto B10;
        // cmp w10, #1
        if (ArmCondition.NE) goto B10;
        Core.Live.LiveViewExt.StartMultiLiveFeverMode(/* … */);

    B10:
        // cmp w9, w11
        if (ArmCondition.LO) goto B22;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B23;

    B22:
        return Result();

    B15:
        return Result();

    B16:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B18;
        Core.Live.LiveViewExt.StartMultiLiveFeverCharge(/* … */);
        goto B6;

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        Core.Live.LiveViewExt.EndMultiLiveFeverMode(/* … */);
        return Result();

    B18:
        goto B6;
    }

    public static LiveType GetCurrentLiveType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return Result();

    B7:
        // cmp w8, #1
        return Result();

    B8:
        UnresolvedCall();
    }

    public static string GetCurrentMusicBundleName(MasterMusicAllModel masterMusicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B13;

    B12:
        goto B15;

    B13:
        // cmp x10, x9
        if (ArmCondition.NE) goto B15;
        // cmp w8, #1

    B15:
        if (x20 == 0) goto B6;
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.MasterMusicVocalModel.get_AssetBundleName);

    B6:
        UnresolvedCall();
    }

    public static FeverMode GetFeverModeFrom(int memberCountOnBoot, int joinedFeverModeMemberCount, int feverCount, int totalFeverCount, float requireFeverProgress, float requireSuperFeverProgress)
    {
        // cmp w0, #5
        if (ArmCondition.LT) goto B3;
        // cmp w1, #2
        if (ArmCondition.LT) goto B3;
        // fcmp s2, s0
        // fcmp s2, s1
        return Result();

    B3:
        // fcmp s2, s0
        return Result();
    }

    public static void GetFeverModeParameter(out float feverProgress, out float superFeverProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public static LiveType GetLiveType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B8;
        // cmp w12, w11
        if (ArmCondition.HS) goto B9;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        return Result();

    B11:
        UnresolvedCall();
    }

    public static LiveType GetLiveTypeEnum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        // cmp x10, x9
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MenuScreenType GetMultiRoomSelectScreenType()
    {
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B4;
        EventUtility.IsParticipatedCheerfulCarnival(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        return Result();
    }

    public static float GetResultAutoDisconnectTime()
    {
        _ = ClientConfig.MultiLive.ResultAutoDisconnectTime;
        // fcmp s0, #0.0
        return Result();
    }

    public static int[] GetValidMusicIdArray(MusicDifficulty[] allowedDifficulties)
    {
        // Generated implementations: 2, 56 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x1 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    private static string GetWordingKeyByErrorCode(ErrorReason errorReason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w19, #0x192
        // cmp w19, #0x193
        // cmp w19, #0x190
        // cmp w19, #0x12e
        // cmp w19, #0x191
        // cmp w19, #0xc8
        // cmp w19, #0x69
        // cmp w19, #0x67
        // cmp w19, #0x66
        // cmp w19, #0x65
        // cmp w19, #0x66
        // cmp w19, #0xc8
        return Result();
    }

    public static void HideCountDown()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private static void HideLoadScreen(MenuScreenType loadingScreen)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerLiveLoadingBase.ReturnScreen);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public static void HideLoadScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerLiveLoadingBase.ReturnScreen);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public static bool IsActiveDisconnectDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B18;
        goto B16;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B18:
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return Result();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.IsActiveDialog);

    B16:
        UnresolvedCall();
    }

    public static bool IsPenalty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = UserDataManager.IsMultiLivePenalty;
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = UserDataManager.MultiLivePenaltyEndAt;
        if (x19 == 0) goto B11;

    B16:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsReportNeededAPIState(APIState apiState)
    {
        // cmp w0, #4
        // ccmp w0, #1, #4, ne
        return Result();
    }

    private static bool IsValidRandomMusic(int musicId, MusicDifficulty[] allowedDifficulties, long currentTime)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.MusicUtility.IsValidRandomPickMusic);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static Dictionary<long, int> RankRowsByCompetition(List<MultiLiveUtility.MemberRankRow> rows)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B5:
        goto B8;

    B6:

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B16;

    B8:
        // cmp w21, w22
        if (ArmCondition.EQ) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w24, w8
        if (w8 != 0) goto B12;
        // cmp w28, w8
        if (w8 != 0) goto B12;
        // cmp w27, w8
        if (w8 == 0) goto B14;

    B12:
        // cmp w8, #1
        if (ArmCondition.GE) goto B6;
        goto B7;

    B14:
        // cmp w26, w8
        if (ArmCondition.GT) goto B6;
        goto B7;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static void RemoveCheerfulCarnivalVersusMatchAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void RemoveLiveBoostPresent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void RemoveMusicSelectBackground()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void RemoveStampScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static int SaveConsumedBoostCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        CP.MathUtility.ClampMax(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;
        goto B14;
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogException(/* … */);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B12:
        if (x20 == 0) goto B14;
        UserDataManager.set_LiveBeforeBoost(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowDissolutionDialog(Action onOK, MenuScreenType loadScreenType, string messageKey = "MSG_MULTI_DISSOLUSION")
    {
        // Generated implementations: 1, 68 bytes total.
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
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        Multiplay.MultiLiveUtility.RemoveLiveBoostPresent(/* … */);
        EventUtility.RemoveCheerfulCarnivalAnnounce(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.EnableTapScreenForce(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B18;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x19 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Object.set_name);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public static void ShowDissolutionDialogYesNo(Action onOK, Action onNG, MenuScreenType loadScreenType, string messageKey = "MSG_MULTI_DISSOLUSION", string headerKey = "WORD_DISSOLUSION")
    {
        // Generated implementations: 2, 136 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        Multiplay.MultiLiveUtility.RemoveLiveBoostPresent(/* … */);
        EventUtility.RemoveCheerfulCarnivalAnnounce(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.EnableTapScreenForce(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x19 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Object.set_name);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public static void ShowDissolutionPartyDialog(Action onOK)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.EnableTapScreenForce(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.GetActiveDialog(/* … */);
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B21;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B12:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (x19 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Object.set_name);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public static SubWindowDialog ShowErrorDialogWithErrorCode(ErrorReason errorReason, Action onClose, string messageWordingKey, string titleKey = "WORD_API_ERROR")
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.IsActiveDialog(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.GetActiveDialog(/* … */);
        if (x0 == 0) goto B30;
        // cmp w11, w10
        if (ArmCondition.HS) goto B32;

    B30:
        return Result();

    B13:
        // cmp w19, #0x190
        if (ArmCondition.NE) goto B16;
        Multiplay.MultiLiveUtility.CheckStatusAndReportOwn(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B17;
        goto B18;

    B16:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B18;

    B17:
        Multiplay.MultiLiveUtility.GetWordingKeyByErrorCode(/* … */);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B28;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B32:
        // cmp x9, x8
        return Result();

    B28:
        UnresolvedCall();
    }

    public static Common1ButtonDialog ShowErrorDisconnectedDialog(Action onOK, bool enableReport, MenuScreenType loadScreenType, string messgeKey = "MSG_MULTIPLAY_ERROR_DISCONNECT", string headerKey = "WORD_DISCONNECT")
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        Multiplay.MultiLiveUtility.RemoveLiveBoostPresent(/* … */);
        EventUtility.RemoveCheerfulCarnivalAnnounce(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.EnableTapScreenForce(/* … */);
        if (w21 == 0) goto B13;
        Multiplay.MultiLiveUtility.CheckStatusAndReportOwn(/* … */);
        if (w8 != 0) goto B25;
        goto B14;

    B13:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (w8 != 0) goto B25;

    B14:
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B24;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B23;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B20:
        if (x23 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.Object.set_name(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public static Common1ButtonDialog ShowErrorDisconnectedDialog(Action onOK, bool enableReport, string messgeKey = "MSG_MULTIPLAY_ERROR_DISCONNECT")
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
        if (x21 == 0) goto B20;
        UnresolvedCall();
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.EnableTapScreenForce(/* … */);
        if (w20 == 0) goto B8;
        Multiplay.MultiLiveUtility.CheckStatusAndReportOwn(/* … */);
        goto B9;

    B8:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);

    B9:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x19 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.Object.set_name(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public static ScreenLayerLiveBoostPresent ShowLiveBoostPresent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.AddScreen(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        goto B28;

    B15:
        UnresolvedCall();
        goto B28;

    B16:
        UnresolvedCall();
        goto B28;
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
        return Result();

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ScreenLayerStamp ShowStampScreen(ScreenLayerStamp.StampSetMode setMode, MultiLiveStamp.StampSize size, ScreenLayerStamp.LiveMode liveMode, bool isAllow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.AddScreen(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        ScreenLayerStamp.SetStampSize(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        goto B34;

    B16:
        UnresolvedCall();
        goto B34;

    B17:
        UnresolvedCall();
        goto B34;

    B18:
        UnresolvedCall();
        goto B34;
        goto B27;
        goto B21;

    B21:
        goto B28;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ScreenLayerMultiLiveCountDown StartCountDown(int sec, Action OnFinished, bool enableFallback = false)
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
        if (x0 == 0) goto B32;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x23 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B28;

    B8:

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.AddScreen(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w25 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        MultiLive.MultiLiveRoomBase.StartCountDownTimer(/* … */);

    B72:
        if (x22 == 0) goto B37;
        ScreenLayerMultiLiveCountDown.StartCountdown(/* … */);
        if ((w25 & (1UL << 0)) != 0) goto B29;
        MultiLive.MultiLiveRoomBase.ConsumeMissedCountDownEnd(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        ScreenLayerMultiLiveCountDown.OnUpdateCountDownTimer(/* … */);
        goto B29;

    B28:
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B75:

    B29:
        return Result();

    B30:
        if (w8 != 0) goto B11;
        goto B10;

    B32:
        UnresolvedCall();
        goto B59;

    B33:
        UnresolvedCall();
        goto B59;

    B34:
        UnresolvedCall();
        goto B59;

    B35:
        UnresolvedCall();
        goto B59;

    B36:
        UnresolvedCall();
        goto B59;

    B37:
        UnresolvedCall();
        goto B59;
        goto B52;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B52;
        goto B44;

    B44:
        goto B53;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        CP.LogUtility.LogException(/* … */);
        goto B29;

    B58:
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void TransitionMatchingRoom(MenuScreenType roomSelectScreen, MenuScreenType matchingScreen)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        Multiplay.MultiLiveUtility.RemoveMusicSelectBackground(/* … */);
        if (w20 == 0) goto B8;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.PushScreenStack(/* … */);
        if (w20 == 0) goto B31;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.PushScreenStack(/* … */);

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerHeader.set_EnableButton(/* … */);
        TailCall(Sekai.ScreenLayerHeader.set_EnableBackUIScreen);

    B19:
        UnresolvedCall();
    }

    public static void TransitionMultiRoomSelect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B40;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x25
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B10;
        EventUtility.IsParticipatedCheerfulCarnival(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B30;
        goto B29;

    B10:
        if (w8 != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.PushScreenStack(/* … */);
        if (w19 == 0) goto B36;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        goto B39;

    B36:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;

    B39:
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B40:
        UnresolvedCall();
    }

    public static void TransitionMultiRoomSelect(MenuScreenType roomSelectScreen)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Multiplay.MultiLiveUtility.RemoveMusicSelectBackground(/* … */);
        Multiplay.MultiLiveUtility.RemoveCheerfulCarnivalVersusMatchAnimation(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Multiplay.MultiLiveUtility.RemoveMusicSelectBackground(/* … */);
        Multiplay.MultiLiveUtility.RemoveCheerfulCarnivalVersusMatchAnimation(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, w19
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x19 == 0) goto B20;
        ScreenLayerHeader.set_EnableButton(/* … */);
        TailCall(Sekai.ScreenLayerHeader.set_EnableBackUIScreen);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public static void UpdateMultiLivePlayStatus(bool isPlaying, string liveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MultiLiveLocalCacheData.LoadFromStorage(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B9;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B12;
        goto B10;

    B9:
        if (x21 == 0) goto B11;

    B10:
        UnresolvedCall();
        MultiLiveLocalCacheData.SaveToStorage(/* … */);
        return;

    B11:
        UnresolvedCall();
        goto B26;

    B12:
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogException);

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
