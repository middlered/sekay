// Sekai.UnitLogoTabSubWindowDialog.TabCellData
namespace Sekai;

class UnitLogoTabSubWindowDialog.TabCellData
{
    public TabCellData(UnitType unitType, string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        TailCall(Unresolved);
    }

    public UIPartsLeftTabListUnitLogoCell.LogoViewData get_LogoViewData()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

}
