// Sekai.Mysekai.ContentList.CraftContentList
namespace Sekai.Mysekai.ContentList;

class CraftContentList
{
    public CraftContentList()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool CheckFilter(MasterMysekaiBlueprint sort)
    {
        if (x8 == 0) goto B6;
        if (x1 == 0) goto B8;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B7;
        if (w0 != 0) goto B9;

    B5:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterFixture);

    B6:
        return Result();

    B7:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterTool);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckFilterCraftFixture(MasterMysekaiBlueprint sort)
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass54_0>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B46;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x20 == 0) goto B46;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B23;
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 != 0) goto B24;
        goto B36;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterBirthdayPartyMysekaiFixtureByFixtureId(/* … */);
        if (x0 != 0) goto B36;
        goto B6;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B17:
        if (w8 == 0) goto B39;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B36;

    B23:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 == 0) goto B36;

    B24:
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B41;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x23 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B46;
        if (x9 == 0) goto B46;
        goto B43;

    B36:
        return Result();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B41:
        if (x9 == 0) goto B46;

    B43:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckParentCategoryFilter);

    B44:
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B46:
        UnresolvedCall();
    }

    private bool CheckFilterFixture(MasterMysekaiBlueprint sort)
    {
        if (x8 == 0) goto B5;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #0x15
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B7;

    B4:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterCraftFixture);

    B5:
        return Result();

    B6:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterLimitedCraftFixture);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckFilterItem(MasterMysekaiBlueprint sort)
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass31_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B9:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B16:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B18:
        UnresolvedCall();
    }

    private bool CheckFilterLimitedCraftFixture(MasterMysekaiBlueprint sort)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B26;

    B6:
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B9;

    B7:

    B8:
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterBirthdayPartyMysekaiFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        goto B7;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    private bool CheckFilterTool(MasterMysekaiBlueprint sort)
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass30_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B9:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B16:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B18:
        UnresolvedCall();
    }

    private bool CheckParentCategoryFilter(List<int> selectCellIds, int id)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass57_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public int GetCellDataIndex(MasterMysekaiBlueprint blueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf);

    B4:
        UnresolvedCall();
    }

    private ValueTuple<int, bool> GetCraftViewData(MasterMysekaiBlueprint blueprint)
    {
        // Generated implementations: 5, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass46_0>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B15;
        if (w0 != 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x20 != 0) goto B27;
        goto B24;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        goto B29;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        goto B28;

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Sum(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B30:
        goto B29;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual List<MasterMysekaiBlueprint> GetFilteredCellDataList(List<MasterMysekaiBlueprint> cellDatas)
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private object GetSelectedCellData(int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w19 & (1UL << 31)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B9;
        // cmp w8, w19
        if (ArmCondition.LE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private SortType[] GetSortType(ContentListType listType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private string GetSortTypeAlphabeticalOrderOrderValue(MasterMysekaiBlueprint sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w8, #9
        if (ArmCondition.HI) goto B9;
        TailJumpIndirect(x10);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B23;
        goto B24;

    B9:
        // cmp w8, #0x14
        if (ArmCondition.EQ) goto B5;

    B10:
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 != 0) goto B18;
        goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 == 0) goto B23;

    B18:
        goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B23;
        goto B24;

    B23:

    B24:
        // cmp x8, #0
        return Result();

    B25:
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(MasterMysekaiBlueprint blueprint)
    {
        // Generated implementations: 7, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass38_0>(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w8, #0x15
        if (ArmCondition.HI) goto B37;
        TailJumpIndirect(x10);
        return Result();

    B7:
        return Result();
        if (x0 == 0) goto B36;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #2
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B24:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;
        return Result();

    B26:
        return Result();

    B27:
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x20 != 0) goto B34;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:

    B35:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(MasterMysekaiBlueprint sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x19 == 0) goto B14;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B10;
        if (w0 != 0) goto B15;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B13;
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B13;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(MasterMysekaiBlueprint sort)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass37_0>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private int GetSortTypeLayoutCostOrderValue(MasterMysekaiBlueprint blueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w8, #6
        if (ArmCondition.HI) goto B10;
        // tst w8, w9
        if (ArmCondition.EQ) goto B11;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B9;

    B9:
        return Result();

    B10:
        // cmp w8, #0x14
        if (ArmCondition.EQ) goto B5;

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private void InitListTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B7;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsLeftTabListController.SetDisplayingSubTab);

    B7:
        UnresolvedCall();
    }

    private void InitListView()
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        UserResourceFactory.GetTutorialUserBluePrints(/* … */);
        goto B7;

    B6:
        UserResourceFactory.GetUserBluePrints(/* … */);

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x21 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B12:
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B27;
        UI.ListView.SetContentPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B22;
        // fcmp s1, #0.0
        if (ArmCondition.EQ) goto B26;

    B22:
        if (x0 == 0) goto B27;
        UI.ListView.SetContentPosition(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = Mysekai.MysekaiFixtureFilteredData.IsFiltered;
        if (x20 == 0) goto B6;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.ContentList.CraftContentList.GetSortType(/* … */);
        if (x20 == 0) goto B6;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private int IsCanCraftOrderValue(MasterMysekaiBlueprint arg)
    {
        MysekaiUserDataUtility.IsCanCraftAnyColor(/* … */);
        return Result();
    }

    private bool IsLimitedCraftFixture(MasterMysekaiBlueprint master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterBirthdayPartyMysekaiFixtureByFixtureId(/* … */);
        // cmp x0, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsMissionTarget(MasterMysekaiBlueprint blueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiMissionRequireData.IsMissionCraftFixture);

    B7:
        UnresolvedCall();
    }

    public override void OnClickCell(object obj, int index)
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        UI.UIPartsLeftTabListController.HideSubTabList(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentList.<>c__DisplayClass42_0>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x23 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B22;
        // cmp x10, x1
        if (ArmCondition.NE) goto B22;
        // cmp w11, w8
        if (ArmCondition.LO) goto B22;
        // cmp x8, x1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B21;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B11:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B21;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #3
        if (ArmCondition.HS) goto B23;
        Mysekai.ContentList.CraftContentList.GetCraftViewData(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        MysekaiUserDataUtility.IsCanCraftAnyColor(/* … */);
        Mysekai.ContentList.CraftContentList.IsMissionTarget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B21;
        Mysekai.ContentList.CraftThumbnailViewItem.Setup(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, w9
        Mysekai.ContentList.CraftThumbnailViewItem.SetSelected(/* … */);

    B18:
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    protected virtual void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B45;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B45;

    B6:
        UI.ListView.SetContentPosition(/* … */);
        if (w8 == 0) goto B14;
        if (x20 == 0) goto B15;

    B8:
        // cmp w10, w8
        if (ArmCondition.LO) goto B46;
        // cmp x10, x1
        if (ArmCondition.NE) goto B46;
        // cmp w11, w8
        if (ArmCondition.LO) goto B46;
        // cmp x8, x1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        if (x8 != 0) goto B16;
        goto B45;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B16:
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        if (x20 == 0) goto B24;
        Mysekai.ContentList.CraftContentList.GetSelectedCellData(/* … */);
        CallIndirect(x8);

    B24:
        if (x8 == 0) goto B45;
        if (w8 == 0) goto B29;
        if (x21 == 0) goto B30;

    B27:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B42;

    B29:
        UnresolvedCall();
        if (x21 != 0) goto B27;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B33:
        if (w8 == 0) goto B36;
        if (x21 != 0) goto B40;
        goto B37;

    B36:
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B42;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B42:
        if (x8 == 0) goto B44;
        CallIndirect(x9);

    B44:
        return;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public void RefreshSideTab()
    {
        Mysekai.ContentList.CraftContentList.SetupMissionInfoForSideTab(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsLeftTabListController.RefreshAllItem);

    B2:
        UnresolvedCall();
    }

    private void ResetBackupScrollPosition()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    private void ResetListViewContentPosition()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    public void SelectFirstItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x0 == 0) goto B14;
        UI.ListView.GetFirstItem(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B13;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B8:
        if (x19 == 0) goto B14;
        // cmp w10, w9
        if (ArmCondition.LO) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void SetFixtureFilterToggleActive(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetNothingMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        // cmp w20, #1
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    public override void SetOnSearch(Action onSearch)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsFilterButton.SetCallback);

    B2:
        UnresolvedCall();
    }

    public void SetOnSelectGenreTab(Action onSelect)
    {
        TailCall(Unresolved);
    }

    private void SetupMissionInfoForSideTab()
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
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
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
        if (x0 == 0) goto B37;
        if (x19 == 0) goto B38;
        if (x8 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B40;
        Mysekai.MysekaiMissionRequireData.IsMissionCraftMainGenre(/* … */);
        _ = UI.UIPartsLeftTabListCellBase.ViewData.HasSubData;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x28 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B19:
        if (x20 == 0) goto B22;
        // cmp w10, w9
        if (ArmCondition.LO) goto B31;
        // cmp x8, x1
        if (ArmCondition.NE) goto B31;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B33;
        Mysekai.MysekaiMissionRequireData.IsMissionCraftSubGenre(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B19;
        goto B5;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B42;

    B32:
        UnresolvedCall();
        goto B42;

    B33:
        UnresolvedCall();
        goto B42;

    B34:
        UnresolvedCall();
        goto B42;

    B35:
        UnresolvedCall();
        goto B42;

    B36:
        UnresolvedCall();
        goto B42;

    B37:
        UnresolvedCall();
        goto B42;

    B38:
        UnresolvedCall();
        goto B42;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupTagFilteredBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B12;
        _ = Mysekai.MysekaiFixtureFilteredData.IsFilteredTag;
        if (w8 == 0) goto B10;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.UIPartsHashTagFilteredBalloon.Setup(/* … */);
        if (x0 == 0) goto B12;
        UI.UIPartsHashTagFilteredBalloon.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsHashTagFilteredBalloon.Hide);

    B12:
        UnresolvedCall();
    }

    protected virtual List<MasterMysekaiBlueprint> SortCellDataList(List<MasterMysekaiBlueprint> sortList, SortType sortType, SortOrderBy sortOrder)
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
        // cmp w22, #6
        if (ArmCondition.HI) goto B19;
        TailJumpIndirect(x10);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentListGetSortComparer>(/* … */);
        if (x21 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (w20 != 0) goto B16;

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B17;
        UnresolvedCall();
        goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B14;
        UnresolvedCall();

    B13:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B14:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B15:
        if (w20 == 0) goto B9;

    B16:
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B17:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<MasterMysekaiBlueprint> SortCellDataListForTutorial(List<MasterMysekaiBlueprint> sortList, SortType sortType, SortOrderBy sortOrder)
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

    B2:
        // cmp w22, #6
        if (ArmCondition.HI) goto B15;
        TailJumpIndirect(x10);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B8;
        UnresolvedCall();
        goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B8:
        goto B11;
        UnresolvedCall();

    B10:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B12:
        if (w20 == 0) goto B14;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<MasterMysekaiBlueprint> SortCellDataListSortTypeGet(List<MasterMysekaiBlueprint> sortList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.CraftContentListGetSortComparer>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void UpdateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MysekaiUserDataUtility.IsCanCraftAnyColor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x22 == 0) goto B11;
        Mysekai.MysekaiMissionRequireData.IsMissionCraftFixture(/* … */);
        Mysekai.ContentList.CraftContentList.GetCraftViewData(/* … */);
        Mysekai.ContentList.CraftThumbnailViewItem.UpdateView(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    protected override void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        Mysekai.ContentList.CraftContentList.SortCellDataListForTutorial(/* … */);
        if (x21 != 0) goto B8;
        goto B19;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        CallIndirect(x9);
        if (x21 == 0) goto B19;

    B8:
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B19;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.SetNothingMessage);

    B19:
        UnresolvedCall();
    }

    public override void UpdateCellDataList()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x4);

    B4:
        UnresolvedCall();
    }

    public void UpdateCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x4);
    }

    private void UpdateFixtureFilteredData()
    {
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    public override void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ContentList.CraftContentList.InitListView(/* … */);
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        Mysekai.ContentList.CraftContentList.SetupMissionInfoForSideTab(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        CallIndirect(x9);
        Mysekai.ContentList.CraftContentList.InitListTab(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.MysekaiFixtureFilteredData.IsFiltered;
        if (x20 == 0) goto B8;
        UIPartsFilterButton.set_Filter(/* … */);
        Mysekai.ContentList.CraftContentList.SetupTagFilteredBalloon(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
