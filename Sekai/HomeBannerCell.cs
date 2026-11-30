// Sekai.HomeBannerCell
namespace Sekai;

class HomeBannerCell
{
    public HomeBannerCell()
    {
        TailCall(Sekai.UI.PageChangerCell..ctor);
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(UserHomeBanner data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetHomeBannerName(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B7:
        UnresolvedCall();
    }

}
