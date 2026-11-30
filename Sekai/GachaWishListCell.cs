// Sekai.GachaWishListCell
namespace Sekai;

class GachaWishListCell
{
    public GachaWishListCell()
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

    public void Setup(GachaWishListCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        GachaSelectCellThumbnail.Setup(/* … */);
        GachaWishListCell.set_IsSelected(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #0
        GachaSelectCellThumbnail.SetObtainedSymbol(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #0
        // ccmp w8, #0, #0, ne
        GachaSelectCellThumbnail.SetThumbnailCover(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public bool get_CanSelect()
    {
        return Result();
    }

    public bool get_IsObtained()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public MasterGachaDetail get_MasterGachaDetail()
    {
        return Result();
    }

    public Action<GachaWishListCell> get_OnClick()
    {
        return Result();
    }

    public Action<GachaWishListCell> get_OnLongPress()
    {
        return Result();
    }

    public void set_CanSelect(bool value)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #0
        TailCall(Sekai.GachaSelectCellThumbnail.SetThumbnailCover);

    B2:
        UnresolvedCall();
    }

    public void set_IsObtained(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.GachaSelectCellThumbnail.SetObtainedSymbol);

    B2:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B4;
        GachaSelectCellThumbnail.SetThumbnailCover(/* … */);
        if (x0 == 0) goto B4;
        GachaSelectCellThumbnail.SetSelectedSymbol(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.GachaSelectCellThumbnail.SetThumbnailCover);

    B4:
        UnresolvedCall();
    }

    public void set_OnClick(Action<GachaWishListCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLongPress(Action<GachaWishListCell> value)
    {
        TailCall(Unresolved);
    }

}
