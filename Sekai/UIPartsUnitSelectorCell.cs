// Sekai.UIPartsUnitSelectorCell
namespace Sekai;

class UIPartsUnitSelectorCell
{
    public UIPartsUnitSelectorCell()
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

    public UnitType get_UnitType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
