// Sekai.Mysekai.ContentList.SiteEnvironmentContentList
namespace Sekai.Mysekai.ContentList;

class SiteEnvironmentContentList
{
    public SiteEnvironmentContentList()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.ContentList.ContentListBase..ctor);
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

    private List<UIPartsSiteEnvironmentThumbnail.ThumbnailData> CreateSiteEnvironmentThumbnailDataList()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x25 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData>(/* … */);
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B11;

    B14:
        if (w8 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B22:
        UnresolvedCall();
    }

    protected virtual List<UIPartsSiteEnvironmentThumbnail.ThumbnailData> GetFilteredCellDataList(UIPartsSiteEnvironmentThumbnail.ThumbnailData[] cellDatas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    public override void Hide()
    {
        Mysekai.ContentList.ContentListBase.Hide(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideSubTabList()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsLeftTabListController.HideSubTabList);

    B2:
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B8;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsLeftTabListController.SetDisplayingSubTab);

    B8:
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

    B2:
        Mysekai.ContentList.SiteEnvironmentContentList.CreateSiteEnvironmentThumbnailDataList(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B21;
        UI.ListView.SetContentPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B17;
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B21;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B17:
        if (x0 == 0) goto B21;
        UI.ListView.SetContentPosition(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (x20 == 0) goto B8;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public override void OnClickCell(object obj, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.OnClickCell(/* … */);
        if (x0 == 0) goto B15;
        UI.UIPartsLeftTabListController.HideSubTabList(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B10;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEnvironmentEventData>(/* … */);
        if (x22 == 0) goto B15;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x19 == 0) goto B14;
        // cmp w10, w9
        if (ArmCondition.LO) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;

    B14:
        Mysekai.ContentList.SiteEnvironmentContentList.SelectData(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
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
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B16;
        // cmp x10, x1
        if (ArmCondition.NE) goto B16;
        // cmp w11, w8
        if (ArmCondition.LO) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B15;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B11:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UI.SiteEnvironmentSelectCell.Setup(/* … */);
        Mysekai.ContentList.ContentListBase.OnCreateCell(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B25;

    B6:
        UI.ListView.SetContentPosition(/* … */);
        if (w8 == 0) goto B9;
        if (x8 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B10:
        CallIndirect(x9);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B25;
        UI.UIPartsLeftTabListController.SetExpansionOpenDelay(/* … */);

    B13:
        if (x20 == 0) goto B20;
        // cmp w10, w8
        if (ArmCondition.LO) goto B26;
        // cmp x10, x1
        if (ArmCondition.NE) goto B26;
        // cmp w11, w8
        if (ArmCondition.LO) goto B26;
        // cmp x8, x1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x0 != 0) goto B21;
        goto B25;

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B21:
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B25;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void OnSelectTab()
    {
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B5;
        UI.UIPartsLeftTabListController.SetExpansionOpenDelay(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void ResetBackupScrollPosition()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public override void ResetContentPositionOnUnScrollable()
    {
        Mysekai.ContentList.ContentListBase.ResetContentPositionOnUnScrollable(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UI.CustomScrollRect.Scrollable;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B8:
        UnresolvedCall();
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

    private void SelectData(SiteEnvironmentSelectCell cell, int nextIndex)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B12;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B10:
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Sekai.UI.SiteEnvironmentSelectCell.SetSelected);

    B12:
        UnresolvedCall();
    }

    public void SetOnTryShowSelector(Func<bool> onTrySelectTab)
    {
        TailCall(Unresolved);
    }

    private void SetSelectedCell()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.GetFirstItem);

    B2:
        UnresolvedCall();
    }

    public override void Show()
    {
        Mysekai.ContentList.ContentListBase.Show(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected virtual List<UIPartsSiteEnvironmentThumbnail.ThumbnailData> SortCellDataList(List<UIPartsSiteEnvironmentThumbnail.ThumbnailData> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 2, 176 bytes total.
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
        // cmp w21, #2
        if (ArmCondition.LO) goto B7;
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B7:
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        goto B20;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:

    B20:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B22;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B22:
        return Result();

    B23:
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

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B8:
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

    public override void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.UpdateView(/* … */);
        Mysekai.ContentList.SiteEnvironmentContentList.InitListView(/* … */);
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B8;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        Mysekai.ContentList.SiteEnvironmentContentList.InitListTab(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
