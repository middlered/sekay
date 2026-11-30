// Sekai.Mysekai.ContentList.CraftContentListGetSortComparer
namespace Sekai.Mysekai.ContentList;

class CraftContentListGetSortComparer
{
    public CraftContentListGetSortComparer()
    {
        TailCall(System.Object..ctor);
    }

    public int Compare(MasterMysekaiBlueprint source, MasterMysekaiBlueprint target)
    {
        // Generated implementations: 2, 96 bytes total.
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
        if (x21 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x22 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B11;

    B9:
        // cmp x8, #0
        goto B41;

    B10:

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B14:
        goto B41;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x22 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B22;

    B21:

    B22:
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
        // cmp x26, x1
        if (ArmCondition.NE) goto B31;
        if (w8 == 0) goto B32;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if (w0 != 0) goto B33;
        goto B39;

    B31:
        System.Int64.CompareTo(/* … */);
        goto B41;

    B32:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if (w0 == 0) goto B39;

    B33:
        if (w8 == 0) goto B38;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if (w0 == 0) goto B39;

    B35:
        if (x8 == 0) goto B42;
        if (x9 == 0) goto B42;
        goto B40;

    B38:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if (w0 != 0) goto B35;

    B39:
        Mysekai.ContentList.CraftContentListGetSortComparer.GetSortTypeDefaultOrderValue(/* … */);
        Mysekai.ContentList.CraftContentListGetSortComparer.GetSortTypeDefaultOrderValue(/* … */);

    B40:
        System.Int32.CompareTo(/* … */);

    B41:
        return Result();

    B42:
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(MasterMysekaiBlueprint sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B9;
        if (w0 != 0) goto B13;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B12;
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B12;
        return Result();

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

}
