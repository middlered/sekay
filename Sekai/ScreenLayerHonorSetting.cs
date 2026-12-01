// Sekai.ScreenLayerHonorSetting
namespace Sekai;

class ScreenLayerHonorSetting
{
    public ScreenLayerHonorSetting()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateBondsHonorListViewItems()
    {
        // Generated implementations: 22, 2048 bytes total.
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
        UnresolvedCall();
        if (x0 == 0) goto B189;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetRange(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B189;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B208;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B208:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B184;
        if (x8 == 0) goto B185;
        if (x0 == 0) goto B182;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B183;
        BondsUtility.HasBondsHonor(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x20 == 0) goto B187;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        CallConstructor<HonorUtility.HonorGroupData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B186;
        HonorUtility.HonorGroupData.AddHonor(/* … */);
        goto B5;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (x20 == 0) goto B189;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.GT) goto B212;
        if (w8 == 0) goto B216;
        // cmp w8, #1
        if (ArmCondition.NE) goto B172;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B239;
        if (w8 != 0) goto B172;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x22 != 0) goto B67;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x22 != 0) goto B73;
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B168;

    B212:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B223;
        // cmp w8, #3
        if (ArmCondition.NE) goto B172;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B255;
        if (w8 != 0) goto B172;
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x22 != 0) goto B87;
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x22 != 0) goto B93;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        if (x22 != 0) goto B215;
        if (w9 != 0) goto B214;
        UnresolvedCall();

    B214:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B215:
        goto B271;

    B216:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B137;
        if (w8 != 0) goto B172;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x22 != 0) goto B105;
        if (w9 != 0) goto B218;
        UnresolvedCall();

    B218:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B105:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B220;
        UnresolvedCall();

    B220:
        if (x21 != 0) goto B238;
        if (w9 != 0) goto B222;
        UnresolvedCall();

    B222:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B237;

    B223:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B150;
        if (w8 != 0) goto B172;
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        if (x22 != 0) goto B226;
        if (w9 != 0) goto B225;
        UnresolvedCall();

    B225:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B226:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B228;
        UnresolvedCall();

    B228:
        if (x21 != 0) goto B231;
        if (w9 != 0) goto B122;
        UnresolvedCall();

    B122:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B231:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B233;
        UnresolvedCall();

    B233:
        if (x21 != 0) goto B238;
        if (w9 != 0) goto B236;
        UnresolvedCall();

    B236:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B237:
        UnresolvedCall();

    B238:
        goto B272;

    B239:
        if (w8 != 0) goto B240;
        UnresolvedCall();

    B240:
        if (x1 != 0) goto B242;
        if (w9 != 0) goto B241;
        UnresolvedCall();

    B241:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B242:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B244;
        UnresolvedCall();

    B244:
        if (x1 != 0) goto B248;
        if (w9 != 0) goto B247;
        UnresolvedCall();

    B247:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B248:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B250;
        UnresolvedCall();

    B250:
        if (x1 != 0) goto B254;
        if (w9 != 0) goto B253;
        UnresolvedCall();

    B253:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B254:
        goto B136;

    B255:
        if (w8 != 0) goto B256;
        UnresolvedCall();

    B256:
        if (x1 != 0) goto B258;
        if (w9 != 0) goto B257;
        UnresolvedCall();

    B257:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B258:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B260;
        UnresolvedCall();

    B260:
        if (x1 != 0) goto B264;
        if (w9 != 0) goto B263;
        UnresolvedCall();

    B263:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B264:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B266;
        UnresolvedCall();

    B266:
        if (x1 != 0) goto B270;
        if (w9 != 0) goto B269;
        UnresolvedCall();

    B269:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B270:

    B136:
        goto B272;

    B137:
        if (w8 != 0) goto B139;
        UnresolvedCall();

    B139:
        if (x22 != 0) goto B143;
        if (w9 != 0) goto B142;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B143:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        if (x22 != 0) goto B149;
        if (w9 != 0) goto B148;
        UnresolvedCall();

    B148:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B149:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B171;

    B150:
        if (w8 != 0) goto B152;
        UnresolvedCall();

    B152:
        if (x22 != 0) goto B156;
        if (w9 != 0) goto B155;
        UnresolvedCall();

    B155:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B156:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B158;
        UnresolvedCall();

    B158:
        if (x22 != 0) goto B162;
        if (w9 != 0) goto B161;
        UnresolvedCall();

    B161:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B162:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B164;
        UnresolvedCall();

    B164:
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B167;
        UnresolvedCall();

    B167:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B168:
        UnresolvedCall();

    B169:

    B271:

    B272:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B171:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B172:
        UnresolvedCall();
        CallConstructor<HonorUtility.HonorGroupData>(/* … */);
        if (x21 == 0) goto B189;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if (x0 == 0) goto B189;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B189;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B189;
        HonorUtility.HonorGroupData.AddHonor(/* … */);
        ScreenLayerHonorSetting.Unload(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B178;
        UnresolvedCall();

    B178:
        if (x20 == 0) goto B189;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B189;
        if (x0 == 0) goto B189;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B182:
        UnresolvedCall();
        goto B188;

    B183:
        UnresolvedCall();
        goto B188;

    B184:
        UnresolvedCall();
        goto B188;

    B185:
        UnresolvedCall();
        goto B188;

    B186:
        UnresolvedCall();
        goto B188;

    B187:
        UnresolvedCall();

    B188:

    B189:
        UnresolvedCall();
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;
        goto B204;

    B204:
        // cmp w1, #1
        if (ArmCondition.NE) goto B207;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();

    B207:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateListViewItems()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        TailCall(Sekai.ScreenLayerHonorSetting.CreateNormalHonorListViewItem);

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        TailCall(Sekai.ScreenLayerHonorSetting.CreateBondsHonorListViewItems);

    B9:
        return;
    }

    private void CreateNormalHonorListViewItem()
    {
        // Generated implementations: 26, 1304 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        UnresolvedCall();
        // cmp w20, #0
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B230;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B37;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B283;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B283:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B244;
        if (x8 == 0) goto B246;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        CallConstructor<HonorUtility.HonorGroupData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B15:
        if (x8 == 0) goto B226;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B228;
        if (x8 == 0) goto B229;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B233;
        if (x0 == 0) goto B232;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B231;
        HonorUtility.ViewData.GetHonorRarity(/* … */);
        HonorUtility.ViewData.GetHonorRarity(/* … */);
        // cmp w23, w0
        if (ArmCondition.GE) goto B29;

    B24:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B235;
        if (x22 == 0) goto B234;
        UnresolvedCall();
        if (w0 == 0) goto B34;
        // cmp w2, #1
        if (ArmCondition.LT) goto B35;
        System.Array.Clear(/* … */);
        goto B35;

    B29:
        HonorUtility.ViewData.GetHonorRarity(/* … */);
        HonorUtility.ViewData.GetHonorRarity(/* … */);
        // cmp w23, w0
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B237;
        if (x9 == 0) goto B236;
        // cmp w8, w9
        if (ArmCondition.GT) goto B5;
        goto B24;

    B34:

    B35:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B227;
        HonorUtility.HonorGroupData.AddHonor(/* … */);
        goto B5;

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B238;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x20 == 0) goto B230;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        if (w8 == 0) goto B47;
        goto B325;

    B43:
        if (w8 == 0) goto B50;
        if (w8 == 0) goto B55;
        if (x22 != 0) goto B64;
        goto B56;

    B47:
        if (w8 == 0) goto B59;
        if (x22 != 0) goto B64;
        goto B60;

    B50:
        if (x21 == 0) goto B230;
        UnresolvedCall();
        if (w0 == 0) goto B286;
        // cmp w2, #1
        if (ArmCondition.LT) goto B287;
        System.Array.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.LE) goto B288;
        goto B326;

    B286:

    B287:
        // cmp w8, #1
        if (ArmCondition.GT) goto B326;

    B288:
        if (w8 == 0) goto B311;
        // cmp w8, #1
        if (ArmCondition.NE) goto B216;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B70;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B294;
        UnresolvedCall();

    B294:
        if (x1 != 0) goto B298;
        if (w9 != 0) goto B297;
        UnresolvedCall();

    B297:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B298:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B300;
        UnresolvedCall();

    B300:
        if (x1 != 0) goto B304;
        if (w9 != 0) goto B303;
        UnresolvedCall();

    B303:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B304:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B306;
        UnresolvedCall();

    B306:
        if (x1 != 0) goto B310;
        if (w9 != 0) goto B309;
        UnresolvedCall();

    B309:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B310:
        goto B387;

    B311:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B181;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B315;
        UnresolvedCall();

    B315:
        if (x1 != 0) goto B319;
        if (w9 != 0) goto B318;
        UnresolvedCall();

    B318:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B319:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B321;
        UnresolvedCall();

    B321:
        if (x1 != 0) goto B367;
        if (w9 != 0) goto B324;
        UnresolvedCall();

    B324:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B366;

    B55:
        UnresolvedCall();
        if (x22 != 0) goto B64;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B63;

    B59:
        UnresolvedCall();
        if (x22 != 0) goto B64;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B63:
        UnresolvedCall();

    B64:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B325:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LE) goto B288;

    B326:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B346;
        // cmp w8, #3
        if (ArmCondition.NE) goto B216;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B163;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B330;
        UnresolvedCall();

    B330:
        if (x1 != 0) goto B334;
        if (w9 != 0) goto B333;
        UnresolvedCall();

    B333:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B334:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B336;
        UnresolvedCall();

    B336:
        if (x1 != 0) goto B340;
        if (w9 != 0) goto B339;
        UnresolvedCall();

    B339:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B340:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B342;
        UnresolvedCall();

    B342:
        if (x1 != 0) goto B367;
        if (w9 != 0) goto B345;
        UnresolvedCall();

    B345:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B366;

    B346:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B194;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B350;
        UnresolvedCall();

    B350:
        if (x1 != 0) goto B354;
        if (w9 != 0) goto B353;
        UnresolvedCall();

    B353:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B354:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B356;
        UnresolvedCall();

    B356:
        if (x1 != 0) goto B360;
        if (w9 != 0) goto B359;
        UnresolvedCall();

    B359:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B360:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B362;
        UnresolvedCall();

    B362:
        if (x1 != 0) goto B367;
        if (w9 != 0) goto B365;
        UnresolvedCall();

    B365:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B366:
        UnresolvedCall();

    B367:
        goto B387;

    B70:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x22 != 0) goto B76;
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B76:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B369;
        UnresolvedCall();

    B369:
        if (x21 != 0) goto B157;
        if (w9 != 0) goto B371;
        UnresolvedCall();

    B371:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B157:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B373;
        UnresolvedCall();

    B373:
        if (x21 != 0) goto B384;
        if (w9 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B383;

    B163:
        if (w8 != 0) goto B165;
        UnresolvedCall();

    B165:
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B168;
        UnresolvedCall();

    B168:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B169:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B376;
        UnresolvedCall();

    B376:
        if (x21 != 0) goto B175;
        if (w9 != 0) goto B378;
        UnresolvedCall();

    B378:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B175:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B380;
        UnresolvedCall();

    B380:
        if (x21 != 0) goto B384;
        if (w9 != 0) goto B382;
        UnresolvedCall();

    B382:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B383:
        UnresolvedCall();

    B384:
        goto B387;

    B181:
        if (w8 != 0) goto B183;
        UnresolvedCall();

    B183:
        if (x22 != 0) goto B187;
        if (w9 != 0) goto B186;
        UnresolvedCall();

    B186:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B187:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B189;
        UnresolvedCall();

    B189:
        if (x22 != 0) goto B193;
        if (w9 != 0) goto B192;
        UnresolvedCall();

    B192:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B193:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B215;

    B194:
        if (w8 != 0) goto B196;
        UnresolvedCall();

    B196:
        if (x22 != 0) goto B200;
        if (w9 != 0) goto B199;
        UnresolvedCall();

    B199:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B200:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B202;
        UnresolvedCall();

    B202:
        if (x22 != 0) goto B206;
        if (w9 != 0) goto B205;
        UnresolvedCall();

    B205:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B206:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B208;
        UnresolvedCall();

    B208:
        if (x22 != 0) goto B386;
        if (w9 != 0) goto B385;
        UnresolvedCall();

    B385:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B386:

    B387:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B215:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B216:
        UnresolvedCall();
        CallConstructor<HonorUtility.HonorGroupData>(/* … */);
        if (x21 == 0) goto B230;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if (x0 == 0) goto B230;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B230;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B230;
        HonorUtility.HonorGroupData.AddHonor(/* … */);
        ScreenLayerHonorSetting.Unload(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B222;
        UnresolvedCall();

    B222:
        if (x20 == 0) goto B230;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B230;
        if (x0 == 0) goto B230;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B226:
        UnresolvedCall();
        goto B248;

    B227:
        UnresolvedCall();
        goto B248;

    B228:
        UnresolvedCall();
        goto B248;

    B229:
        UnresolvedCall();
        goto B248;

    B230:
        UnresolvedCall();

    B231:
        UnresolvedCall();
        goto B248;

    B232:
        UnresolvedCall();
        goto B248;

    B233:
        UnresolvedCall();
        goto B248;

    B234:
        UnresolvedCall();
        goto B248;

    B235:
        UnresolvedCall();
        goto B248;

    B236:
        UnresolvedCall();
        goto B248;

    B237:
        UnresolvedCall();
        goto B248;

    B238:
        if ((w9 & (1UL << 0)) != 0) goto B240;
        UnresolvedCall();
        goto B241;

    B240:

    B241:
        if ((w9 & (1UL << 0)) != 0) goto B243;
        UnresolvedCall();

    B243:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B245;

    B244:
        UnresolvedCall();
        goto B248;

    B245:
        if (x8 != 0) goto B247;

    B246:
        UnresolvedCall();
        goto B248;

    B247:
        UnresolvedCall();

    B248:
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;
        goto B389;

    B389:
        // cmp w1, #1
        if (ArmCondition.NE) goto B392;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B392:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool ExecuteHonorAPI()
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass54_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        goto B81;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B81:
        // cmp w8, #1
        if (x24 == 0) goto B95;
        if (x22 == 0) goto B73;
        // cmp w8, #2
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B61;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        UnresolvedCall();

    B61:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B17;

    B16:
        // cmp w23, w8
        if (ArmCondition.GE) goto B45;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        if (x9 == 0) goto B73;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        if (x24 == 0) goto B73;
        MasterDataManager.GetMasterHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x24 != 0) goto B38;
        goto B73;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        if (x24 == 0) goto B73;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x24 == 0) goto B73;

    B38:
        if (x0 == 0) goto B73;
        // cmp w8, w9
        if (ArmCondition.NE) goto B16;

    B40:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;

    B45:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.IsEmpty;
        if ((w0 & (1UL << 0)) == 0) goto B48;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        goto B63;

    B48:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.Type;
        // cmp w0, #1
        if (ArmCondition.NE) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        UserDataManager.GetHonor(/* … */);
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        goto B63;

    B54:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B64;
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.BondsViewType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B59;
        goto B90;

    B59:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.BondsViewType;
        // cmp w0, #2

    B90:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.useUnitVirtualSinger;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);

    B63:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B64:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        if (x21 != 0) goto B93;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserProfileHonorAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B73;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B95:
        // cmp x24, #0
        return Result();

    B73:
        UnresolvedCall();
    }

    private bool IsTargetHonorFilterType(HonorUtility.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        goto B11;

    B6:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B12;
        TailCall(System.String.op_Equality);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ShowBackground(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B9:
        UnresolvedCall();
    }

    private void OnChangeSort(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.ScreenLayerHonorSetting.CreateListViewItems);

    B4:
        UnresolvedCall();
    }

    private void OnChangeTab(int tabIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        // cmp w20, #3
        if (ArmCondition.LS) goto B13;

    B9:
        TailCall(Sekai.ScreenLayerHonorSetting.CreateListViewItems);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #3
        if (ArmCondition.HI) goto B9;

    B13:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerHonorSetting.CreateListViewItems);
    }

    private void OnClickFilter()
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass32_0>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.HonorFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickSortOrder(SortOrderBy order)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerHonorSetting.CreateListViewItems);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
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
        CallIndirect(x8);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerHonorSetting.Unload);
    }

    private void OnFinishHonorAPI(APICore<PutUserProfileHonorRequest, SuiteUserCommonResponse> core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<HonorFilterDialog.FilterData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B65;
        UIPartsSortOrder.Setup(/* … */);
        if (x0 == 0) goto B66;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B67;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B68;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B70;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B71;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x8 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B73;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        HonorFilterDialog.FilterData.IsFiltering(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B74;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        if (x22 == 0) goto B75;
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        MasterDataManager.GetMasterHonorMap(/* … */);
        if (x0 == 0) goto B79;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B163;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B163:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        goto B21;

    B29:

    B30:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B81;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B82;
        _ = MasterDataManager.bondsHonors;
        if (x0 == 0) goto B83;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B164;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B164:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        if (x0 == 0) goto B63;
        UnresolvedCall();
        goto B35;

    B43:

    B44:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B85;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B47;
        if (w19 != 0) goto B61;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        HonorUtility.GetTotalPowerBuff(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B89;
        UI.UIPartsTabGroup.Setup(/* … */);
        ScreenLayerHonorSetting.CreateListViewItems(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B64;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B93;

    B56:
        if (w8 == 0) goto B90;
        UnresolvedCall();
        if (x20 == 0) goto B64;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B92;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        ScreenLayerHonorSetting.SetupCurrentInfo(/* … */);
        ScreenLayerHonorSetting.UpdateNextInfo(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B161;

    B63:
        UnresolvedCall();
        goto B161;

    B64:
        UnresolvedCall();
        goto B161;

    B65:
        UnresolvedCall();
        goto B161;

    B66:
        UnresolvedCall();
        goto B161;

    B67:
        UnresolvedCall();
        goto B161;

    B68:
        UnresolvedCall();
        goto B161;

    B69:
        UnresolvedCall();
        goto B161;

    B70:
        UnresolvedCall();
        goto B161;

    B71:
        UnresolvedCall();
        goto B161;

    B72:
        UnresolvedCall();
        goto B161;

    B73:
        UnresolvedCall();
        goto B161;

    B74:
        UnresolvedCall();
        goto B161;

    B75:
        UnresolvedCall();
        goto B161;

    B76:
        UnresolvedCall();
        goto B161;

    B77:
        UnresolvedCall();
        goto B161;

    B78:
        UnresolvedCall();
        goto B161;

    B79:
        UnresolvedCall();
        goto B161;

    B80:
        UnresolvedCall();
        goto B161;

    B81:
        UnresolvedCall();
        goto B161;

    B82:
        UnresolvedCall();
        goto B161;

    B83:
        UnresolvedCall();
        goto B161;

    B84:
        UnresolvedCall();
        goto B161;

    B85:
        UnresolvedCall();
        goto B161;

    B86:
        UnresolvedCall();
        goto B161;

    B87:
        UnresolvedCall();
        goto B161;

    B88:
        UnresolvedCall();
        goto B161;

    B89:
        UnresolvedCall();
        goto B161;

    B90:
        UnresolvedCall();
        goto B161;

    B91:
        UnresolvedCall();
        goto B161;

    B92:
        UnresolvedCall();
        goto B161;

    B93:
        UnresolvedCall();
        UnresolvedCall();
        goto B161;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;
        goto B138;

    B138:
        goto B155;
        goto B146;
        goto B146;
        goto B151;
        goto B151;
        goto B146;
        goto B151;
        goto B146;

    B146:
        // cmp w21, #1
        if (ArmCondition.NE) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        goto B44;

    B149:
        UnresolvedCall();
        goto B155;
        goto B151;

    B151:
        // cmp w21, #1
        if (ArmCondition.NE) goto B154;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B154:
        UnresolvedCall();

    B155:
        // cmp w21, #1
        if (ArmCondition.NE) goto B162;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B160;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B159;
        UnresolvedCall();

    B159:
        CP.LogUtility.LogException(/* … */);
        goto B61;

    B160:
        UnresolvedCall();
        UnresolvedCall();

    B161:
        UnresolvedCall();

    B162:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelect()
    {
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NotImplementedException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectHonor(HonorSettingCell cell)
    {
        // Generated implementations: 6, 1132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass44_0>(/* … */);
        if (x19 == 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        // cmp w22, #1
        if (ArmCondition.LE) goto B28;
        if (x0 == 0) goto B67;
        // cmp w8, #2
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass44_1>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        BondsUtility.GetMasterHonors(/* … */);
        if (x22 == 0) goto B67;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterBondsHonorWord(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = UserProfileHonor.BondsViewType;
        if (x21 == 0) goto B67;
        goto B62;

    B28:
        if (x0 == 0) goto B67;
        // cmp w8, #2
        if (ArmCondition.NE) goto B80;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B67;
        if (x21 == 0) goto B67;
        BondsHonorRaityAndSizeSelectDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B76:
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B85;
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 == 0) goto B42;

    B79:
        goto B84;

    B80:
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B86;
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 == 0) goto B87;

    B83:

    B84:
        TailCall(Sekai.ScreenLayerHonorSetting.OpenHonorBackgroundAndWordSelectDialog);

    B85:
        UnresolvedCall();
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 != 0) goto B79;

    B42:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B67;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        TailCall(Sekai.HonorRaritySelectDialog.Setup);

    B86:
        UnresolvedCall();
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 != 0) goto B83;

    B87:
        if (x19 == 0) goto B67;
        if (x8 == 0) goto B67;
        if ((w9 & (1UL << 0)) == 0) goto B88;
        if (x8 == 0) goto B65;

    B52:
        goto B89;

    B53:
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B67;
        if (x21 == 0) goto B67;

    B62:
        BondsHonorRaityAndSizeSelectDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B88:
        if (x9 == 0) goto B67;
        if (x8 != 0) goto B52;

    B65:

    B89:
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        TailCall(Sekai.ScreenLayerHonorSetting.SelectHonor);

    B67:
        UnresolvedCall();
    }

    private void OnSetupBondsHonorCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        // cmp w8, w21
        if (ArmCondition.LE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B10;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x19 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        HonorSettingCell.SetupBondsHonor(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        TailCall(Sekai.ScreenLayerHonorSetting.OnSetupHonorCell);

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        TailCall(Sekai.ScreenLayerHonorSetting.OnSetupBondsHonorCell);

    B9:
        return;
    }

    private void OnSetupHonorCell(ListViewItem item, int index)
    {
        // Generated implementations: 3, 96 bytes total.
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
        if (x0 == 0) goto B46;
        // cmp w8, w21
        if (ArmCondition.LE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B46;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        if (w8 == 0) goto B48;
        if (x1 != 0) goto B50;
        goto B13;

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B50;

    B13:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B52;
        if (x1 != 0) goto B55;
        goto B53;

    B52:
        UnresolvedCall();
        if (x1 != 0) goto B55;

    B53:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B57;
        if (x1 != 0) goto B60;
        goto B58;

    B57:
        UnresolvedCall();
        if (x1 != 0) goto B60;

    B58:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0

    B31:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B36;
        // cmp w11, w10
        if (ArmCondition.HS) goto B35;
        goto B36;

    B35:
        // cmp x9, x8

    B36:
        if (x1 == 0) goto B46;
        if (x20 == 0) goto B46;
        HonorSettingCell.Setup(/* … */);
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B44;
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        AssetBundleNames.GetHonorBundleName(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B3:
        UnresolvedCall();
    }

    private void OpenHonorBackgroundAndWordSelectDialog(HonorSettingCell cell)
    {
        // Generated implementations: 3, 648 bytes total.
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
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass45_0>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x23 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterHonor(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B27;
        MasterDataManager.GetMasterHonorBackground(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B16:
        goto B24;

    B17:
        goto B24;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x25 == 0) goto B27;
        MasterDataManager.GetMasterHonorWord(/* … */);
        goto B24;

    B23:

    B24:
        if (x8 == 0) goto B27;
        if (x22 == 0) goto B27;
        HonorBackgroundAndWordSelectDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B27:
        UnresolvedCall();
    }

    private void SelectHonor(HonorSettingCell cell, UserProfileHonor newSelectProfileHonor)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x23 == 0) goto B7;

    B3:
        if (x22 != 0) goto B10;
        goto B13;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x23 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B13;

    B10:
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x21 == 0) goto B13;
        HonorSettingCell.set_IsSelected(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp x19, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.ScreenLayerHonorSetting.UpdateNextInfo);

    B13:
        UnresolvedCall();
    }

    public void Setup(HonorSlot slot)
    {
        return;
    }

    private void SetupCurrentInfo(UserProfileHonor currentProfileHonor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B13;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        HonorUtility.Instantiate(/* … */);
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        HonorUtility.InstantiateEmpty(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
        goto B31;

    B13:
        UnresolvedCall();
        goto B31;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(Sekai.HonorUtility.InstantiateEmpty);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.DisposeImmediate(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateNextInfo(UserProfileHonor newProfileHonor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x22 == 0) goto B12;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B11;

    B9:
        return;

    B10:

    B11:
        CallIndirect(x8);
        UnresolvedCall();

    B12:
        _ = UserProfileHonor.IsEmpty;
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        HonorUtility.InstantiateEmpty(/* … */);
        goto B21;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        HonorUtility.Instantiate(/* … */);

    B21:
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

}
