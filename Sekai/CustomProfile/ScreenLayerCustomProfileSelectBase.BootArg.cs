// Sekai.CustomProfile.ScreenLayerCustomProfileSelectBase.BootArg
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileSelectBase.BootArg
{
    public BootArg(Dictionary<ResourceType, List<UserCustomProfileResource>> userResourcesTable, int profileId, int cardId, List<ProfileContentViewBase> contents, bool resetScroll)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x24 == 0) goto B5;

    B2:
        if (x21 == 0) goto B6;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x24 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        return Result();
    }

    public List<ProfileContentViewBase> get_Contents()
    {
        return Result();
    }

    public int get_ProfileId()
    {
        return Result();
    }

    public bool get_ResetScroll()
    {
        return Result();
    }

    public Dictionary<ResourceType, List<UserCustomProfileResource>> get_UserResourcesTable()
    {
        return Result();
    }

}
