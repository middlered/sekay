// Sekai.Mysekai.ContentList.ContentListBase
namespace Sekai.Mysekai.ContentList;

class ContentListBase
{
    protected ContentListBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Dispose()
    {
        TailCall(Unresolved);
    }

    private List<ContentTabViewData> GenerateFixtureSubTabCellDataList(MasterMysekaiFixtureTabView[] fixtureTabViews, MasterMysekaiFixtureTabView fixtureTabParent, ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B33;
        if (x24 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B10;

    B9:
        // cmp w23, w8
        if (ArmCondition.GE) goto B34;

    B10:
        if (x24 == 0) goto B33;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B15;
        Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(/* … */);
        if (w0 == 0) goto B9;
        goto B16;

    B15:
        UnresolvedCall();
        Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(/* … */);
        if (w0 == 0) goto B9;

    B16:
        _ = ApiData.MasterMysekaiFixtureTabView.HasSubGenre;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.ContentTabViewData>(/* … */);
        if (x28 == 0) goto B33;
        UnresolvedCall();
        goto B9;

    B21:
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B24;

    B39:
        // cmp w25, w8
        if (ArmCondition.GE) goto B34;

    B24:
        if (x23 == 0) goto B33;
        // cmp w8, w9
        if (ArmCondition.NE) goto B39;
        if (w8 == 0) goto B29;
        Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(/* … */);
        if (w0 == 0) goto B39;
        goto B30;

    B29:
        UnresolvedCall();
        Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(/* … */);
        if (w0 == 0) goto B39;

    B30:
        _ = ApiData.MasterMysekaiFixtureTabView.HasSubGenre;
        if (w0 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        if (x0 == 0) goto B39;

    B33:
        UnresolvedCall();

    B34:
        return Result();
    }

    private List<ContentTabViewData> GenerateFixtureTabCellDataList(ContentListType contentListType)
    {
        // Generated implementations: 3, 268 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMysekaiFixtureTabViews(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B13;

    B30:
        UnresolvedCall();

    B12:
        // cmp x28, x8
        if (ArmCondition.GE) goto B27;

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x28, x8
        if (ArmCondition.HS) goto B28;
        if (x23 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B33;
        Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(/* … */);
        if (w0 == 0) goto B12;
        goto B21;

    B33:
        UnresolvedCall();
        Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(/* … */);
        if (w0 == 0) goto B12;

    B21:
        Mysekai.ContentList.ContentListBase.GenerateFixtureSubTabCellDataList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        if (x0 == 0) goto B35;
        if (x23 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.ContentTabViewData>(/* … */);
        if (x20 != 0) goto B30;

    B35:
        UnresolvedCall();

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    private List<ContentTabViewData> GenerateItemTabCellDataList()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiItemTabs(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B18;

    B10:
        // cmp x23, x9
        if (ArmCondition.GE) goto B21;
        UnresolvedCall();
        if (x8 != 0) goto B10;
        goto B18;

    B13:
        if (x8 == 0) goto B18;
        // cmp w8, #0
        if (ArmCondition.GT) goto B18;

    B21:
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B18;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B20;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private List<ContentTabViewData> GenerateMaterialTabCellDataList()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMysekaiMaterialTabs(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (x19 == 0) goto B18;
        if (ArmCondition.LT) goto B10;

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B11;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B15;
        goto B10;

    B18:
        if (ArmCondition.GE) goto B19;

    B10:
        return Result();

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        if (x19 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    protected List<ContentTabViewData> GenerateTabCellDataList(ContentListType contentListType)
    {
        // cmp w1, #7
        if (ArmCondition.LE) goto B21;
        // cmp w1, #0x16
        if (ArmCondition.HI) goto B15;
        // tst w8, w9
        if (ArmCondition.NE) goto B2;
        // tst w8, #0x3c00
        if (ArmCondition.NE) goto B2;
        // cmp w1, #0xf
        if (ArmCondition.EQ) goto B2;

    B15:
        // cmp w1, #8
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #9
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.Mysekai.ContentList.ContentListBase.GenerateToolTabCellDataList);

    B21:
        // cmp w1, #5
        if (ArmCondition.HS) goto B10;

    B2:
        TailCall(Sekai.Mysekai.ContentList.ContentListBase.GenerateFixtureTabCellDataList);

    B10:
        // cmp w1, #6
        if (ArmCondition.EQ) goto B2;
        // cmp w1, #7
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.Mysekai.ContentList.ContentListBase.GenerateMaterialTabCellDataList);

    B3:
        return Result();

    B4:
        TailCall(Sekai.Mysekai.ContentList.ContentListBase.GenerateItemTabCellDataList);
    }

    private List<ContentTabViewData> GenerateToolTabCellDataList()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMysekaiToolTabs(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (x19 == 0) goto B18;
        if (ArmCondition.LT) goto B10;

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B11;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B15;
        goto B10;

    B18:
        if (ArmCondition.GE) goto B19;

    B10:
        return Result();

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        if (x19 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public virtual float GetCellWidth()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public virtual float GetHorizontalSpacing()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public virtual void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B6;
        if (x20 == 0) goto B7;

    B4:
        // cmp x9, x8
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;

    B5:
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B7:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B5;

    B8:
        UnresolvedCall();
    }

    public virtual void OnClickCell(object obj, int index)
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public virtual void OnExcuteAllCell(Action<ListViewItem, int> onExcuteAllCell, bool isSetFirstIndex = true)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
    }

    public virtual void OnExcutePickCell(int index, Action<ListViewItem, int> onExcutePickCell)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcutePickCell);

    B5:
        UnresolvedCall();
    }

    public virtual void ReCreateViewItem(int columCount)
    {
        if (x0 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B8:
        UnresolvedCall();
    }

    public virtual void ResetContentPositionOnUnScrollable()
    {
        return;
    }

    public void SetOnCreateCell(Action<int> onCreateCellCallback)
    {
        TailCall(Unresolved);
    }

    public virtual void SetOnSearch(Action onSearch)
    {
        return;
    }

    public virtual void SetOnSortDropDown(Action sortDropDown)
    {
        return;
    }

    public virtual void SetOnSortOrder(Action sortOrder)
    {
        return;
    }

    public void SetSelectedObjectAndIndex(object obj, int index)
    {
        UnresolvedCall();
        return;
    }

    public virtual void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public virtual void UpdateView()
    {
        return;
    }

    public ListView get_ListView()
    {
        return Result();
    }

    public int get_SelectedIndex()
    {
        return Result();
    }

    public object get_SelectedObject()
    {
        return Result();
    }

    private void set_SelectedIndex(int value)
    {
        return;
    }

    private void set_SelectedObject(object value)
    {
        TailCall(Unresolved);
    }

}
