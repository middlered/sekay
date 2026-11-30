// Sekai.CostumeShopWearResultDialog
namespace Sekai;

class CostumeShopWearResultDialog
{
    public CostumeShopWearResultDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(CostumeShopColorCell.ViewData viewData, UnitType unitType)
    {
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = MasterGameCharacter.SupportUnitType;
        if (x20 == 0) goto B4;
        TailCall(Sekai.UIPartsCharacterIcon.Setup);

    B4:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = MasterGameCharacter.SupportUnitType;
        if (x20 == 0) goto B4;
        TailCall(Sekai.UIPartsCharacterIcon.Setup);

    B4:
        UnresolvedCall();
    }

}
