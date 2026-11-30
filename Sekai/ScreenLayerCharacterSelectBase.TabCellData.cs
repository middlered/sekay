// Sekai.ScreenLayerCharacterSelectBase.TabCellData
namespace Sekai;

class ScreenLayerCharacterSelectBase.TabCellData
{
    public TabCellData(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.UIPartsLeftTabListUnitLogoCell.LogoViewData..ctor);
    }

}
