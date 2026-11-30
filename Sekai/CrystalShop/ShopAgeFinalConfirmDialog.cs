// Sekai.CrystalShop.ShopAgeFinalConfirmDialog
namespace Sekai.CrystalShop;

class ShopAgeFinalConfirmDialog
{
    public ShopAgeFinalConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(int year, int month, int day, BillableLimitAgeType ageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CrystalShop.ShopAgeDetailContent.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public ShopAgeBaseConfirmDialog.SettingData get_Setting()
    {
        return Result();
    }

}
