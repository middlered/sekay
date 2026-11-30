// Sekai.CustomProfile.CustomProfileSubWindowData
namespace Sekai.CustomProfile;

class CustomProfileSubWindowData
{
    public CustomProfileSubWindowData(Dictionary<ResourceType, List<UserCustomProfileResource>> userResourcesTable, List<ProfileContentViewBase> contents, ScreenLayerCustomProfileCardEditor editor, ProfileContentViewBase editTarget)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public List<ProfileContentViewBase> get_Contents()
    {
        return Result();
    }

    public ProfileContentViewBase get_EditTarget()
    {
        return Result();
    }

    public ScreenLayerCustomProfileCardEditor get_Editor()
    {
        return Result();
    }

    public Dictionary<ResourceType, List<UserCustomProfileResource>> get_UserResourcesTable()
    {
        return Result();
    }

}
