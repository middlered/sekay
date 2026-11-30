// Sekai.CrystalShop.ShopAgeConfirmDialog
namespace Sekai.CrystalShop;

class ShopAgeConfirmDialog
{
    public ShopAgeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Sekai.CrystalShop.ShopAgeContent.Setup);

    B4:
        UnresolvedCall();
    }

    public ShopAgeBaseConfirmDialog.SettingData get_Setting()
    {
        if (x0 == 0) goto B7;
        _ = CrystalShop.ShopAgeContent.Year;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = CrystalShop.ShopAgeContent.Month;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = CrystalShop.ShopAgeContent.Day;
        if (x20 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

}
