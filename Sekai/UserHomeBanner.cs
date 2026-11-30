// Sekai.UserHomeBanner
namespace Sekai;

class UserHomeBanner
{
    public UserHomeBanner()
    {
        TailCall(System.Object..ctor);
    }

    public HomeBannerType get_HomeBannerType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_IsValid()
    {
        _ = ClientConfig.Shop.OfficialStoreHomeBannerId;
        // cmp w19, w0
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.OfficialStoreLinkValidator.ShouldShowOfficialStoreLinkForHomeBanner);

    B2:
        return Result();
    }

    public TransitionDestinationType get_TransitionDestinationType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
