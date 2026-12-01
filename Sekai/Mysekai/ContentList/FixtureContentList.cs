// Sekai.Mysekai.ContentList.FixtureContentList
namespace Sekai.Mysekai.ContentList;

class FixtureContentList
{
    public FixtureContentList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.Mysekai.ContentList.ContentListBase..ctor);
    }

    private void AddListCell(FixtureSelectCell cell, int index, UpdateFixtureEventData eventData, int placeableCount)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x23 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        Mysekai.ContentList.FixtureContentList.RefreshCellData(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UI.FixtureSelectCell.Setup(/* … */);
        if (x8 == 0) goto B10;
        // cmp w8, #0
        if (ArmCondition.LE) goto B8;
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.Show);

    B10:
        UnresolvedCall();
    }

    public void ChangeTabParent(Transform transform, bool isActive)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetParent);

    B5:
        UnresolvedCall();
    }

    private bool CheckAllCategoryFilter(int fixtureCategoryId)
    {
        // Generated implementations: 4, 536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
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
        TailCall(Sekai.Mysekai.ContentList.FixtureContentList.CheckParentCategoryFilter);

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
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        Mysekai.ContentList.FixtureContentList.UserCustomFixtureCardArrayToFixtureThumbnailData(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.ContentList.FixtureContentList.UserFixtureArrayToFixtureThumbnailData(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        Mysekai.ContentList.ContentListBase.Dispose(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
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

    public bool GetScrollable()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomScrollRect.get_Scrollable);

    B3:
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
    {
        // Generated implementations: 2, 768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B10;
        // cmp w8, #7
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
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
        // Generated implementations: 2, 768 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B9;
        // cmp w8, #7
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B11;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        return Result();

    B13:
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

    public override void Hide()
    {
        Mysekai.ContentList.ContentListBase.Hide(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B8;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsLeftTabListController.SetDisplayingSubTab(/* … */);
        return;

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

    B2:
        Mysekai.ContentList.FixtureContentList.CreateCellDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B20;
        UI.ListView.SetContentPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B15;
        // fcmp s1, #0.0
        if (ArmCondition.EQ) goto B19;

    B15:
        if (x0 == 0) goto B20;
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        Mysekai.ContentList.FixtureContentList.InitListTab(/* … */);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B5:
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

    private bool IsFilteredByGenreSelection(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    private bool IsValidFilter(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B32;
        if (x21 == 0) goto B32;
        // cmp w8, #0
        if (ArmCondition.LE) goto B8;

    B5:
        if (w8 == 0) goto B11;
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 != 0) goto B12;
        goto B32;

    B8:
        if (w8 == 0) goto B24;
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 != 0) goto B25;
        goto B32;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFiltered(/* … */);
        if (w0 == 0) goto B32;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B18;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B30;
        // cmp w9, #3
        if (ArmCondition.NE) goto B31;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B33;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B31;
        goto B32;

    B24:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B32;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        if (x0 == 0) goto B33;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 == 0) goto B33;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B5;
        goto B32;

    B30:
        // cmp w8, w9
        if (ArmCondition.NE) goto B32;

    B31:
        TailCall(Sekai.Mysekai.ContentList.FixtureContentList.IsFilteredByGenreSelection);

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

    private void OnCellNotFound(MysekaiEventDataBase dataBase)
    {
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x21 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.ContentList.FixtureContentList.TryConvertUserFixturesToThumbnailData(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.ContentList.FixtureContentList.IsValidFilter(/* … */);
        if (w0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B21;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public override void OnClickCell(object obj, int index)
    {
        Mysekai.ContentList.ContentListBase.OnClickCell(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsLeftTabListController.HideSubTabList);

    B4:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B19;
        // cmp x9, x1
        if (ArmCondition.NE) goto B19;
        // cmp w10, w8
        if (ArmCondition.LO) goto B19;
        // cmp x8, x1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B18;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B11:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UI.FixtureSelectCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<Mysekai.MysekaiEventAction>(/* … */);
        if (x22 == 0) goto B18;
        UI.FixtureSelectCell.RemoveAllAndSetupEventDispatcher(/* … */);
        Mysekai.ContentList.ContentListBase.OnCreateCell(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B4:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void OnSelectGenre(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x21 != 0) goto B28;
        goto B25;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B25;

    B28:
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B14;
        // cmp w10, w8
        if (ArmCondition.LO) goto B12;
        // cmp x9, x1
        if (ArmCondition.NE) goto B12;
        // cmp w10, w8
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B15;

    B12:
        UnresolvedCall();

    B14:

    B15:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B21;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B25;
        UI.UIPartsLeftTabListController.SetExpansionOpenDelay(/* … */);

    B21:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureContentListGenreData>(/* … */);
        if (x8 == 0) goto B24;
        CallIndirect(x9);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void OnSelectTab()
    {
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        UI.UIPartsLeftTabListController.SetExpansionOpenDelay(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnUpdateFixtureCount(MysekaiEventDataBase data)
    {
        Mysekai.ContentList.FixtureContentList.SetupMissionInfoForSideTab(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsLeftTabListController.RefreshAllItem);

    B2:
        UnresolvedCall();
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData RefreshCellData(UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
    {
        // Generated implementations: 1, 84 bytes total.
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

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B19;
        if (w8 == 0) goto B24;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B19;

    B24:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterFixture(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B20;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x20 == 0) goto B20;
        Mysekai.MysekaiMissionRequireData.IsMissionPutFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private void ResetBackupScrollPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public override void ResetContentPositionOnUnScrollable()
    {
        Mysekai.ContentList.ContentListBase.ResetContentPositionOnUnScrollable(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UI.CustomScrollRect.Scrollable;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B8:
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

    public void SetOnTryShowSelector(Func<bool> onTryShowSelector)
    {
        TailCall(Unresolved);
    }

    private void SetupMissionInfoForSideTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B120:
        if ((w8 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();

    B122:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableMission;
        if (w0 == 0) goto B56;

    B7:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B77;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        Mysekai.MysekaiMissionUtility.ConvertContentTypeToSettableType(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B10:

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B123:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B70;
        if (x0 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        if (x8 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B67;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x0 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.MysekaiMissionUtility.AvailableMissionPutFixtureByMainGenre(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x0 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0x1b
        if (ArmCondition.EQ) goto B29;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #5

    B29:
        _ = UI.UIPartsLeftTabListCellBase.ViewData.HasSubData;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x26 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B35;

    B33:

    B34:
        // cmp x25, x8
        if (ArmCondition.GE) goto B10;

    B35:
        if (x22 == 0) goto B128;
        // cmp w10, w9
        if (ArmCondition.LO) goto B57;
        // cmp x8, x1
        if (ArmCondition.NE) goto B57;
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B41;

    B128:
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B61;
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B62;
        Mysekai.MysekaiMissionRequireData.IsMissionPutSubGenre(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.MysekaiMissionUtility.AvailableMissionPutFixtureByMainSubGenre(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0x1e
        goto B34;

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;
        if (x9 == 0) goto B56;

    B56:
        return;

    B57:
        UnresolvedCall();
        goto B76;

    B58:
        UnresolvedCall();
        goto B76;

    B59:
        UnresolvedCall();
        goto B76;

    B60:
        UnresolvedCall();
        goto B76;

    B61:
        UnresolvedCall();
        goto B76;

    B62:
        UnresolvedCall();
        goto B76;

    B63:
        UnresolvedCall();
        goto B76;

    B64:
        UnresolvedCall();
        goto B76;

    B65:
        UnresolvedCall();
        goto B76;

    B66:
        UnresolvedCall();
        goto B76;

    B67:
        UnresolvedCall();
        goto B76;

    B68:
        UnresolvedCall();
        goto B76;

    B69:
        UnresolvedCall();
        goto B76;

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

    B77:
        UnresolvedCall();
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B129:
        // cmp w1, #1
        if (ArmCondition.NE) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B53;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupTagFilteredBalloon()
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

    public override void Show()
    {
        Mysekai.ContentList.ContentListBase.Show(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    protected virtual List<UIPartsFixtureThumbnail.FixtureThumbnailData> SortCellDataList(List<UIPartsFixtureThumbnail.FixtureThumbnailData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 2, 184 bytes total.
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
        goto B13;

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
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        goto B23;

    B12:
        UnresolvedCall();

    B13:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B23;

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

    private static UIPartsFixtureThumbnail.FixtureThumbnailData TryConvertUserFixturesToThumbnailData(UserMysekaiFixture fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B13;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x22 == 0) goto B13;
        Mysekai.MysekaiMissionRequireData.IsMissionPutFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);

    B15:
        return Result();

    B11:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void UpdateCellDataEvent(FixtureSelectCell cell, int index, MysekaiEventDataBase dataBase)
    {
        // Generated implementations: 2, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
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

    B44:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B43;
        UnresolvedCall();
        if (x23 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B9:
        return;

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B43;
        if (w9 == 0) goto B47;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B25;

    B47:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B19:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;
        TailCall(Sekai.Mysekai.ContentList.FixtureContentList.AddListCell);

    B25:
        if ((w1 & (1UL << 31)) != 0) goto B9;
        if (x0 == 0) goto B43;
        // cmp w1, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B43;
        if (x9 == 0) goto B43;
        if (x8 == 0) goto B43;
        // cmp w9, w10
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        Mysekai.ContentList.FixtureContentList.CheckCategoryFilter(/* … */);
        if (w0 == 0) goto B9;
        Mysekai.ContentList.FixtureContentList.RefreshCellData(/* … */);
        UnresolvedCall();
        if (x2 == 0) goto B39;
        // cmp w8, #0
        if (ArmCondition.LE) goto B39;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B43;
        UI.FixtureSelectCell.Setup(/* … */);
        return;

    B39:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        UI.ListView.CreateViewItem(/* … */);
        Mysekai.ContentList.FixtureContentList.SetNothingMessage(/* … */);
        return;

    B43:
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
        CallIndirect(x9);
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
        TailCall(Sekai.Mysekai.ContentList.FixtureContentList.SetNothingMessage);

    B14:
        UnresolvedCall();
    }

    public override void UpdateCellDataList()
    {
        Mysekai.ContentList.FixtureContentList.CreateCellDataList(/* … */);
        if (x0 == 0) goto B4;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B4;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B4:
        UnresolvedCall();
    }

    private void UpdateFixtureFilteredData()
    {
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    public override void UpdateView()
    {
        Mysekai.ContentList.ContentListBase.UpdateView(/* … */);
        Mysekai.ContentList.FixtureContentList.InitListView(/* … */);
        Mysekai.ContentList.FixtureContentList.SetupMissionInfoForSideTab(/* … */);
        if (x0 == 0) goto B6;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B6;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = Mysekai.MysekaiFixtureFilteredData.IsFiltered;
        if (x20 == 0) goto B6;
        UIPartsFilterButton.set_Filter(/* … */);
        TailCall(Sekai.Mysekai.ContentList.FixtureContentList.SetupTagFilteredBalloon);

    B6:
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
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (x20 == 0) goto B11;
        if (ArmCondition.LT) goto B18;
        goto B7;

    B23:
        // cmp w27, w8
        if (ArmCondition.GE) goto B17;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B19;
        if (x0 == 0) goto B19;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B23;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        UnresolvedCall();
        goto B23;

    B11:
        if (ArmCondition.LT) goto B19;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B19;
        if (x0 == 0) goto B19;
        Mysekai.FixtureSiteLayoutedManager.GetCanvasPlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.GE) goto B26;
        // cmp w21, w8
        if (ArmCondition.LT) goto B25;

    B17:
        if (x20 == 0) goto B19;

    B18:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B19:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        UnresolvedCall();
    }

    private UIPartsFixtureThumbnail.FixtureThumbnailData[] UserFixtureArrayToFixtureThumbnailData(UserMysekaiFixture[] fixtureList)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B6;

    B19:
        UnresolvedCall();

    B5:
        // cmp w26, w8
        if (ArmCondition.GE) goto B16;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B18;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x23 == 0) goto B18;
        Mysekai.MysekaiMissionRequireData.IsMissionPutFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x20 != 0) goto B19;

    B18:
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B18;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);
    }

    public int get_SelectTabId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        return Result();
    }

}
