// Sekai.GachaColorfulWishListSelectCell
namespace Sekai;

class GachaColorfulWishListSelectCell
{
    public GachaColorfulWishListSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.GachaSelectCellThumbnail.Clear);

    B2:
        UnresolvedCall();
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void OnLongPressCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(MasterGachaDetail gachaDetail, GachaDetailWishType flameType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B12;
        GachaSelectCellThumbnail.Setup(/* … */);

    B5:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.GachaSelectCellThumbnail.SetTypeBoard);

    B12:
        UnresolvedCall();
    }

    public GachaDetailWishType get_FlameType()
    {
        return Result();
    }

    public bool get_IsLocked()
    {
        // cmp w8, #4
        return Result();
    }

    public bool get_IsSelected()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterGachaDetail get_MasterGachaDetail()
    {
        return Result();
    }

    public Action<GachaColorfulWishListSelectCell> get_OnClick()
    {
        return Result();
    }

    public Action<GachaColorfulWishListSelectCell> get_OnLongPress()
    {
        return Result();
    }

    private void set_FlameType(GachaDetailWishType value)
    {
        return;
    }

    public void set_OnClick(Action<GachaColorfulWishListSelectCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLongPress(Action<GachaColorfulWishListSelectCell> value)
    {
        TailCall(Unresolved);
    }

}
