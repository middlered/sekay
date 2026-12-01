// Sekai.CustomProfileFontSelectorSubWindow
namespace Sekai;

class CustomProfileFontSelectorSubWindow
{
    public CustomProfileFontSelectorSubWindow()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    private void OnClickFontCell(MasterFont selectedFont)
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    public void Setup(List<MasterFont> fontList, Action<MasterFont> onSelect, int selectedFontId)
    {
        // Generated implementations: 2, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        FixedSizeReuseScroller.Refresh(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
