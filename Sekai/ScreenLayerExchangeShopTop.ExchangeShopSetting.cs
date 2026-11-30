// Sekai.ScreenLayerExchangeShopTop.ExchangeShopSetting
namespace Sekai;

class ScreenLayerExchangeShopTop.ExchangeShopSetting
{
    public ExchangeShopSetting()
    {
        TailCall(System.Object..ctor);
    }

    public void Setup(Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

}
