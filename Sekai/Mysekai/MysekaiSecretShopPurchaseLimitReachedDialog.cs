// Sekai.Mysekai.MysekaiSecretShopPurchaseLimitReachedDialog
namespace Sekai.Mysekai;

class MysekaiSecretShopPurchaseLimitReachedDialog
{
    public MysekaiSecretShopPurchaseLimitReachedDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.UI.Image.set_type);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
