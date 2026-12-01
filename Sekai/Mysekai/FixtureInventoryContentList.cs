// Sekai.Mysekai.FixtureInventoryContentList
namespace Sekai.Mysekai;

class FixtureInventoryContentList
{
    public FixtureInventoryContentList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ContentList.ContentListBase..ctor);
    }

    private bool CheckAllCategoryFilter(int fixtureCategoryId)
    {
        // Generated implementations: 4, 532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass47_0>(/* … */);
        if (x19 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private bool CheckCategoryFilter(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass44_0>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (w8 == 0) goto B7;
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 != 0) goto B8;
        goto B35;

    B7:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 == 0) goto B35;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x23 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B15;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B18;
        // cmp w9, #3
        if (ArmCondition.NE) goto B23;

    B15:
        if (w8 == 0) goto B20;
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B35;

    B18:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B23;
        goto B35;

    B20:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B21:
        if (x8 == 0) goto B41;
        // cmp w8, w9
        if (ArmCondition.NE) goto B35;

    B23:
        if (x8 == 0) goto B41;
        // cmp w9, #1
        if (ArmCondition.NE) goto B36;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x23 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B39;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        goto B38;

    B35:
        return Result();

    B36:
        if (x0 == 0) goto B41;

    B38:
        _ = Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData.MysekaiFixtureMainGenreId;
        TailCall(Sekai.Mysekai.FixtureInventoryContentList.CheckParentCategoryFilter);

    B39:
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B41:
        UnresolvedCall();
    }

    private bool CheckParentCategoryFilter(List<int> selectCellIds, int id)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass46_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void CreateCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.FixtureInventoryContentList.UserCustomFixtureCardArrayToFixtureThumbnailData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.FixtureInventoryContentList.UserFixtureArrayToFixtureThumbnailData(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        TailCall(Sekai.Mysekai.ContentList.ContentListBase.Dispose);
    }

    protected virtual List<UIPartsFixtureThumbnail.FixtureThumbnailData> GetFilteredCellDataList(UIPartsFixtureThumbnail.FixtureThumbnailData[] cellDatas)
    {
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

    public FixtureInventoryFixtureSelectData GetSelected(UIPartsLeftTabListCellBase.ViewData next)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass63_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass50_0>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #7
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        return Result();

    B10:
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass49_0>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #7
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B12;

    B9:
        return Result();

    B10:
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B12:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private int GetSortTypeLayoutCostOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        if (x8 == 0) goto B9;
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        return Result();

    B11:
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

    public void HideSubTabList()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsLeftTabListController.HideSubTabList);

    B5:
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
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B7;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B7;
        UI.UIPartsLeftTabListController.SetDisplayingSubTab(/* … */);
        return;

    B7:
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

    B2:
        Mysekai.FixtureInventoryContentList.CreateCellDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B12:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        Mysekai.FixtureInventoryContentList.InitListTab(/* … */);
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private bool IsFilteredByContentListType(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B7;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w9, #3
        if (ArmCondition.NE) goto B11;

    B7:
        if (w8 == 0) goto B12;
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B9:
        return Result();

    B10:
        goto B15;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B13:
        if (x8 == 0) goto B16;

    B15:
        // cmp w8, w9
        return Result();

    B16:
        UnresolvedCall();
    }

    private void OnCellClick(FixtureSelectCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B9;
        // cmp w8, w1
        if (ArmCondition.LE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);

    B7:
        return;

    B8:
        TailJumpIndirect(x4);

    B9:
        UnresolvedCall();
    }

    public override void OnClickCell(object obj, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        Mysekai.ContentList.ContentListBase.OnClickCell(/* … */);
        if (x0 == 0) goto B14;
        UI.UIPartsLeftTabListController.HideSubTabList(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, w20
        if (ArmCondition.LE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        // cmp w9, #2
        CallIndirect(x8);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass53_0>(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B15;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        // cmp w10, w8
        if (ArmCondition.LO) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        if (x23 != 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        if (x23 == 0) goto B14;

    B11:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UI.FixtureSelectCell.Setup(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, w9
        UI.FixtureSelectCell.SetSelected(/* … */);
        Mysekai.ContentList.ContentListBase.OnCreateCell(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void OnSelectMainGenre(UIPartsLeftTabListCellBase.ViewData data)
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass59_0>(/* … */);
        if (x22 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B43;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B43;

    B7:
        if (x9 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B55;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B44;
        if (x23 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryFixtureSelectData>(/* … */);
        if (x23 == 0) goto B51;
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (x23 == 0) goto B51;
        UI.ListView.SetContentPosition(/* … */);
        if (x1 == 0) goto B27;
        // cmp w11, w9
        if (ArmCondition.LO) goto B52;
        // cmp x10, x8
        if (ArmCondition.NE) goto B52;
        // cmp w11, w9
        if (ArmCondition.LO) goto B52;
        // cmp x9, x8
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        if (x0 != 0) goto B28;
        goto B51;

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B28:
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B51;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UI.ListView.CreateViewItem(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B37;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B34;
        // fcmp s1, #0.0
        if (ArmCondition.EQ) goto B36;

    B34:
        if (x0 == 0) goto B51;
        UI.ListView.SetContentPosition(/* … */);

    B36:
        goto B40;

    B37:
        if (x0 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);

    B40:
        Mysekai.ContentList.ContentListBase.SetSelectedObjectAndIndex(/* … */);

    B41:
        if (x8 == 0) goto B43;
        CallIndirect(x9);

    B43:
        return;

    B44:
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryFixtureSelectData>(/* … */);
        if (x23 == 0) goto B51;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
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

    public void SelectFixtureFirstItem()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B5:
        UnresolvedCall();
    }

    public void SetCanRecycleAction(Action<bool, int, bool> canRecycleAction)
    {
        TailCall(Unresolved);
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

    public void SetOnSelectGenreTab(Action<UIPartsLeftTabListCellBase.ViewData, UIPartsLeftTabListCellBase.ViewData> onSelect)
    {
        TailCall(Unresolved);
    }

    public override void SetOnSortDropDown(Action sortDropDown)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.ContentListSortDropDown.SetDropDownAction);

    B5:
        UnresolvedCall();
    }

    public override void SetOnSortOrder(Action action)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.ContentListSortDropDown.SetSortOrderAction);

    B5:
        UnresolvedCall();
    }

    public void SetViewType(FixtureInventoryContentList.ViewType viewType)
    {
        return;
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
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsHashTagFilteredBalloon.Hide);

    B10:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.UIPartsHashTagFilteredBalloon.Setup(/* … */);
        if (x0 == 0) goto B14;
        UI.UIPartsHashTagFilteredBalloon.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B14:
        UnresolvedCall();
    }

    protected virtual List<UIPartsFixtureThumbnail.FixtureThumbnailData> SortCellDataList(List<UIPartsFixtureThumbnail.FixtureThumbnailData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        // cmp w22, #2
        if (ArmCondition.GT) goto B29;
        if (ArmCondition.HS) goto B32;
        if (w8 == 0) goto B18;
        if (x22 != 0) goto B22;
        goto B19;

    B29:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B33;
        // cmp w22, #6
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        goto B37;

    B32:
        // cmp w22, #2
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B23;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x22 != 0) goto B6;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        goto B23;

    B12:
        UnresolvedCall();

    B37:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B22;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:

    B23:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B25;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B25:
        return Result();

    B26:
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

    B2:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x23 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B15;

    B4:
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);

    B7:
        if (x1 != 0) goto B10;
        goto B12;

    B9:
        if (x1 == 0) goto B12;

    B10:
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B12:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UI.ListView.CreateViewItem(/* … */);
        TailCall(Sekai.Mysekai.FixtureInventoryContentList.SetNothingMessage);

    B15:
        UnresolvedCall();
    }

    public override void UpdateCellDataList()
    {
        Mysekai.FixtureInventoryContentList.CreateCellDataList(/* … */);
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    private void UpdateCells()
    {
        Mysekai.FixtureInventoryContentList.InitListView(/* … */);
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    private void UpdateFixtureFilteredData()
    {
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateSelectIndex(int selectedIndex)
    {
        return;
    }

    public override void UpdateView()
    {
        Mysekai.ContentList.ContentListBase.UpdateView(/* … */);
        Mysekai.FixtureInventoryContentList.InitListView(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B13;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        goto B14;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B10:
        if (x20 == 0) goto B13;

    B11:
        UIPartsFilterButton.set_Filter(/* … */);
        TailCall(Sekai.Mysekai.FixtureInventoryContentList.SetupTagFilteredBalloon);

    B12:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B11;

    B13:
        UnresolvedCall();
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData[] UserCustomFixtureCardArrayToFixtureThumbnailData(UserMysekaiCanvas[] fixtureList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B7;

    B26:
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x21 == 0) goto B25;

    B16:
        UnresolvedCall();

    B27:
        // cmp x27, x8
        if (ArmCondition.GE) goto B23;

    B7:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B27;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x21 != 0) goto B16;
        goto B25;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B27;
        UnresolvedCall();
        goto B26;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlacedCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B27;
        UnresolvedCall();
        goto B26;

    B23:
        if (x21 == 0) goto B25;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B25:
        UnresolvedCall();
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData[] UserFixtureArrayToFixtureThumbnailData(UserMysekaiFixture[] fixtureList)
    {
        // Generated implementations: 4, 568 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;
        goto B66;

    B5:
        UnresolvedCall();

    B6:

    B52:
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x21 == 0) goto B50;

    B8:
        UnresolvedCall();

    B9:
        // cmp x26, x8
        if (ArmCondition.GE) goto B48;

    B66:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureInventoryContentList.<>c__DisplayClass38_0>(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B51;
        if (x23 == 0) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B56;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x21 != 0) goto B8;
        goto B50;

    B22:
        if (x8 == 0) goto B50;
        if (w8 == 0) goto B42;
        Mysekai.MysekaiFixtureUtility.IsAppearance(/* … */);
        if (w0 == 0) goto B43;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 != 0) goto B5;
        goto B50;

    B56:
        if (x8 == 0) goto B50;
        if (w9 == 0) goto B61;
        Mysekai.MysekaiFixtureUtility.IsAppearance(/* … */);
        if (w0 == 0) goto B62;

    B59:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B50;
        UnresolvedCall();
        goto B52;

    B42:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsAppearance(/* … */);
        if (w0 != 0) goto B25;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        if (x8 == 0) goto B50;
        UnresolvedCall();
        goto B6;

    B61:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsAppearance(/* … */);
        if (w0 != 0) goto B59;

    B62:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlacedCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        if (x8 == 0) goto B50;
        UnresolvedCall();
        goto B52;

    B48:
        if (x21 == 0) goto B50;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    public IReadOnlyList<UIPartsFixtureThumbnail.FixtureThumbnailData> get_CellDataList()
    {
        return Result();
    }

    public FixtureInventoryContentList.ViewType get_PutViewType()
    {
        return Result();
    }

    public Vector2 get_ScrollPos()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.RectTransform.get_anchoredPosition);

    B4:
        UnresolvedCall();
    }

}
