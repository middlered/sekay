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
        // cmp w8, #3
        if (ArmCondition.HI) goto B172;
        TailJumpIndirect(x10);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B137;
        if (w8 != 0) goto B172;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x22 != 0) goto B33;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B168;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B99;
        if (w8 != 0) goto B172;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x22 != 0) goto B47;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x22 != 0) goto B53;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B168;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B117;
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
        if (x22 != 0) goto B136;
        if (w9 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B135;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B150;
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
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B168;

    B99:
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x22 != 0) goto B105;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B105:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        if (x22 != 0) goto B111;
        if (w9 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B111:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B113;
        UnresolvedCall();

    B113:
        if (x22 != 0) goto B169;
        if (w9 != 0) goto B116;
        UnresolvedCall();

    B116:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B168;

    B117:
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        if (x22 != 0) goto B123;
        if (w9 != 0) goto B122;
        UnresolvedCall();

    B122:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B123:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        if (x22 != 0) goto B129;
        if (w9 != 0) goto B128;
        UnresolvedCall();

    B128:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B129:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        if (x22 != 0) goto B136;
        if (w9 != 0) goto B134;
        UnresolvedCall();

    B134:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B135:
        UnresolvedCall();

    B136:
        goto B170;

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

    B170:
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
        if (w8 != 0) goto B178;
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
        // Generated implementations: 26, 1320 bytes total.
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
        if (w9 == 0) goto B43;
        if (w8 == 0) goto B47;
        goto B65;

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
        if (w0 == 0) goto B143;
        // cmp w2, #1
        if (ArmCondition.LT) goto B66;
        System.Array.Clear(/* … */);
        // cmp w8, #3
        if (ArmCondition.LS) goto B67;
        goto B216;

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

    B65:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B66:
        // cmp w8, #3
        if (ArmCondition.HI) goto B216;

    B67:
        TailJumpIndirect(x10);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B181;
        if (w8 != 0) goto B216;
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
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x22 != 0) goto B213;
        if (w9 != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B212;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B145;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x22 != 0) goto B90;
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        if (x22 != 0) goto B96;
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        if (x22 != 0) goto B213;
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B212;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B163;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        if (x22 != 0) goto B110;
        if (w9 != 0) goto B109;
        UnresolvedCall();

    B109:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B110:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        if (x22 != 0) goto B116;
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B116:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        if (x22 != 0) goto B213;
        if (w9 != 0) goto B121;
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B212;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B194;
        if (w8 != 0) goto B216;
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        if (x22 != 0) goto B130;
        if (w9 != 0) goto B129;
        UnresolvedCall();

    B129:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B130:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B132;
        UnresolvedCall();

    B132:
        if (x22 != 0) goto B136;
        if (w9 != 0) goto B135;
        UnresolvedCall();

    B135:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B136:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        if (x22 != 0) goto B142;
        if (w9 != 0) goto B141;
        UnresolvedCall();

    B141:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B142:
        goto B214;

    B143:
        // cmp w8, #3
        if (ArmCondition.LS) goto B67;
        goto B216;

    B145:
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        if (x22 != 0) goto B151;
        if (w9 != 0) goto B150;
        UnresolvedCall();

    B150:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B151:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B153;
        UnresolvedCall();

    B153:
        if (x22 != 0) goto B157;
        if (w9 != 0) goto B156;
        UnresolvedCall();

    B156:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B157:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B159;
        UnresolvedCall();

    B159:
        if (x22 != 0) goto B213;
        if (w9 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B212;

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
        if (w8 != 0) goto B171;
        UnresolvedCall();

    B171:
        if (x22 != 0) goto B175;
        if (w9 != 0) goto B174;
        UnresolvedCall();

    B174:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B175:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B177;
        UnresolvedCall();

    B177:
        if (x22 != 0) goto B213;
        if (w9 != 0) goto B180;
        UnresolvedCall();

    B180:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B212;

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
        if (x22 != 0) goto B213;
        if (w9 != 0) goto B211;
        UnresolvedCall();

    B211:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B212:
        UnresolvedCall();

    B213:

    B214:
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
        if (w8 != 0) goto B222;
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
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;

    B279:
        // cmp w1, #1
        if (ArmCondition.NE) goto B282;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B282:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool ExecuteHonorAPI()
    {
        // Generated implementations: 2, 76 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass53_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B7:
        // cmp w8, #1
        if (x26 == 0) goto B72;
        if (x21 == 0) goto B73;
        // cmp w8, #2
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        UnresolvedCall();

    B12:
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
        goto B61;

    B59:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.BondsViewType;
        // cmp w0, #2

    B61:
        if (x0 == 0) goto B73;
        _ = UserProfileHonor.useUnitVirtualSinger;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);

    B63:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x21 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserProfileHonorAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B73;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B72:
        // cmp x26, #0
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #3
        if (ArmCondition.HI) goto B9;
        TailJumpIndirect(x10);
        goto B8;
        goto B8;
        goto B8;

    B8:
        UnresolvedCall();

    B9:
        TailCall(Sekai.ScreenLayerHonorSetting.CreateListViewItems);
    }

    private void OnClickFilter()
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerHonorSetting.<>c__DisplayClass32_0>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.HonorFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickSortOrder(SortOrderBy order)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.ScreenLayerHonorSetting.CreateListViewItems);

    B2:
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
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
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
        // Generated implementations: 6, 1140 bytes total.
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

    B2:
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
        if (ArmCondition.NE) goto B42;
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
        if (ArmCondition.NE) goto B48;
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

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B67;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        TailCall(Sekai.HonorRaritySelectDialog.Setup);

    B48:
        if (x19 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B63;
        if (x8 == 0) goto B65;

    B52:
        goto B66;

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

    B63:
        if (x9 == 0) goto B67;
        if (x8 != 0) goto B52;

    B65:

    B66:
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
        // Generated implementations: 3, 100 bytes total.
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
        if (w8 == 0) goto B12;
        if (x24 != 0) goto B16;
        goto B13;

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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x24 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x24 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        if (x24 != 0) goto B30;
        goto B27;

    B26:
        UnresolvedCall();
        if (x24 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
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
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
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
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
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
