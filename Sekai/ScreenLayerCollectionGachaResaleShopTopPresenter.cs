// Sekai.ScreenLayerCollectionGachaResaleShopTopPresenter
namespace Sekai;

class ScreenLayerCollectionGachaResaleShopTopPresenter
{
    public ScreenLayerCollectionGachaResaleShopTopPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        return;
    }

    private void MoveResaleGachaShop(int collectionGachaShopId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        UnresolvedCall();
    }

    private void OnClickFilter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortFilterSettingData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.CollectionGachaResaleShopFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OnClickResaleGachaCell(CollectionGachaResaleShopTopListCell.ViewData viewData)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (w8 == 0) goto B6;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B21:
        if (x8 == 0) goto B17;
        TailCall(Sekai.ScreenLayerCollectionGachaResaleShopTopPresenter.MoveResaleGachaShop);

    B6:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B11:
        if (x19 == 0) goto B17;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B17:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (x21 == 0) goto B29;
        UnresolvedCall();
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (w9 == 0) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        goto B11;

    B21:
        if (x22 == 0) goto B29;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B32;

    B27:

    B32:
        CallIndirect(x8);
        UnresolvedCall();
        CollectionGachaResaleShopTopListCell.UpdateView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B29:
        UnresolvedCall();
    }

    private void OnFilterOK(CollectionGachaResaleShopSortFilterConfig newFilter)
    {
        if (x0 == 0) goto B10;
        ScreenLayerCollectionGachaResaleShopTopModel.SetSortFilterSettingData(/* … */);
        if (x0 == 0) goto B10;
        ScreenLayerCollectionGachaResaleShopTopModel.DoSortFilter(/* … */);
        if (x0 == 0) goto B10;
        ScreenLayerCollectionGachaResaleShopTopView.UpdateListView(/* … */);
        if (x0 == 0) goto B10;
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortFilterSettingData(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B34;
        if (x0 != 0) goto B37;
        goto B10;

    B34:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0
        if (x0 == 0) goto B10;

    B37:
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortOrderBy(/* … */);
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsFilterButton.set_Filter(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsSortOrder.SetSortOrder);

    B10:
        UnresolvedCall();
    }

    private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B15;
        ScreenLayerCollectionGachaResaleShopTopModel.UpdateCurrentTabData(/* … */);
        if (x0 == 0) goto B15;
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortFilterSettingData(/* … */);
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B36;
        if (x0 != 0) goto B39;
        goto B15;

    B36:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0
        if (x0 == 0) goto B15;

    B39:
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortOrderBy(/* … */);
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B15;
        UIPartsFilterButton.set_Filter(/* … */);
        if (x0 == 0) goto B15;
        UIPartsSortOrder.SetSortOrder(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenLayerCollectionGachaResaleShopTopView.UpdateListView);

    B15:
        UnresolvedCall();
    }

    private void OnSortOrderBy(SortOrderBy sortOrder)
    {
        if (x0 == 0) goto B4;
        ScreenLayerCollectionGachaResaleShopTopModel.SetSortOrderBy(/* … */);
        if (x0 == 0) goto B4;
        ScreenLayerCollectionGachaResaleShopTopModel.DoSortFilter(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScreenLayerCollectionGachaResaleShopTopView.UpdateListView);

    B4:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerCollectionGachaResaleShopTopView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerCollectionGachaResaleShopTopModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.ScreenLayerCollectionGachaResaleShopTopView.Setup);

    B4:
        UnresolvedCall();
    }

}
