// Sekai.CrystalShop.CrystalShopHeaderExtension
namespace Sekai.CrystalShop;

class CrystalShopHeaderExtension
{
    public CrystalShopHeaderExtension()
    {
        TailCall(Sekai.HeaderExtensionBase..ctor);
    }

    public void Setup()
    {
        TailJumpIndirect(x2);
    }

    private void UpdateCurrencyDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = ChargedCurrency.Total;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public override void UpdateInfo()
    {
        HeaderExtensionBase.UpdateInfo(/* … */);
        TailCall(Sekai.CrystalShop.CrystalShopHeaderExtension.UpdateCurrencyDetail);
    }

    public override HeaderCategory get_HeaderCategory()
    {
        return Result();
    }

}
