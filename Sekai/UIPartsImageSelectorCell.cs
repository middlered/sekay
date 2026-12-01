// Sekai.UIPartsImageSelectorCell
namespace Sekai;

class UIPartsImageSelectorCell
{
    static UIPartsImageSelectorCell()
    {
        // Generated implementations: 1, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public UIPartsImageSelectorCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B3:
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>..ctor);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>..ctor);
    }

    protected override Color GetIconColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B6:
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    protected override Color GetTextColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B6:
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public override void Setup(UIPartsSelectorCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.UIPartsSelectorCellBase<object>.Setup(/* … */);
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
