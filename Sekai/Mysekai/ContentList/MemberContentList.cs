// Sekai.Mysekai.ContentList.MemberContentList
namespace Sekai.Mysekai.ContentList;

class MemberContentList
{
    public MemberContentList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.ContentList.ContentListBase..ctor);
    }

    private bool CheckFilter(CardList.CellData sort)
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

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B8;

    B5:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B6:
        goto B16;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetUnitProfileTabs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x19 == 0) goto B17;
        _ = CardList.CellData.MasterCharacter;
        if (x0 == 0) goto B17;
        // cmp w20, w8

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private bool CheckParentCategoryFilter(List<int> selectCellIds, int id)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void CreateCellData()
    {
        // Generated implementations: 3, 432 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w8 == 0) goto B31;
        if (x1 != 0) goto B33;
        goto B10;

    B31:
        UnresolvedCall();
        if (x1 != 0) goto B33;

    B10:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x1 == 0) goto B37;

    B35:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B21;
        goto B29;

    B36:
        UnresolvedCall();
        if (x1 != 0) goto B35;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B29;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x1 != 0) goto B42;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B29;
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    private void CreateTab()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B7;

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;

    B3:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B16;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B7:
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B3;

    B8:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B17;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B17;
        UI.UIPartsLeftTabListController.SetDisplayingSubTab(/* … */);

    B16:
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

    private List<CardList.CellData> GetFilteredCellDataList(CardList.CellData[] cellDatas)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(CardList.CellData cellData)
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0xd
        if (ArmCondition.NE) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(CardList.CellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w8, #0xd
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(CardList.CellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private long GetSortTypeRarityOrderValue(CardList.CellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCardRarity(/* … */);
        if (x0 == 0) goto B11;
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    private void InitListTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B8;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsLeftTabListController.SetDisplayingSubTab(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.UIPartsFilterButton.Setup);

    B8:
        UnresolvedCall();
    }

    private void InitListView()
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
        UnresolvedCall();

    B2:
        Mysekai.ContentList.MemberContentList.CreateCellData(/* … */);
        if (x8 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x21 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B7:
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B22;
        UI.ListView.SetContentPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B17;
        // fcmp s1, #0.0
        if (ArmCondition.EQ) goto B21;

    B17:
        if (x0 == 0) goto B22;
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B7;
        if (x20 == 0) goto B6;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private bool IsFiltered()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B31;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B31;

    B10:
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B13;
        return Result();

    B13:
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B21;

    B19:
        return Result();

    B20:
        CallIndirect(x8);
        if (w0 != 0) goto B19;

    B21:
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B31;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B31;

    B29:
        if (x8 == 0) goto B31;
        // cmp w8, #0
        return Result();

    B31:
        UnresolvedCall();
    }

    private bool IsMatchCanvasFinshType(CardList.CellData data)
    {
        // Generated implementations: 2, 168 bytes total.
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
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (w8 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x19 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x19 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);

    B12:
        return Result();

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B19:
        if (w8 == 0) goto B16;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private bool IsMatchFilter(CardList.CellData d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.MemberContentList.IsMatchFilterUnitType(/* … */);
        if (w0 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x19 == 0) goto B14;
        _ = CardList.CellData.MasterCharacter;
        if (x0 == 0) goto B14;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return Result();

    B9:
        Mysekai.ContentList.MemberContentList.IsMatchCanvasFinshType(/* … */);
        if (w0 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        if (x19 == 0) goto B14;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool IsMatchFilterUnitType(CardList.CellData data)
    {
        if (w8 == 0) goto B21;
        if (x0 == 0) goto B23;
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.Unit;
        if (x0 == 0) goto B23;
        // cmp w9, w8
        if (ArmCondition.NE) goto B8;
        goto B21;

    B7:
        if (x0 == 0) goto B23;

    B8:
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.Unit;
        // cmp w8, w0
        if (ArmCondition.EQ) goto B21;

    B11:
        if (x0 == 0) goto B23;
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if (w0 == 0) goto B17;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.SubUnit;
        if (x0 == 0) goto B23;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B21;
        goto B18;

    B17:
        if (x0 == 0) goto B23;

    B18:
        _ = CardListFilterDialog.ViewData.IsFixedUnitType;
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x20 == 0) goto B23;
        _ = CardList.CellData.SubUnit;
        // cmp w8, w0
        if (ArmCondition.NE) goto B22;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private void OnClickFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x22 == 0) goto B9;
        if (x4 == 0) goto B15;

    B7:
        if (x20 == 0) goto B21;

    B8:
        Mysekai.CanvasMemberListFilterDialog.Setup(/* … */);
        TailCall(Unresolved);

    B9:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B11:
        if (w8 == 0) goto B24;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (x4 != 0) goto B7;

    B15:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B17:
        if (w8 == 0) goto B28;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (x20 != 0) goto B8;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;
    }

    protected override void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B35;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B36;
        // cmp x9, x1
        if (ArmCondition.NE) goto B36;
        // cmp w10, w8
        if (ArmCondition.LO) goto B36;
        // cmp x8, x1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        if (x24 != 0) goto B11;
        goto B35;

    B10:
        UnresolvedCall();
        if (x24 == 0) goto B35;

    B11:
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        UI.CardListCell.SetActiveCanvasBonusIcon(/* … */);
        if (x0 == 0) goto B35;
        UI.CardListCell.SetEnableLongPress(/* … */);
        if (x23 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        MysekaiCanvasUtility.IsEnoughMaterial(/* … */);
        UI.CardListCell.SetCover(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        Mysekai.ContentList.ContentListBase.OnCreateCell(/* … */);
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    private void OnFilterOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B47;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B47;

    B10:
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B47;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B47;

    B18:
        UnresolvedCall();
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B26;
        goto B47;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B47;

    B26:
        UnresolvedCall();
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        Mysekai.ContentList.MemberContentList.IsFiltered(/* … */);
        if (x20 == 0) goto B47;
        UIPartsFilterButton.set_Filter(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x20 == 0) goto B47;
        UI.ListView.SetContentPosition(/* … */);
        if (x20 == 0) goto B47;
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
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B47:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    protected virtual void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x21 != 0) goto B24;
        goto B20;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B20;

    B24:
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B15;
        // cmp w10, w8
        if (ArmCondition.LO) goto B21;
        // cmp x9, x1
        if (ArmCondition.NE) goto B21;
        // cmp w10, w8
        if (ArmCondition.LO) goto B21;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        if (x0 != 0) goto B16;
        goto B20;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B16:
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B20;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B20:
        UnresolvedCall();

    B21:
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

    public void SetOnCanvasTabSelected(Action<bool> onCanvasTabSelected)
    {
        TailCall(Unresolved);
    }

    protected virtual List<CardList.CellData> SortCellDataList(List<CardList.CellData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 2, 280 bytes total.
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
        // cmp w22, #5
        if (ArmCondition.EQ) goto B5;
        if (w22 != 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B25;

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B25:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B27;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B27:
        if (w9 == 0) goto B28;
        if (x19 != 0) goto B32;
        goto B29;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        goto B23;

    B28:
        UnresolvedCall();
        if (x19 != 0) goto B32;

    B29:
        if (w10 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:

    B23:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B24:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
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
        Mysekai.ContentList.MemberContentList.GetFilteredCellDataList(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (w8 == 0) goto B11;

    B7:
        if (x22 == 0) goto B12;

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B15;
        goto B34;

    B10:
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B34;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B34;
        UI.ListView.SetContentPosition(/* … */);
        Mysekai.ContentList.MemberContentList.SetNothingMessage(/* … */);
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B38;
        if (x1 == 0) goto B27;

    B37:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B30;

    B24:
        if (x8 == 0) goto B33;
        goto B32;

    B38:
        UnresolvedCall();
        if (x1 != 0) goto B37;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B24;

    B30:
        if (x8 == 0) goto B33;

    B32:
        CallIndirect(x9);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public override void UpdateCellDataList()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    private void UpdateFilterView()
    {
        Mysekai.ContentList.MemberContentList.IsFiltered(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B2:
        UnresolvedCall();
    }

    public override void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.UpdateView(/* … */);
        Mysekai.ContentList.MemberContentList.InitListView(/* … */);
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B5;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        Mysekai.ContentList.MemberContentList.InitListTab(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
