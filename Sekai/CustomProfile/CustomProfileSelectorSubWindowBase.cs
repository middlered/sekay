// Sekai.CustomProfile.CustomProfileSelectorSubWindowBase
namespace Sekai.CustomProfile;

class CustomProfileSelectorSubWindowBase
{
    protected CustomProfileSelectorSubWindowBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected void ClearTabScrollPositionCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    protected override void CloseProcess()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    protected void RestoreTabScrollPosition(int tabKey, FixedSizeReuseScroller scroller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x19 == 0) goto B7;
        FixedSizeReuseScroller.SetScrollPosition(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected void SaveTabScrollPosition(int tabKey, FixedSizeReuseScroller scroller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        FixedSizeReuseScroller.GetScrollPosition(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public Action<SelectContentInfo> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<SelectContentInfo> value)
    {
        TailCall(Unresolved);
    }

}
