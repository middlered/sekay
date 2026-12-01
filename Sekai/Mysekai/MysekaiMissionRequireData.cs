// Sekai.Mysekai.MysekaiMissionRequireData
namespace Sekai.Mysekai;

class MysekaiMissionRequireData
{
    public MysekaiMissionRequireData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public bool IsMissionCraftFixture(MasterMysekaiFixture fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool IsMissionCraftMainGenre(int meinGenreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B14;
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;
        return Result();

    B6:
        if (x0 == 0) goto B14;

    B7:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        if (x0 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B11:
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool IsMissionCraftSubGenre(int meinGenreId, int subGenreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        Mysekai.MysekaiMissionRequireData.IsMissionCraftMainGenre(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsMissionPutFixture(MasterMysekaiFixture fixture, int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B10:
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B12:
        return Result();

    B13:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public bool IsMissionPutMainGenre(int mainGenreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsMissionPutMainGenre(int mainGenreId, int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public bool IsMissionPutSubGenre(int mainGenreId, int subGenreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool IsPutFloor(int siteId)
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
        if (x0 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B72;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;

    B16:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B68;

    B17:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B69;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B39;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B69;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B103:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;
        goto B16;

    B38:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        if (x24 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B44;

    B43:
        // cmp w25, w8
        if (ArmCondition.GE) goto B53;

    B44:
        if (x27 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B43;
        goto B66;

    B53:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        if (x24 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B67;
        goto B58;

    B57:
        // cmp w25, w8
        if (ArmCondition.GE) goto B67;

    B58:
        if (x21 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B57;

    B66:
        goto B68;

    B67:

    B68:
        return Result();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B76;

    B71:
        UnresolvedCall();
        goto B76;

    B72:
        UnresolvedCall();
        goto B76;

    B73:
        UnresolvedCall();
        goto B76;

    B74:
        UnresolvedCall();
        goto B76;

    B75:
        UnresolvedCall();

    B76:
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B97;
        goto B97;
        goto B97;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        goto B99;

    B91:
        UnresolvedCall();
        goto B101;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsPutGround(int siteId)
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
        if (x0 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B56;
        // cmp w8, #2
        if (ArmCondition.HS) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        goto B36;

    B17:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B54;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B38;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B54;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #2
        if (ArmCondition.HS) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;

    B36:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B53;

    B37:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x24 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B43;

    B42:
        // cmp w25, w8
        if (ArmCondition.GE) goto B52;

    B43:
        if (x21 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B42;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.HI) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B42;
        goto B53;

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B61;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B82;
        goto B82;
        goto B82;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B38;
        goto B84;

    B76:
        UnresolvedCall();
        goto B86;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsPutWall(int siteId)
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
        if (x0 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B101:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B69;
        if (w8 != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        goto B36;

    B17:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B68;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B38;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B68;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B104:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B72;
        if (w8 != 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;

    B36:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B67;

    B37:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        if (x24 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B43;

    B42:
        // cmp w25, w8
        if (ArmCondition.GE) goto B52;

    B43:
        if (x27 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B68;
        if (w8 != 0) goto B42;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B42;
        goto B65;

    B52:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        if (x24 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;
        goto B57;

    B56:
        // cmp w25, w8
        if (ArmCondition.GE) goto B66;

    B57:
        if (x21 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B68;
        if (w8 != 0) goto B56;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if (w0 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B56;

    B65:
        goto B67;

    B66:

    B67:
        return Result();

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B75;

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:
        goto B86;
        goto B86;
        goto B86;
        goto B96;
        goto B96;
        goto B96;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B38;
        goto B98;

    B90:
        UnresolvedCall();
        goto B100;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:
        // cmp w1, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B18:
        UnresolvedCall();
    }

    public bool get_IsCraftFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x10 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsCraftTool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

}
