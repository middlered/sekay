// Sekai.Mysekai.SecretShopHeaderView
namespace Sekai.Mysekai;

class SecretShopHeaderView
{
    public SecretShopHeaderView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if (x20 == 0) goto B8;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B8:
        UnresolvedCall();
    }

}
