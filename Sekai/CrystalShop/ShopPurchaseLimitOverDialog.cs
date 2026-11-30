// Sekai.CrystalShop.ShopPurchaseLimitOverDialog
namespace Sekai.CrystalShop;

class ShopPurchaseLimitOverDialog
{
    public ShopPurchaseLimitOverDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(BillableLimitAgeType ageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.CrystalShop.ShopAgeDetailContent.Setup);

    B4:
        UnresolvedCall();
    }

}
