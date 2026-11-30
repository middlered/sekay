// Sekai.GachaWishListSelectCell
namespace Sekai;

class GachaWishListSelectCell
{
    public GachaWishListSelectCell()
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

    public void Setup(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B11;
        GachaSelectCellThumbnail.Setup(/* … */);

    B5:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public MasterGachaDetail get_MasterGachaDetail()
    {
        return Result();
    }

    public Action<GachaWishListSelectCell> get_OnClick()
    {
        return Result();
    }

    public Action<GachaWishListSelectCell> get_OnLongPress()
    {
        return Result();
    }

    public void set_OnClick(Action<GachaWishListSelectCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLongPress(Action<GachaWishListSelectCell> value)
    {
        TailCall(Unresolved);
    }

}
