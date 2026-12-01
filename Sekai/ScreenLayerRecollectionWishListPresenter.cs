// Sekai.ScreenLayerRecollectionWishListPresenter
namespace Sekai;

class ScreenLayerRecollectionWishListPresenter
{
    public ScreenLayerRecollectionWishListPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerRecollectionWishListModel>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        return;
    }

    private void OnChangeSelectingListViewData(RecollectionGachaWishListViewData data)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.RecollectionGachaWishList.UpdateSelecting);

    B5:
        UnresolvedCall();
    }

    private void OnClickConfirmButton()
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.RecollectionSelectConfirmDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        // Generated implementations: 1, 40 bytes total.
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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        RecollectionSelectCardFilterDialog.SettingData.Copy(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Sekai.RecollectionSelectCardFilterDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OnClickFilterDialogOk(RecollectionSelectCardFilterDialog.SettingData settingData)
    {
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x20 == 0) goto B10;
        ScreenLayerRecollectionWishListModel.GetFilteredSelectableDetailList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = RecollectionSelectCardFilterDialog.SettingData.IsFiltered;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsFilterButton.set_Filter(/* … */);
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.RecollectionGachaWishList.UpdateListView);

    B10:
        UnresolvedCall();
    }

    private void OnClickListItem(RecollectionGachaWishListViewData cellData)
    {
        if (x0 == 0) goto B8;
        ScreenLayerRecollectionWishListModel.ChangeSelectingWishDetail(/* … */);
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B5;
        if (x10 != 0) goto B6;
        goto B8;

    B5:
        if (x10 == 0) goto B8;

    B6:
        if (x0 == 0) goto B8;
        // cmp x9, #0
        // ccmp x11, x8, #4, ne
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private void OnLongPressListItem(RecollectionGachaWishListViewData cellData)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        GachaMemberDetailDialog.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B9:
        UnresolvedCall();
    }

    public void OnWillExit(Action onOk, Action onCanceled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B5;
        // cmp x9, #0
        // ccmp x8, #0, #0, ne
        if (ArmCondition.EQ) goto B7;

    B5:
        if (x20 == 0) goto B11;
        TailJumpIndirect(x2);

    B7:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        TailCall(Sekai.ScreenManager.Show2ButtonDialog<object>);

    B11:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerRecollectionWishListView view, int gachaId, Action onBackScreen)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        ScreenLayerRecollectionWishListModel.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.ScreenLayerRecollectionWishListView.Setup);

    B5:
        UnresolvedCall();
    }

}
