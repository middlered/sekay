// Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList
namespace Sekai.Mysekai.ContentList;

class SiteEditCustomFixtureOrnamentCollectionList
{
    public SiteEditCustomFixtureOrnamentCollectionList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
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
        // Generated implementations: 3, 612 bytes total.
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
        if (x19 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;

    B12:
        // cmp x8, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(UserResource sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        UserDataManager.GetUserCustomProfileResource(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(UserResource sort)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CustomProfile.CustomProfileUtility.GetAllCollectionMasterData(/* … */);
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

    private long GetSortTypeGetOrderValue(UserResource sort)
    {
        return Result();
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
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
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

    private bool IsFilteredByViewType(CustomProfileResourceCollectionType collectionType)
    {
        // cmp w1, #2
        // tst w1, #0xfffffffd
        // cmp w8, #3
        // cmp w8, #2
        // cmp w1, #0
        // cmp w8, #1
        // cmp w8, #0
        // cmp w8, #1
        return Result();
    }

    private bool IsValidFilter(UserResource target)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B32;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B37;
        System.Enum.IsDefined(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B37:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if (w0 == 0) goto B20;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.FixtureSiteLayoutedManager.IsPlaceableCustomProfileCollectionResource(/* … */);
        if (w0 == 0) goto B20;
        _ = CustomProfile.MasterResource.CustomProfileResourceCollectionType;
        // cmp w9, #1
        if (ArmCondition.GT) goto B42;
        if (w9 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B24;

    B19:

    B20:
        return Result();

    B42:
        // cmp w9, #2
        if (ArmCondition.EQ) goto B45;
        // cmp w9, #3
        if (ArmCondition.NE) goto B20;
        // tst w8, #0xfffffffd
        if (ArmCondition.EQ) goto B19;

    B24:
        // cmp w8, #7
        if (ArmCondition.NE) goto B26;
        goto B20;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetCustomProfileCollectionResourceUnitByResourceId(/* … */);
        if (x0 == 0) goto B30;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B31;

    B45:
        // cmp w8, #2
        if (ArmCondition.NE) goto B19;
        goto B24;

    B30:

    B31:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, w19
        goto B20;

    B32:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x21 == 0) goto B9;
        // cmp w10, w8
        if (ArmCondition.LO) goto B8;
        // cmp x9, x1
        if (ArmCondition.NE) goto B8;
        // cmp w10, w8
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B10;

    B8:
        UnresolvedCall();

    B9:

    B10:
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x0 == 0) goto B19;
        // cmp w8, w1
        if (ArmCondition.LE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList.SetupCell(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UIPartsItemThumbnail.SetSeName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<Mysekai.MysekaiEventAction>(/* … */);
        if (x21 == 0) goto B19;
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.RemoveAllEventDispatcher(/* … */);
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.SetupEventDispatcher(/* … */);
        if (x8 == 0) goto B18;
        CallIndirect(x9);

    B18:
        return;

    B19:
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

    private void OnSelectCollection(UserResource userResource, int index)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void RefreshFilterButton()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #7
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B5:
        UnresolvedCall();
    }

    public void SetOnSearch(Action onSearch)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsFilterButton.SetCallback);

    B5:
        UnresolvedCall();
    }

    public void SetViewType(SiteEditCustomFixtureOrnamentCollectionList.ViewType viewType)
    {
        return;
    }

    private void SetupCell(int index, UIPartsItemThumbnailListViewItem cell, UserResource userResource)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B10;
        _ = UserResource.ResourceType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourcePlaceableCount(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup(/* … */);
        if (x22 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B10:
        UnresolvedCall();
    }

    private void ShowFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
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

    B9:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.UnitFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private IEnumerable<UserResource> SortCellDataList(IEnumerable<UserResource> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w22, #2
        if (ArmCondition.GT) goto B16;
        if (w22 == 0) goto B4;
        // cmp w22, #2
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B18;

    B16:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B19;
        // cmp w22, #4
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B18:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B10;

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 != 0) goto B11;

    B5:
        return Result();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B5;

    B11:
        TailCall(System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCellDataEvent(UIPartsItemThumbnailListViewItem cell, int index, MysekaiEventDataBase dataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B17;
        // cmp w8, w20
        if (ArmCondition.LE) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.FixtureSiteLayoutedManager.IsPlaceableCustomProfileCollectionResource(/* … */);
        if (w0 == 0) goto B13;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList.SetupCell(/* … */);
        return;

    B13:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B17:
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
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList.GetFilteredCellDataList(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList.SortCellDataList(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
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
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList.UpdateCellDataList(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #7
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B4:
        UnresolvedCall();
    }

}
