// Sekai.Mysekai.ContentList.SiteEditContentList
namespace Sekai.Mysekai.ContentList;

class SiteEditContentList
{
    public SiteEditContentList()
    {
        TailCall(Sekai.Mysekai.ContentList.ContentListBase..ctor);
    }

    private int CalcColumnCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        // cmp x8, x1
        if (ArmCondition.NE) goto B20;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectOffset.right;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        // fcmp s1, s8
        if (ArmCondition.HI) goto B18;

    B17:
        // fcmp s1, s8
        if (ArmCondition.LS) goto B17;

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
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

    public override void Dispose()
    {
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.ContentList.ContentListBase.Dispose);

    B7:
        UnresolvedCall();
    }

    public override float GetCellWidth()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public override float GetHorizontalSpacing()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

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

    private void HideContentListAll()
    {
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public override void Initialize()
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
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.SiteEditFixtureContentListView.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentCollectionList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPenlightList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPhotoList.Initialize(/* … */);
        Mysekai.ContentList.SiteEditContentList.InitializeTab(/* … */);
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private void InitializeTab()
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
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        Mysekai.ContentList.SiteEditContentList.SetupMissionInfoForSideTab(/* … */);
        Mysekai.ContentList.SiteEditContentList.SetupGenreTabLocked(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B7;
        UI.UIPartsLeftTabListController.SetDisplayingSubTab(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B4:
        UnresolvedCall();
    }

    public override void OnExcuteAllCell(Action<ListViewItem, int> onExcuteAllCell, bool isSetFirstIndex = true)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B3:
        UnresolvedCall();
    }

    public override void OnExcutePickCell(int index, Action<ListViewItem, int> onExcuteCell)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.ListView.OnExcutePickCell);

    B3:
        UnresolvedCall();
    }

    private void OnSelectCustomFixtureOrnament(object ornamentData, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #3
        if (ArmCondition.NE) goto B8;

    B5:
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<Mysekai.CustomFixtureOrnamentData>(/* … */);
        TailJumpIndirect(x4);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectFixture(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData, int index)
    {
        // Generated implementations: 2, 324 bytes total.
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
        if (x22 == 0) goto B22;
        CallIndirect(x9);
        if (x20 == 0) goto B22;
        if (x21 == 0) goto B22;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        UI.ListView.OnExcuteAllCell(/* … */);

    B9:
        if (w8 == 0) goto B16;
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B17;

    B11:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B18;
        if (x20 == 0) goto B19;

    B14:
        if (x19 == 0) goto B22;

    B15:
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B16:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 != 0) goto B11;

    B17:
        return;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B15;

    B22:
        UnresolvedCall();
    }

    private void OnSelectGenre(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B18;

    B6:
        UI.ListView.SetContentPosition(/* … */);
        if (x20 == 0) goto B12;
        // cmp w10, w8
        if (ArmCondition.LO) goto B11;
        // cmp x10, x1
        if (ArmCondition.NE) goto B11;
        // cmp w11, w8
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B13;

    B11:
        UnresolvedCall();

    B12:

    B13:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        if (w8 == 0) goto B17;
        if (x0 == 0) goto B18;
        UI.UIPartsLeftTabListController.SetExpansionOpenDelay(/* … */);

    B17:
        return;

    B18:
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

    private void OnUpdateFixtureCount(MysekaiEventDataBase data)
    {
        Mysekai.ContentList.SiteEditContentList.SetupMissionInfoForSideTab(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsLeftTabListController.RefreshAllItem);

    B2:
        UnresolvedCall();
    }

    public override void ReCreateViewItem(int columCount)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, w1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    public override void ResetContentPositionOnUnScrollable()
    {
        Mysekai.ContentList.ContentListBase.ResetContentPositionOnUnScrollable(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UI.CustomScrollRect.Scrollable;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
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

    public void SetOnCreateCell(Action<int> onCreateCell)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public override void SetOnSearch(Action onSearch)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsFilterButton.SetCallback);

    B3:
        UnresolvedCall();
    }

    public void SetOnTryShowSelector(Func<bool> onSelectTab)
    {
        TailCall(Unresolved);
    }

    private void SetupGenreTabLocked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B15:
        Mysekai.ContentList.SiteEditContentList.SetupSubGenreTabLocked(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B15;
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupMissionInfoForSideTab()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 != 0) goto B6;
        goto B7;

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
        if (w8 == 0) goto B7;

    B6:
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
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B67;
        if (x0 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B71;
        Mysekai.MysekaiMissionRequireData.IsMissionPutMainGenre(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x0 == 0) goto B72;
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
        if (x26 == 0) goto B73;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B35;

    B33:

    B34:
        // cmp x25, x8
        if (ArmCondition.GE) goto B10;

    B35:
        if (x22 == 0) goto B40;
        // cmp w10, w9
        if (ArmCondition.LO) goto B57;
        // cmp x8, x1
        if (ArmCondition.NE) goto B57;
        if (w8 != 0) goto B41;
        goto B33;

    B40:
        if (w8 == 0) goto B65;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B60;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B62;
        Mysekai.MysekaiMissionRequireData.IsMissionPutSubGenre(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B63;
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
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B53;
        UnresolvedCall();

    B117:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSubGenreTabLocked(UIPartsLeftTabListCellBase.ViewData subTabCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #7
        if (ArmCondition.NE) goto B13;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B17;

    B11:
        if (w8 == 0) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B14;

    B13:
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        WordingManager.Get(/* … */);
        TailCall(Unresolved);

    B18:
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

    protected override void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        return;
    }

    public override void UpdateCellDataList()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public override void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.SiteEditContentList.SetupMissionInfoForSideTab(/* … */);
        Mysekai.ContentList.ContentListBase.UpdateView(/* … */);
        Mysekai.ContentList.SiteEditContentList.HideContentListAll(/* … */);
        if (x1 == 0) goto B42;
        if (w8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        if (x0 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B13:
        if (x0 != 0) goto B25;
        goto B42;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.HI) goto B23;
        TailJumpIndirect(x10);
        if (x1 == 0) goto B42;
        goto B26;

    B23:
        if (x0 == 0) goto B42;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.ContentList.SiteEditContentList.CalcColumnCount(/* … */);
        if (x20 == 0) goto B42;
        if (x8 == 0) goto B42;
        // cmp w9, w0
        if (ArmCondition.EQ) goto B32;

    B32:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        return;
        if (x1 == 0) goto B42;
        goto B26;
        if (x1 == 0) goto B42;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B42:
        UnresolvedCall();
    }

    public SiteEditContentListViewBase get_SelectedContentListView()
    {
        return Result();
    }

}
