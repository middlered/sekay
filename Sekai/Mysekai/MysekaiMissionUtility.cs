// Sekai.Mysekai.MysekaiMissionUtility
namespace Sekai.Mysekai;

class MysekaiMissionUtility
{
    public static bool AvailableMissionPutFixtureByMainGenre(int siteId, int mainGenreId, MysekaiSettableLayoutType settableLayoutType)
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

    B2:
        // cmp w19, #0x1b
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x0 == 0) goto B91;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, #6
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B91;
        if (x22 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B11;

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B32;

    B11:
        if (x27 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B91;
        // cmp w8, w21
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B10;
        goto B31;

    B19:
        if (x0 == 0) goto B91;
        if (x21 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B24;

    B23:
        // cmp w22, w8
        if (ArmCondition.GE) goto B32;

    B24:
        if (x26 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B91;
        // cmp w8, w19
        if (ArmCondition.NE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B23;

    B31:
        goto B90;

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if ((w9 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B155:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B94;
        if (x22 == 0) goto B95;
        if (x0 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        if (x8 == 0) goto B98;
        if (x0 == 0) goto B99;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w19
        if (ArmCondition.NE) goto B36;
        goto B54;

    B53:
        // cmp w8, w19
        if (ArmCondition.NE) goto B36;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B36;
        goto B87;

    B57:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B58:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B91;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B67:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if ((w9 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B156:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B104;
        MasterDataManager.GetMasterFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B105;
        if (x8 == 0) goto B102;
        if (x21 == 0) goto B103;
        if (x0 == 0) goto B101;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B108;
        if (x8 == 0) goto B106;
        if (x0 == 0) goto B107;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w19
        if (ArmCondition.NE) goto B67;
        goto B85;

    B84:
        // cmp w8, w19
        if (ArmCondition.NE) goto B67;

    B85:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B109;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B67;

    B87:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B90;

    B88:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B89:

    B90:
        return Result();

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        goto B110;

    B93:
        UnresolvedCall();
        goto B110;

    B94:
        UnresolvedCall();
        goto B110;

    B95:
        UnresolvedCall();
        goto B110;

    B96:
        UnresolvedCall();
        goto B110;

    B97:
        UnresolvedCall();
        goto B110;

    B98:
        UnresolvedCall();
        goto B110;

    B99:
        UnresolvedCall();
        goto B110;

    B100:
        UnresolvedCall();
        goto B110;

    B101:
        UnresolvedCall();
        goto B110;

    B102:
        UnresolvedCall();
        goto B110;

    B103:
        UnresolvedCall();
        goto B110;

    B104:
        UnresolvedCall();
        goto B110;

    B105:
        UnresolvedCall();
        goto B110;

    B106:
        UnresolvedCall();
        goto B110;

    B107:
        UnresolvedCall();
        goto B110;

    B108:
        UnresolvedCall();
        goto B110;

    B109:
        UnresolvedCall();

    B110:
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;

    B136:
        // cmp w1, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B89;
        UnresolvedCall();

    B139:
        UnresolvedCall();
        goto B154;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;

    B150:
        // cmp w1, #1
        if (ArmCondition.NE) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();

    B153:
        UnresolvedCall();

    B154:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool AvailableMissionPutFixtureByMainSubGenre(int siteId, int mainGenreId, int subGenreId)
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
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B49;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B47;
        // cmp w8, w19
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        goto B42;

    B21:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, w19
        if (ArmCondition.NE) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B31;

    B42:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:

    B44:
        return Result();

    B45:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B44;

    B46:
        UnresolvedCall();
        goto B53;

    B47:
        UnresolvedCall();
        goto B53;

    B48:
        UnresolvedCall();
        goto B53;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B53;

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B74;
        goto B74;
        goto B74;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B67;

    B66:
        goto B44;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        goto B78;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiSettableLayoutType ConvertContentTypeToSettableType(ContentListType contentListType)
    {
        // cmp w0, #4
        // cmn w8, #2
        return Result();
    }

    public static List<MysekaiMissionRewardDetailData> ConvertRewardDataToDetailData(List<MysekaiMissionRewardData> rewards)
    {
        // Generated implementations: 1, 24 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B82;
        if (w8 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if ((w9 & (1UL << 0)) != 0) goto B127;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B127:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B83;
        if (w8 == 0) goto B16;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B5;
        CallConstructor<Mysekai.MysekaiMissionRewardDetailData>(/* … */);
        if (x19 == 0) goto B84;
        UnresolvedCall();
        goto B5;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B5;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x8 == 0) goto B90;
        if (w9 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<Mysekai.MysekaiMissionRewardDetailData>(/* … */);
        if (x19 == 0) goto B89;
        UnresolvedCall();
        goto B5;

    B24:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (w8 == 0) goto B28;
        if (x22 != 0) goto B128;
        goto B29;

    B28:
        UnresolvedCall();
        if (x22 != 0) goto B128;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B128:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;
        if (x9 == 0) goto B129;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B129:
        UnresolvedCall();
        goto B130;

    B38:

    B130:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x21 == 0) goto B70;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<Mysekai.MysekaiMissionRewardDetailData>(/* … */);
        if (x19 == 0) goto B69;
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B56:
        UnresolvedCall();
        goto B95;

    B57:
        if (x22 == 0) goto B65;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);

    B65:
        if (x21 != 0) goto B94;
        if (w23 == 0) goto B5;

    B67:
        CallConstructor<Mysekai.MysekaiMissionRewardDetailData>(/* … */);
        if (x19 == 0) goto B91;
        UnresolvedCall();
        goto B5;

    B69:
        UnresolvedCall();
        goto B95;

    B70:
        UnresolvedCall();
        goto B95;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B58;
        goto B65;

    B80:

    B81:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B92;

    B82:
        return Result();

    B83:
        UnresolvedCall();
        goto B95;

    B84:
        UnresolvedCall();
        goto B95;

    B85:
        UnresolvedCall();
        goto B95;

    B86:

    B87:
        UnresolvedCall();
        goto B123;

    B88:
        UnresolvedCall();
        goto B95;

    B89:
        UnresolvedCall();
        goto B95;

    B90:
        UnresolvedCall();
        goto B95;

    B91:
        UnresolvedCall();
        goto B95;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B95;

    B94:
        UnresolvedCall();

    B95:
        goto B87;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;

    B122:

    B123:
        // cmp w21, #1
        if (ArmCondition.NE) goto B126;
        UnresolvedCall();
        UnresolvedCall();
        goto B81;

    B126:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateMissionRewardTopThumbnail(MysekaiMissionRewardData reward, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if (x20 == 0) goto B27;
        if (w21 == 0) goto B12;
        if (x19 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        Mysekai.MysekaiResourceUtility.CreatePlayerStatusThumbnail(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMysekaiNormalMissionRewardMysekaiRankObtainedExp(/* … */);
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B27;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B24;
        goto B10;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B20;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B27;
        // cmp w9, #1
        if (ArmCondition.LT) goto B20;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w8 != 0) goto B24;
        goto B10;

    B20:
        if (w8 != 0) goto B24;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B11:
        return Result();

    B22:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B23:
        if (w8 == 0) goto B10;

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B33:
        if (x19 == 0) goto B27;
        UIPartsThumbnail.Stretch(/* … */);
        return Result();

    B27:
        UnresolvedCall();
    }

    public static MysekaiMissionViewData CreateRecommendViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        Mysekai.MysekaiMissionUtility.GetParentMission(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        Mysekai.MysekaiMissionUtility.GetMissionRewards(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        Mysekai.MysekaiMissionUtility.GetChildMissionProgressCount(/* … */);
        if (x19 == 0) goto B12;
        Mysekai.MysekaiMissionViewData.UpdateProgress(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static MysekaiMissionViewData CreateViewData(MasterMysekaiNormalMission masterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        Mysekai.MysekaiMissionUtility.GetMissionRewards(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionViewData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionViewData>(/* … */);
        return Result();
    }

    public static bool ExpansionToMissionScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B19;

    B17:
        if (x0 != 0) goto B20;
        goto B15;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B17;

    B19:
        UnresolvedCall();
        if (x21 == 0) goto B15;

    B20:
        UserDataManager.ContainsTemporaryCache(/* … */);
        if (w0 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if (x19 == 0) goto B15;
        UserDataManager.AddTemporaryCache(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.PushUIScreen(/* … */);

    B24:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static List<int> GetChildMissionAchivedList(int missionSheetId)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x19 == 0) goto B19;
        UnresolvedCall();
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetChildMissionProgressCount(int missionSheetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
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
        if (x8 == 0) goto B15;
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #2
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<MasterMysekaiNormalMission> GetChildMissions(int missionSheetId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMysekaiNormalMissions(/* … */);
        if (x0 == 0) goto B41;
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B41:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B42:
        return Result();

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B43;
        goto B16;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B43;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B42;

    B20:
        UnresolvedCall();
        goto B39;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UserMysekaiNormalMissionSheet GetCurrentMissionSheet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static int GetCurrentMissionSheetId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static MasterMysekaiNormalMissionSheet GetLastMissionSheet()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiNormalMissionSheets(/* … */);
        if (x0 == 0) goto B11;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 != 0) goto B19;
        if (w10 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static List<MysekaiMissionRewardData> GetMissionRewards(int normalMissionId)
    {
        // Generated implementations: 1, 24 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMysekaiNormalMissionRewards(/* … */);
        if (x0 == 0) goto B46;
        if (w9 == 0) goto B66;
        if (x20 == 0) goto B67;

    B62:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B63:
        if (x9 == 0) goto B64;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B9;

    B64:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B36;

    B66:
        UnresolvedCall();
        if (x20 != 0) goto B62;

    B67:
        if (w10 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B63;

    B16:
        UnresolvedCall();

    B69:
        CallIndirect(x9);
        if (x0 == 0) goto B36;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        CallConstructor<Mysekai.MysekaiMissionRewardData>(/* … */);
        if (x19 == 0) goto B47;
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B36:
        UnresolvedCall();
        goto B49;

    B37:
        if (x21 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x20 != 0) goto B50;

    B46:
        return Result();

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B38;
        goto B45;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UserMysekaiNormalMission GetMissionUserData(int missionSheetId, int normalMissionId)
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
        if (x19 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMysekaiNormalMissionSheet(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x22 == 0) goto B21;
        MasterDataManager.GetMasterMysekaiNormalMissionSheet(/* … */);
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.GE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMysekaiNormalMissions(/* … */);
        if (x0 == 0) goto B17;
        goto B18;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x20 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B20;

    B16:
        UnresolvedCall();
        goto B19;

    B17:

    B18:
        UnresolvedCall();

    B19:
        CallConstructor<ApiData.UserMysekaiNormalMission>(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static MasterMysekaiNormalMission GetParentMission(int missionSheetId)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiNormalMissions(/* … */);
        if (x0 == 0) goto B12;
        if (w9 == 0) goto B16;
        if (x19 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B20;

    B17:
        if (w10 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool IsAllCompleted()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B6:
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        Mysekai.MysekaiMissionUtility.GetLastMissionSheet(/* … */);
        if (x0 == 0) goto B18;

    B10:
        // cmp w8, w20
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp x8, #0
        return Result();

    B16:
        return Result();

    B17:
        Mysekai.MysekaiMissionUtility.GetLastMissionSheet(/* … */);
        if (x0 != 0) goto B10;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static bool IsChildMissionAchieved(int missionSheetId, int normalMissionId)
    {
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool IsChildMissionAllAchieved()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B23;
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        if (x0 == 0) goto B21;
        if (w8 != 0) goto B6;

    B15:

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B25;
        if ((w19 & (1UL << 0)) == 0) goto B19;

    B18:
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B45;

    B21:
        UnresolvedCall();
        goto B45;

    B22:
        UnresolvedCall();
        goto B45;

    B23:
        UnresolvedCall();
        goto B45;

    B24:
        UnresolvedCall();
        goto B45;

    B25:
        UnresolvedCall();
        goto B45;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        goto B39;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        goto B16;

    B37:

    B38:
        UnresolvedCall();

    B39:
        // cmp w19, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogException(/* … */);
        goto B18;

    B44:
        UnresolvedCall();
        UnresolvedCall();

    B45:
        goto B38;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsChildMissionReceiveAvailable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        Mysekai.MysekaiMissionUtility.GetMissionUserData(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void SetNoticeWait(bool isWait)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        return;

    B12:
        UnresolvedCall();
    }

    public static UniTask ShowMissionComoplete(int missionSheetId, CancellationToken ct)
    {
        // Async MoveNext: 1412 bytes, 77 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiNormalMissionSheet x1
        // Async call: System.String.Format x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowMissionComoplete(string text, CancellationToken ct)
    {
        // Async MoveNext: 1084 bytes, 50 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.MysekaiMissionCompleteDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowMissionStart(int missionSheetId, CancellationToken ct)
    {
        // Async MoveNext: 1412 bytes, 77 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiNormalMissionSheet x1
        // Async call: System.String.Format x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowMissionStart(string text, CancellationToken ct)
    {
        // Async MoveNext: 1144 bytes, 51 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.MysekaiMissionStartDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 11.
}
