// Sekai.CustomProfileColorPickerSubWindow
namespace Sekai;

class CustomProfileColorPickerSubWindow
{
    public CustomProfileColorPickerSubWindow()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        CallIndirect(x9);
        return;
    }

    private void OnClickColorCell(Color selectedColor)
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        CallIndirect(x9);
        return;
    }

    public void Setup(Color[] colorList, Action<Color> onSelect, string title, Color selectedColor)
    {
        // Generated implementations: 2, 484 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        FixedSizeReuseScroller.Refresh(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B14;
        TailCall(Sekai.FixedSizeReuseScroller.set_NormalzeScrollPosition);

    B14:
        UnresolvedCall();
    }

}
