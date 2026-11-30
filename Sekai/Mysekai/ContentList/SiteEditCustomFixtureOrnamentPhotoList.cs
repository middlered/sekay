// Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentPhotoList
namespace Sekai.Mysekai.ContentList;

class SiteEditCustomFixtureOrnamentPhotoList
{
    public SiteEditCustomFixtureOrnamentPhotoList()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.EventDispatcher.Remove(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        TailCall(System.Array.Clear);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(UserMysekaiPhoto sort)
    {
        if (x1 == 0) goto B2;
        return Result();

    B2:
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

    public void Initialize(Action<UserMysekaiPhoto, int> onSelectCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.EventDispatcher.Register(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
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

    public override void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        if ((w19 & (1UL << 31)) != 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        // cmp w8, w19
        if (ArmCondition.LE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPhotoList.SetupCell(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void OnSelectPhoto(UserMysekaiPhoto userMysekaiPhoto, int index)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void SetupCell(UIPartsPhotoThumbnailListViewItem cell, UserMysekaiPhoto userMysekaiPhoto)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        if (x21 == 0) goto B6;
        Mysekai.MysekaiPhotoUtility.CreatePhotoThumbnailViewData(/* … */);
        TailCall(Sekai.Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem.Setup);

    B6:
        UnresolvedCall();
    }

    private UserMysekaiPhoto[] SortCellDataList(UserMysekaiPhoto[] sortList, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w20 == 0) goto B4;
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private void UpdateCellDataEvent(MysekaiEventDataBase dataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentPhotoList.UpdateViewIfNeeded);
    }

    private void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        // Generated implementations: 1, 104 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentPhotoList.SortCellDataList(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B14;
        System.Array.Clear(/* … */);
        goto B14;

    B13:

    B14:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B21;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.SetNothingMessage);

    B21:
        UnresolvedCall();
    }

    public override void UpdateView()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailCall(Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentPhotoList.UpdateCellDataList);

    B3:
        UnresolvedCall();
    }

    private void UpdateViewIfNeeded(UpdateCustomPhotoSiteLayoutedCountEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B14;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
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
        if (x8 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        goto B16;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B26;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.FixtureSiteLayoutedManager.IsPlaceableCustomPhoto(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B22;
        if ((w0 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if (w0 == 0) goto B24;

    B23:
        CallIndirect(x9);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B33;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
