// Sekai.Sandbox.AvatarChecker.DropdownFilter
namespace Sekai.Sandbox.AvatarChecker;

class DropdownFilter
{
    public DropdownFilter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnChangeDropDown(int id)
    {
        return;
    }

    private void OnEndEditFilter(string filterText)
    {
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        UnityEngine.UI.Dropdown.set_options(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.UI.Dropdown.set_value(/* … */);

    B4:
        TailCall(Sekai.Sandbox.AvatarChecker.DropdownFilter.SetFilter);

    B5:
        UnresolvedCall();
    }

    private void ResetFilter()
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Dropdown.set_options(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Dropdown.set_value);

    B3:
        UnresolvedCall();
    }

    private void SetFilter(string filter)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B10;
        goto B8;

    B6:
        if (x0 == 0) goto B10;

    B8:
        UnityEngine.UI.Dropdown.set_options(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.UI.Dropdown.set_value);

    B10:
        UnresolvedCall();
    }

    public void Setup(List<string> options)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x1 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.UI.Dropdown.set_options(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    private void Snap()
    {
        if (x0 == 0) goto B3;
        Sandbox.AvatarChecker.AvatarCheckerDropdown.SnapToOption(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Dropdown.RefreshShownValue);

    B3:
        UnresolvedCall();
    }

    public int get_DropDownId()
    {
        return Result();
    }

    public string get_DropDownText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    private void set_DropDownId(int value)
    {
        return;
    }

}
