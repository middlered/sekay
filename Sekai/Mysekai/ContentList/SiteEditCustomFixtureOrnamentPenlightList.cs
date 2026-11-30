// Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentPenlightList
namespace Sekai.Mysekai.ContentList;

class SiteEditCustomFixtureOrnamentPenlightList
{
    public SiteEditCustomFixtureOrnamentPenlightList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private IEnumerable<UserResource> GetFilteredCellDataList(List<UserResource> cellDataList)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;

    B2:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B2;

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    private string GetSortTypeAlphabeticalOrderOrderValue(UserResource sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x0 == 0) goto B6;
        goto B7;

    B6:

    B7:
        // cmp x8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(UserResource sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Initialize(Action<UserResource, int> onSelectCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UIPartsFilterButton.Initialize(/* … */);
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    protected override void InitializeListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.InitializeListView);

    B5:
        UnresolvedCall();
    }

    private bool IsFiltered()
    {
        // cmp w8, #7
        return Result();
    }

    private bool IsValidFilter(UserResource target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMysekaiPenlightUnit(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #7
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        // cmp w8, w9
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        // cmp w10, w9
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPenlightList.SetupCell(/* … */);
        if (x0 == 0) goto B10;
        UIPartsItemThumbnail.SetSeName(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void OnFiltered(UnitType unitType)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #7
        UIPartsFilterButton.set_Filter(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void OnSelectPenlight(UserResource userResource, int index)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void RefreshFilterButton()
    {
        if (x0 == 0) goto B2;
        // cmp w8, #7
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B2:
        UnresolvedCall();
    }

    private void SetupCell(int index, UIPartsItemThumbnailListViewItem cell, UserResource userResource)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup);

    B5:
        UnresolvedCall();
    }

    private void ShowFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.UnitFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private IEnumerable<UserResource> SortCellDataList(IEnumerable<UserResource> sortList, SortType sortType, SortOrderBy sortOrder)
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

    B2:
        // cmp w22, #4
        if (ArmCondition.EQ) goto B6;
        if (w22 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B7;

    B5:
        TailCall(System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 != 0) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UserResourceFactory.GetUserResources(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPenlightList.GetFilteredCellDataList(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPenlightList.SortCellDataList(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.SetNothingMessage);

    B14:
        UnresolvedCall();
    }

    public override void UpdateView()
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B4;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPenlightList.UpdateCellDataList(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #7
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B4:
        UnresolvedCall();
    }

}
