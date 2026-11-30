// Sekai.ExchangeShopExchangeCostParts.ViewData
namespace Sekai;

class ExchangeShopExchangeCostParts.ViewData
{
    private ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public ViewData(string iconAssetBundleName, string iconAssetAtlasName, string imageName, int quantity)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public static ExchangeShopExchangeCostParts.ViewData CreateFreeViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public string get_IconAssetAtlasName()
    {
        return Result();
    }

    public string get_IconAssetBundleName()
    {
        return Result();
    }

    public string get_ImageName()
    {
        return Result();
    }

    public bool get_IsAssetBundle()
    {
        return Result();
    }

    public bool get_IsFree()
    {
        return Result();
    }

    public bool get_IsSpriteAtlas()
    {
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

    private void set_IsFree(bool value)
    {
        return;
    }

    private void set_Quantity(int value)
    {
        return;
    }

}
