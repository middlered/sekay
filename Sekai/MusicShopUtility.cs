// Sekai.MusicShopUtility
namespace Sekai;

class MusicShopUtility
{
    public static int[] GetPublishedADList<T>(IReadOnlyList<T> viewDataList)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x21 != 0) goto B21;
        goto B11;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (w8 == 0) goto B40;

    B13:
        if ((w9 & (1UL << 0)) == 0) goto B41;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B24:
        if (x21 != 0) goto B38;
        goto B29;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B38;

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if (w8 == 0) goto B44;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B40:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;
    }

    public static T[] GetViewDataList<T>(int shopId, Func<MasterShopItem, bool> predicate)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<MusicShopUtility.<>c__DisplayClass0_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetShop(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B14:
        UnresolvedCall();
    }

    public static List<T> GetViewDataListByFilteredData<T>(List<T> viewDataList, FilteredData filteredData, Func<T, MusicTag, bool> musicTagFilterPredicate, Func<T, MusicVideoFilterKey, bool> musicVideoFilterPredicate, Func<T, VocalTypeFilteredData, bool> vocalTypeFilterPredicate)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        UnresolvedCall();
        CallConstructor<MusicShopUtility.<>c__DisplayClass2_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B34;
        goto B32;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicShopUtility.<>c__DisplayClass2_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B35:
        return Result();

    B8:
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;

    B14:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B35;

    B18:
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B35;
        if (x8 == 0) goto B32;

    B24:
        if (x0 == 0) goto B32;
        _ = PublishedFilteredData.IsAD;
        if (w0 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B35;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B32:
        UnresolvedCall();
    }

    public static List<T> GetViewDataListBySortData<T>(List<T> viewDataList, SortData sortData)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<MusicShopUtility.<>c__DisplayClass7_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x8 == 0) goto B25;
        // cmp w8, #2
        if (ArmCondition.NE) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B12:
        if (w8 == 0) goto B28;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B14:
        UnresolvedCall();
        if (x23 != 0) goto B30;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B17:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B31;

    B25:
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B28:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;

    B29:
        if (x23 == 0) goto B15;

    B30:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;

    B31:
        // cmp w9, #2
        if (ArmCondition.EQ) goto B184;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B47;
        if (w9 != 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B209;
        if (w8 != 0) goto B65;
        if ((w8 & (1UL << 0)) != 0) goto B192;
        UnresolvedCall();
        if (w8 != 0) goto B193;

    B38:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B194;

    B39:
        if (x21 != 0) goto B205;
        goto B195;

    B41:
        if (w8 == 0) goto B17;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B47:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B186;
        if (w8 != 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        if (w8 != 0) goto B94;

    B56:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B95;

    B57:
        if (x21 != 0) goto B106;
        goto B96;

    B184:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B206;
        if (w8 != 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B225;
        UnresolvedCall();

    B225:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B107;

    B59:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B93:
        if (w8 == 0) goto B56;

    B94:
        if ((w9 & (1UL << 0)) != 0) goto B57;

    B95:
        UnresolvedCall();
        if (x21 != 0) goto B106;

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B168;
        UnresolvedCall();
        if (w8 != 0) goto B169;

    B98:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B170;

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B101;

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();

    B105:
        UnresolvedCall();

    B106:

    B107:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B159;

    B186:
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B109;

    B188:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B110;

    B189:
        if (x21 != 0) goto B191;
        goto B111;

    B108:
        if (w8 == 0) goto B188;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B189;

    B110:
        UnresolvedCall();
        if (x21 != 0) goto B191;

    B111:
        if ((w8 & (1UL << 0)) != 0) goto B172;
        UnresolvedCall();
        if (w8 != 0) goto B173;

    B113:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B174;

    B114:
        if ((w8 & (1UL << 0)) != 0) goto B116;

    B115:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();

    B118:
        if ((w8 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();

    B120:
        UnresolvedCall();

    B191:
        goto B158;

    B192:
        if (w8 == 0) goto B38;

    B193:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B194:
        UnresolvedCall();
        if (x21 != 0) goto B205;

    B195:
        if ((w8 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();
        if (w8 != 0) goto B177;

    B197:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B178;

    B198:
        if ((w8 & (1UL << 0)) != 0) goto B200;

    B199:
        UnresolvedCall();

    B200:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B202;
        UnresolvedCall();

    B202:
        if ((w8 & (1UL << 0)) != 0) goto B204;
        UnresolvedCall();

    B204:
        UnresolvedCall();

    B205:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B123;

    B122:
        UnresolvedCall();

    B123:
        if (w8 == 0) goto B127;
        if ((w9 & (1UL << 0)) != 0) goto B128;

    B125:
        UnresolvedCall();
        if (x21 != 0) goto B139;
        goto B129;

    B127:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B125;

    B128:
        if (x21 != 0) goto B139;

    B129:
        if ((w8 & (1UL << 0)) != 0) goto B140;
        UnresolvedCall();
        if (w8 != 0) goto B141;

    B131:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B142;

    B132:
        if ((w8 & (1UL << 0)) != 0) goto B134;

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();

    B136:
        if ((w8 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();

    B138:
        UnresolvedCall();

    B139:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B6;

    B140:
        if (w8 == 0) goto B131;

    B141:
        if ((w9 & (1UL << 0)) != 0) goto B132;

    B142:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B133;
        goto B134;

    B206:
        if ((w8 & (1UL << 0)) != 0) goto B226;
        UnresolvedCall();

    B226:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B208;
        UnresolvedCall();

    B208:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B158:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B159:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B209:
        if ((w8 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();
        if (w8 != 0) goto B145;

    B211:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B146;

    B212:
        if (x21 != 0) goto B214;
        goto B147;

    B144:
        if (w8 == 0) goto B211;

    B145:
        if ((w9 & (1UL << 0)) != 0) goto B212;

    B146:
        UnresolvedCall();
        if (x21 != 0) goto B214;

    B147:
        if ((w8 & (1UL << 0)) != 0) goto B180;
        UnresolvedCall();
        if (w8 != 0) goto B181;

    B149:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B182;

    B150:
        if ((w8 & (1UL << 0)) != 0) goto B152;

    B151:
        UnresolvedCall();

    B152:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();

    B154:
        if ((w8 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();

    B156:
        UnresolvedCall();

    B214:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B122;
        goto B123;

    B65:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B218;
        if ((w8 & (1UL << 0)) != 0) goto B219;

    B217:
        UnresolvedCall();
        if (w8 != 0) goto B220;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B221;
        goto B164;

    B168:
        if (w8 == 0) goto B98;

    B169:
        if ((w9 & (1UL << 0)) != 0) goto B99;

    B170:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B100;
        goto B101;

    B172:
        if (w8 == 0) goto B113;

    B173:
        if ((w9 & (1UL << 0)) != 0) goto B114;

    B174:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B115;
        goto B116;

    B176:
        if (w8 == 0) goto B197;

    B177:
        if ((w9 & (1UL << 0)) != 0) goto B198;

    B178:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B199;
        goto B200;

    B180:
        if (w8 == 0) goto B149;

    B181:
        if ((w9 & (1UL << 0)) != 0) goto B150;

    B182:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B151;
        goto B152;

    B218:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B217;

    B219:
        if (w8 == 0) goto B68;

    B220:
        if ((w8 & (1UL << 0)) != 0) goto B164;

    B221:
        UnresolvedCall();

    B164:
        if (w8 != 0) goto B166;
        UnresolvedCall();

    B166:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B122;
        goto B123;
    }

    public static bool IsFilteredByMusicTag(AnotherVocalShopCellViewData viewData, MusicTag musicTag)
    {
        // cmp w1, #6
        if (ArmCondition.HI) goto B2;
        goto B3;

    B2:

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.AnotherVocalShopCellViewData.ExistsCharacterByUnitType);

    B8:
        UnresolvedCall();
    }

    public static bool IsFilteredByMusicTag(MusicShopCellViewData viewData, MusicTag musicTag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.NE) goto B8;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMusicTags(/* … */);
        if (x19 == 0) goto B18;
        if (w9 == 0) goto B21;
        TailCall(Sekai.MusicUtility.HaveTags);

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.HaveTags);

    B18:
        UnresolvedCall();
    }

    public static bool IsFilteredByVocalType(AnotherVocalShopCellViewData viewData, VocalTypeFilteredData vocalTypeFilteredData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsFilteredByVocalType(MusicShopCellViewData viewData, VocalTypeFilteredData vocalTypeFilteredData)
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B58;
        UnresolvedCall();
        if (x20 == 0) goto B58;
        if (x0 == 0) goto B58;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B61;
        if (x1 == 0) goto B62;

    B60:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        goto B55;

    B61:
        UnresolvedCall();
        if (x1 != 0) goto B60;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B65:
        if (x8 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B58;
        _ = MasterMusicAllModel.MusicVocals;
        if (w9 == 0) goto B71;
        if (x1 != 0) goto B75;
        goto B72;

    B71:
        UnresolvedCall();
        if (x1 != 0) goto B75;

    B72:
        if (w10 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B79;
        if (x1 == 0) goto B10;

    B77:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        goto B32;

    B79:
        UnresolvedCall();
        if (x1 != 0) goto B77;

    B10:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B32:
        if (x8 == 0) goto B58;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B44;
        if (x0 == 0) goto B58;
        _ = MasterMusicAllModel.MusicVocals;
        if (w9 == 0) goto B83;
        if (x1 != 0) goto B87;
        goto B84;

    B83:
        UnresolvedCall();
        if (x1 != 0) goto B87;

    B84:
        if (w10 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B44:
        if (x8 == 0) goto B58;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B56;
        if (x0 == 0) goto B58;
        _ = MasterMusicAllModel.MusicVocals;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x1 != 0) goto B94;
        if (w10 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B94:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;

    B55:
        goto B57;

    B56:

    B57:
        return Result();

    B58:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 29.
}
