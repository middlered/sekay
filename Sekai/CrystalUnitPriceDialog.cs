// Sekai.CrystalUnitPriceDialog
namespace Sekai;

class CrystalUnitPriceDialog
{
    public CrystalUnitPriceDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 != 0) goto B9;
        goto B11;

    B8:
        if (x19 == 0) goto B11;

    B9:
        TailCall(Sekai.Menu.PurchaseInformation.CrystalUnitPriceContent.Setup);

    B10:
        if (x19 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

}
