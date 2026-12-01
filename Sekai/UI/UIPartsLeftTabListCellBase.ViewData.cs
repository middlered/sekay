// Sekai.UI.UIPartsLeftTabListCellBase.ViewData
namespace Sekai.UI;

class UIPartsLeftTabListCellBase.ViewData
{
    protected ViewData(UIPartsLeftTabListCellBase.ViewData[] subTabData, bool isSub = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected ViewData(int id, UIPartsLeftTabListCellBase.ViewData[] subTabData, bool isSub = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool ContainsSubData(UIPartsLeftTabListCellBase.ViewData subData)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
    }

    public void OnLocked()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnSelect()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public bool get_HasSubData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public bool get_Interactive()
    {
        return Result();
    }

    public bool get_IsDefault()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>);
    }

    public bool get_IsDisplayingSubTab()
    {
        return Result();
    }

    public bool get_IsLast()
    {
        return Result();
    }

    public bool get_IsLocked()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsShowBadge()
    {
        return Result();
    }

    public bool get_IsSub()
    {
        return Result();
    }

    public string get_LockBalloonText()
    {
        return Result();
    }

    public Action<UIPartsLeftTabListCellBase.ViewData> get_OnLockedEvent()
    {
        return Result();
    }

    public Action<UIPartsLeftTabListCellBase.ViewData> get_OnSelectEvent()
    {
        return Result();
    }

    public bool get_ShowsLockBalloon()
    {
        return Result();
    }

    public void set_Interactive(bool value)
    {
        return;
    }

    public void set_IsDisplayingSubTab(bool value)
    {
        return;
    }

    public void set_IsLast(bool value)
    {
        return;
    }

    public void set_IsLocked(bool value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_IsShowBadge(bool value)
    {
        return;
    }

    public void set_LockBalloonText(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLockedEvent(Action<UIPartsLeftTabListCellBase.ViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSelectEvent(Action<UIPartsLeftTabListCellBase.ViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_ShowsLockBalloon(bool value)
    {
        return;
    }

}
