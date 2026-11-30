// Sekai.RecollectionGachaWishListCell
namespace Sekai;

class RecollectionGachaWishListCell
{
    public RecollectionGachaWishListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnLongPressCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void SetObtainedLabel(bool active)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetSelectedLabel(bool active)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetSelecting(bool active)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B3:
        UnresolvedCall();
    }

    public void SetThumbnailCover(bool active)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(RecollectionGachaWishListViewData data, int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        RecollectionGachaSelectCellThumbnail.Setup(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UIPartsCardThumbnail.set_IsCheck(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    public int get_DataIndex()
    {
        return Result();
    }

    public Action<RecollectionGachaWishListCell> get_OnClick()
    {
        return Result();
    }

    public Action<RecollectionGachaWishListCell> get_OnLongPress()
    {
        return Result();
    }

    public void set_OnClick(Action<RecollectionGachaWishListCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLongPress(Action<RecollectionGachaWishListCell> value)
    {
        TailCall(Unresolved);
    }

}
