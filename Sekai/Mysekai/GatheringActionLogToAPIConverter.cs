// Sekai.Mysekai.GatheringActionLogToAPIConverter
namespace Sekai.Mysekai;

class GatheringActionLogToAPIConverter
{
    private static MysekaiSiteHarvestResourceDrop CreateDropItemData(int positionX, int positionZ, int seq, int hp, int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.GatheringActionLogToAPIConverter.GetUserDropItemInfo(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiSiteHarvestResourceDrop>(/* … */);
        if (x24 == 0) goto B7;
        UnresolvedCall();
        goto B6;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static UserMysekaiHarvestGatherRequest CreateGatherRequest(List<GatherStackData> dropLogData)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        Mysekai.GatheringActionLogToAPIConverter.CreateDropItemData(/* … */);
        if (x1 == 0) goto B4;
        if (x19 == 0) goto B18;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiHarvestGatherRequest>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<HarvestApiBlukData> CreateHarvestRequests(List<HarvestStackData> harvestActions)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        CallConstructor<Mysekai.StaminaData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B169;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if ((w9 & (1UL << 0)) != 0) goto B269;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B269:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B122;
        if (x8 == 0) goto B123;
        MysekaiUserDataUtility.GetHarvestSiteFixture(/* … */);
        if (x0 == 0) goto B121;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        Mysekai.GatheringActionLogToAPIConverter.IsToolChange(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;

    B23:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiHarvestRequest>(/* … */);
        if (x23 == 0) goto B148;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x27 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B165;
        MysekaiUserDataUtility.GetToolDurability(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B29:
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiToolUsed>(/* … */);
        if (x8 == 0) goto B162;
        if (x27 == 0) goto B161;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B32:
        if (x22 == 0) goto B158;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B35:
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiSiteHarvestFixtureTarget>(/* … */);
        if (x24 == 0) goto B155;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiStaminaUsed>(/* … */);
        System.Enum.ToString(/* … */);
        if (x27 == 0) goto B152;
        UnresolvedCall();
        if (x24 == 0) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiStaminaUsed>(/* … */);
        System.Enum.ToString(/* … */);
        if (x27 == 0) goto B150;
        UnresolvedCall();
        if (x24 == 0) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiStaminaUsed>(/* … */);
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B149;
        UnresolvedCall();
        if (x20 == 0) goto B156;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B154;
        UnresolvedCall();
        if (x0 == 0) goto B153;
        UnresolvedCall();

    B45:
        if (x27 == 0) goto B124;
        UnresolvedCall();
        if (x23 == 0) goto B137;
        if (x19 == 0) goto B135;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        System.Math.Max(/* … */);
        if (x8 == 0) goto B128;
        if (x22 == 0) goto B134;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B138;
        if (x10 == 0) goto B61;
        if ((w9 & (1UL << 31)) != 0) goto B58;
        if (x8 == 0) goto B163;
        if (x0 != 0) goto B60;
        goto B159;

    B58:
        if (x8 == 0) goto B164;
        if (x0 == 0) goto B159;

    B60:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B61:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B139;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B133;
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        System.Math.Max(/* … */);
        if (x19 == 0) goto B140;
        if (x0 == 0) goto B136;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B126;
        System.Math.Max(/* … */);
        if (x19 == 0) goto B129;
        if (x0 == 0) goto B141;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B142;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B131;
        System.Math.Max(/* … */);
        if (x19 == 0) goto B130;
        if (x0 == 0) goto B132;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B143;
        if (x0 == 0) goto B147;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B145;
        if (x0 == 0) goto B146;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B144;
        goto B10;

    B82:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B289;

    B83:
        // cmp w19, #0xb
        if (ArmCondition.EQ) goto B271;
        if (w19 != 0) goto B285;

    B271:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B272;
        UnresolvedCall();

    B272:
        if ((w8 & (1UL << 0)) == 0) goto B97;
        if (x9 == 0) goto B169;
        if (x8 == 0) goto B280;
        // cmp w8, #1
        if (x20 == 0) goto B281;
        if (ArmCondition.LT) goto B285;

    B93:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiTutorialHarvestApi>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B93;
        goto B285;

    B97:
        if (x9 == 0) goto B169;
        if (x8 == 0) goto B114;
        // cmp w8, #1
        if (x20 == 0) goto B118;
        if (ArmCondition.LT) goto B285;

    B102:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiHarvestApi>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B102;
        goto B285;

    B280:
        // cmp w8, #1
        if (ArmCondition.LT) goto B285;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiTutorialHarvestApi>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B114:
        // cmp w8, #1
        if (ArmCondition.LT) goto B285;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiHarvestApi>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B281:
        if (ArmCondition.LT) goto B119;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B169;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiTutorialHarvestApi>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B118:
        if (ArmCondition.GE) goto B167;

    B119:

    B285:
        return Result();

    B121:
        UnresolvedCall();
        goto B166;

    B122:
        UnresolvedCall();
        goto B166;

    B123:
        UnresolvedCall();
        goto B166;

    B124:
        UnresolvedCall();
        goto B166;

    B125:
        UnresolvedCall();
        goto B166;

    B126:
        UnresolvedCall();
        goto B166;

    B127:
        UnresolvedCall();
        goto B166;

    B128:
        UnresolvedCall();
        goto B166;

    B129:
        UnresolvedCall();
        goto B166;

    B130:
        UnresolvedCall();
        goto B166;

    B131:
        UnresolvedCall();
        goto B166;

    B132:
        UnresolvedCall();
        goto B166;

    B133:
        UnresolvedCall();
        goto B166;

    B134:
        UnresolvedCall();
        goto B166;

    B135:
        UnresolvedCall();
        goto B166;

    B136:
        UnresolvedCall();
        goto B166;

    B137:
        UnresolvedCall();
        goto B166;

    B138:
        UnresolvedCall();
        goto B166;

    B139:
        UnresolvedCall();
        goto B166;

    B140:
        UnresolvedCall();
        goto B166;

    B141:
        UnresolvedCall();
        goto B166;

    B142:
        UnresolvedCall();
        goto B166;

    B143:
        UnresolvedCall();
        goto B166;

    B144:
        UnresolvedCall();
        goto B166;

    B145:
        UnresolvedCall();
        goto B166;

    B146:
        UnresolvedCall();
        goto B166;

    B147:
        UnresolvedCall();
        goto B166;

    B148:
        UnresolvedCall();
        goto B166;

    B149:
        UnresolvedCall();
        goto B166;

    B150:
        UnresolvedCall();
        goto B166;

    B151:
        UnresolvedCall();
        goto B166;

    B152:
        UnresolvedCall();
        goto B166;

    B153:
        UnresolvedCall();
        goto B166;

    B154:
        UnresolvedCall();
        goto B166;

    B155:
        UnresolvedCall();
        goto B166;

    B156:
        UnresolvedCall();
        goto B166;

    B157:
        UnresolvedCall();
        goto B166;

    B158:
        UnresolvedCall();
        goto B166;

    B159:
        UnresolvedCall();
        goto B166;

    B160:
        UnresolvedCall();
        goto B166;

    B161:
        UnresolvedCall();
        goto B166;

    B162:
        UnresolvedCall();
        goto B166;

    B163:
        UnresolvedCall();
        goto B166;

    B164:
        UnresolvedCall();
        goto B166;

    B165:
        UnresolvedCall();

    B166:

    B167:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        if (x8 != 0) goto B286;

    B169:
        UnresolvedCall();

    B286:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiHarvestApi>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;
        goto B287;

    B287:
        // cmp w1, #1
        if (ArmCondition.NE) goto B290;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B83;

    B289:
        UnresolvedCall();

    B290:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string GetRequestKey(int id, int x, int y)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        return Result();
    }

    private static UserMysekaiSiteHarvestResourceDrop GetUserDropItemInfo(int positionX, int positionZ, int seq, int siteId)
    {
        // Generated implementations: 2, 112 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B10:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B19:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B24;
        goto B23;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B26:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 == 0) goto B33;

    B28:
        CP.LogUtility.LogError(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        goto B28;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsToolChange(Dictionary<int, int> toolDurabilityMap, HarvestStackData before, HarvestStackData current)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B13;
        // cmp w8, w9
        if (ArmCondition.NE) goto B12;
        if (x19 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

}
