// Sekai.ScreenLayerCollectionGachaResaleShopTopView
namespace Sekai;

class ScreenLayerCollectionGachaResaleShopTopView
{
    public ScreenLayerCollectionGachaResaleShopTopView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(ScreenLayerCollectionGachaResaleShopTopModel model, Action<UIPartsLeftTabListCellBase.ViewData> onSelectTab, Action<ListViewItem, int> onCreateCell, Action<SortOrderBy> onChangeSortOrderBy, Action onClickFilter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortOrderBy(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B25;
        UIPartsSortOrder.Setup(/* … */);
        ScreenLayerCollectionGachaResaleShopTopModel.GetSortFilterSettingData(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B48;
        if (x24 != 0) goto B51;
        goto B25;

    B48:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w8, #0
        if (x24 == 0) goto B25;

    B51:
        UIPartsFilterButton.Setup(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        ScreenLayerCollectionGachaResaleShopTopView.UpdateListView(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        TailCall(Sekai.UI.UIPartsLeftTabListController.Initialize);

    B11:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B13:
        if (w8 == 0) goto B23;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B25:
        UnresolvedCall();
    }

    public void UpdateListView(ScreenLayerCollectionGachaResaleShopTopModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B7:
        if (w8 == 0) goto B22;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        if (x20 == 0) goto B28;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B24;
        goto B28;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B22:
        UnresolvedCall();
        goto B8;

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B24:
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B28;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w20, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B28:
        UnresolvedCall();
    }

    public void UpdateSortAndFilterButton(bool isFilter, SortOrderBy sortOrderBy)
    {
        if (x0 == 0) goto B3;
        UIPartsFilterButton.set_Filter(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsSortOrder.SetSortOrder);

    B3:
        UnresolvedCall();
    }

}
