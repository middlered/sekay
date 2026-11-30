// Sekai.Mysekai.MysekaiNotEnoughWhiteBluePrintDialog
namespace Sekai.Mysekai;

class MysekaiNotEnoughWhiteBluePrintDialog
{
    public MysekaiNotEnoughWhiteBluePrintDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.IsAllowedToOpenCrystalShop(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsAllowedToOpenCrystalShop(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
