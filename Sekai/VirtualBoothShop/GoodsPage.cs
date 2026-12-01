// Sekai.VirtualBoothShop.GoodsPage
namespace Sekai.VirtualBoothShop;

class GoodsPage
{
    public GoodsPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 2, 764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B5:
        UnresolvedCall();
    }

    private void OnClickShopCell(VirtualShopItemCell cell, int dataIndex)
    {
        if (x9 == 0) goto B3;
        if (x1 == 0) goto B4;
        CallIndirect(x10);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Refresh(List<VirtualShopItemCell.ViewData> viewData, bool resetScroll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
        UnresolvedCall();
    }

    public Action<VirtualShopItemCell, VirtualShopItemCell.ViewData, int> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<VirtualShopItemCell, VirtualShopItemCell.ViewData, int> value)
    {
        TailCall(Unresolved);
    }

}
