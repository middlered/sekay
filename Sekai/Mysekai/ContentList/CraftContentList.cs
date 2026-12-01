// Sekai.Mysekai.ContentList.CraftContentList
namespace Sekai.Mysekai.ContentList;

class CraftContentList
{
    public CraftContentList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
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
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        // cmp w8, #0x15
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B52;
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
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogError(/* … */);
        goto B36;

    B52:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 == 0) goto B36;

    B24:
        if (x8 == 0) goto B46;
        // cmp w9, #1
        if (ArmCondition.NE) goto B57;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x1 != 0) goto B56;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B46;
        if (x9 == 0) goto B46;
        goto B43;

    B36:
        return Result();

    B57:
        if (x9 == 0) goto B46;

    B43:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckParentCategoryFilter);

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
        if (x8 == 0) goto B10;
        // cmp w8, #0x14
        if (ArmCondition.GT) goto B2;
        // cmp w8, #9
        // ccmp w8, #0x14, #4, ne
        if (ArmCondition.NE) goto B12;
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterCraftFixture);

    B10:
        return Result();

    B2:
        // cmp w8, #0x15
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #0x16
        if (ArmCondition.NE) goto B12;
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterLimitedCraftFixture);

    B17:
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.CheckFilterLimitedCraftFixture);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckFilterItem(MasterMysekaiBlueprint sort)
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B22;
        if (x1 == 0) goto B13;

    B21:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return Result();

    B11:
        return Result();

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B21;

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

    private bool CheckFilterLimitedCraftFixture(MasterMysekaiBlueprint sort, bool applySearchFilter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        if (w21 == 0) goto B36;
        // cmp w8, #0x15
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B35;
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 != 0) goto B36;

    B13:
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
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        return Result();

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

    B35:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 == 0) goto B13;

    B36:
        return Result();

    B26:
        UnresolvedCall();
    }

    private bool CheckFilterTool(MasterMysekaiBlueprint sort)
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B22;
        if (x1 == 0) goto B13;

    B21:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return Result();

    B11:
        return Result();

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B21;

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
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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

    public int GetCellDataIndex(MasterMysekaiBlueprint blueprint, MasterMysekaiBlueprintTerm term)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex);

    B4:
        UnresolvedCall();
    }

    private ValueTuple<int, bool> GetCraftViewData(MasterMysekaiBlueprint blueprint)
    {
        // Generated implementations: 5, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B34;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        if (w0 != 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B44;
        goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        goto B29;

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B39;
        if (x1 != 0) goto B43;
        goto B40;

    B38:
        goto B29;

    B39:
        UnresolvedCall();
        if (x1 != 0) goto B43;

    B40:
        if (w10 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        goto B45;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B44;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:

    B45:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Sum(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual List<CraftCellData> GetFilteredCellDataList(List<CraftCellData> cellDatas)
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

    private MysekaiFixtureFilteredData.SearchTargetType GetSearchTargetType()
    {
        // cmp w8, #0x15
        return Result();
    }

    public static MysekaiFixtureFilteredData.SearchTargetType GetSearchTargetType(ContentListType contentListType)
    {
        // cmp w0, #0x15
        return Result();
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
        // cmp w8, #2
        if (ArmCondition.HI) goto B5;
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
        // cmp w8, #4
        if (ArmCondition.GT) goto B29;
        // cmp w9, #2
        if (ArmCondition.LO) goto B10;
        // cmp w9, #2
        // ccmp w8, #0, #4, hs
        if (ArmCondition.EQ) goto B5;
        goto B41;

    B29:
        // cmp w8, #6
        if (ArmCondition.LE) goto B36;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #9
        if (ArmCondition.NE) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B23;
        goto B24;

    B36:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B5;

    B41:
        // cmp w8, #2
        if (ArmCondition.HI) goto B10;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B23;
        goto B24;

    B10:
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B23;

    B18:
        goto B24;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 != 0) goto B18;

    B23:

    B24:
        // cmp x8, #0
        return Result();

    B25:
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(MasterMysekaiBlueprint blueprint)
    {
        // Generated implementations: 7, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x8 == 0) goto B46;
        // cmp w8, #8
        if (ArmCondition.LE) goto B47;
        // cmp w9, #9
        if (ArmCondition.LO) goto B6;
        // cmp w9, #3
        if (ArmCondition.HS) goto B53;
        if (x0 == 0) goto B36;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #2
        if (ArmCondition.NE) goto B61;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x1 != 0) goto B17;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        goto B58;

    B46:
        return Result();

    B47:
        // cmp w8, #6
        if (ArmCondition.GT) goto B49;
        // cmp w9, #4
        if (ArmCondition.HS) goto B51;

    B6:
        return Result();

    B49:
        // cmp w8, #7
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #8
        if (ArmCondition.NE) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B24;

    B61:
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x1 != 0) goto B34;
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:

    B58:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B51:
        if (w8 == 0) goto B6;
        goto B37;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B24;

    B53:
        // cmp w8, #9
        if (ArmCondition.NE) goto B37;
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (ArmCondition.HI) goto B13;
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

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B5;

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
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;

    B37:
        UserResourceFactory.GetTutorialUserBlueprintCellDataList(/* … */);
        goto B7;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B37;

    B38:
        UserResourceFactory.GetUserBlueprintCellDataList(/* … */);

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
        if ((w8 & (1UL << 0)) != 0) goto B19;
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
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        // cmp w8, #0x15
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

    private int IsCanCraftOrderValue(CraftCellData cellData)
    {
        if (x1 == 0) goto B3;
        MysekaiUserDataUtility.IsCanCraftAnyColor(/* … */);
        return Result();

    B3:
        UnresolvedCall();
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
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x23 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B22;
        // cmp w10, w8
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
        if (x28 == 0) goto B21;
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
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B21;
        // cmp w8, w9
        UnityEngine.GameObject.SetActive(/* … */);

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
        // Generated implementations: 2, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x21 != 0) goto B49;
        goto B45;

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B45;

    B49:
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B15;
        // cmp w10, w8
        if (ArmCondition.LO) goto B46;
        // cmp x9, x1
        if (ArmCondition.NE) goto B46;
        // cmp w10, w8
        if (ArmCondition.LO) goto B46;
        // cmp x8, x1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        if (x8 != 0) goto B16;
        goto B45;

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
        if (w8 == 0) goto B56;
        if (x1 == 0) goto B30;

    B55:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B42;

    B56:
        UnresolvedCall();
        if (x1 != 0) goto B55;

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
        if (w8 == 0) goto B59;
        if (x1 == 0) goto B60;

    B58:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B42;

    B41:
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B42:
        if (x8 == 0) goto B44;
        CallIndirect(x9);

    B44:
        return;

    B59:
        UnresolvedCall();
        if (x1 != 0) goto B58;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B41;
        goto B42;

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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsFilterButton.SetCallback);

    B5:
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
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x19 == 0) goto B39;
        if (x8 == 0) goto B37;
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
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B71:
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

    protected virtual List<CraftCellData> SortCellDataList(List<CraftCellData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 9, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        // cmp w22, #2
        if (ArmCondition.GT) goto B23;
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B37;

    B23:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B35;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B34;
        // cmp w22, #6
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B36;

    B26:
        // cmp w22, #2
        if (ArmCondition.NE) goto B19;
        Mysekai.ContentList.CraftContentList.SortCellDataListSortTypeGet(/* … */);
        if (w20 != 0) goto B38;

    B33:
        goto B29;

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B36:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B37:
        Mysekai.ContentList.CraftContentList.ThenByTermOrder(/* … */);
        if (w20 == 0) goto B33;

    B38:
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B19:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<CraftCellData> SortCellDataListForTutorial(List<CraftCellData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 11, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        // cmp w22, #2
        if (ArmCondition.GT) goto B18;
        if (ArmCondition.HS) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B22;

    B18:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B29;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B28;
        // cmp w22, #6
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B30;

    B21:
        // cmp w22, #2
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B30:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B22:
        if (w20 == 0) goto B24;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);

    B24:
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

    private IEnumerable<CraftCellData> SortCellDataListSortTypeGet(List<CraftCellData> sortList)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.ThenByTermOrder);
    }

    internal void SyncSelectIndexWithoutNotify(int index)
    {
        return;
    }

    private static IOrderedEnumerable<CraftCellData> ThenByTermOrder(IOrderedEnumerable<CraftCellData> list)
    {
        // Generated implementations: 2, 292 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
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
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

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
        TailCall(System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);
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
        if (x8 == 0) goto B11;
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
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        // cmp w8, #0x15
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        Mysekai.ContentList.CraftContentList.SortCellDataListForTutorial(/* … */);
        goto B25;

    B24:
        CallIndirect(x9);

    B25:
        if (x21 == 0) goto B19;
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
        if ((w8 & (1UL << 0)) != 0) goto B17;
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
        // cmp w8, #0x15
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
