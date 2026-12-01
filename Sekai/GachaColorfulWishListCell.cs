// Sekai.GachaColorfulWishListCell
namespace Sekai;

class GachaColorfulWishListCell
{
    public GachaColorfulWishListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void DisableButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void DisableThumbnailButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.GachaSelectCellThumbnail.DisableThumbnailButton);

    B2:
        UnresolvedCall();
    }

    public void EnableButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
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

    public void Setup(GachaColorfulWishListViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        GachaSelectCellThumbnail.Setup(/* … */);
        if (x0 == 0) goto B24;
        GachaSelectCellThumbnail.SetTypeBoard(/* … */);
        // cmp w9, #4
        if (ArmCondition.NE) goto B7;
        goto B8;

    B7:
        // cmp w9, #0

    B8:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B24;
        // cmp w10, w9
        if (ArmCondition.LO) goto B25;
        // cmp x8, x1
        if (ArmCondition.NE) goto B25;
        UIPartsCardThumbnail.set_IsCheck(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B24;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        TailCall(Unresolved);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public bool get_CanSelect()
    {
        return Result();
    }

    public GachaDetailWishType get_FlameType()
    {
        return Result();
    }

    public MasterGachaDetail get_GachaDetail()
    {
        return Result();
    }

    public bool get_IsLocked()
    {
        // cmp w8, #4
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

    public Action<GachaColorfulWishListCell> get_OnClick()
    {
        return Result();
    }

    public Action<GachaColorfulWishListCell> get_OnLongPress()
    {
        return Result();
    }

    public void set_CanSelect(bool value)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w9, #4
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void set_FlameType(GachaDetailWishType value)
    {
        return;
    }

    public void set_IsObtained(bool value)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B7:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void set_OnClick(Action<GachaColorfulWishListCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLongPress(Action<GachaColorfulWishListCell> value)
    {
        TailCall(Unresolved);
    }

}
