// Sekai.ScreenLayerRecollectionWishListView
namespace Sekai;

class ScreenLayerRecollectionWishListView
{
    public ScreenLayerRecollectionWishListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetEnabledConfirmButton(bool enableConfirm)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerRecollectionWishListModel model, Action<RecollectionGachaWishListViewData> onClickListItem, Action<RecollectionGachaWishListViewData> onLongPressListItem, Action onClickConfirmButton, Action onClickFilterButton)
    {
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B9;
        RecollectionGachaWishList.Initialize(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B9;
        UIPartsFilterButton.Setup(/* … */);
        if (x0 == 0) goto B9;
        _ = RecollectionSelectCardFilterDialog.SettingData.IsFiltered;
        if (x0 == 0) goto B9;
        UIPartsFilterButton.set_Filter(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B9;

    B7:
        // cmp x8, #0
        // ccmp x9, x8, #4, ne
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        if (x0 != 0) goto B7;

    B9:
        UnresolvedCall();
    }

    public void UpdateFiltered(bool isFiltered)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B2:
        UnresolvedCall();
    }

    public void UpdateListView(IEnumerable<RecollectionGachaWishListViewData> cards)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RecollectionGachaWishList.UpdateListView);

    B2:
        UnresolvedCall();
    }

    public void UpdateSelecting(int detailId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RecollectionGachaWishList.UpdateSelecting);

    B2:
        UnresolvedCall();
    }

}
