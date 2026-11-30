// Sekai.ScreenLayerPlayerProfile.BootArgs
namespace Sekai;

class ScreenLayerPlayerProfile.BootArgs
{
    public BootArgs()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B7;

    B2:
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.BootArgs>(/* … */);
        goto B9;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (w0 != 0) goto B3;

    B8:

    B9:
        UnresolvedCall();
        return Result();
    }

    public BootArgs(bool useCustomProfile, int customProfileId, ScreenLayerCustomProfileViewer.BootArgs viewerArgs, bool wantUpdateSettingOnStackData, bool wantUpdateContentOnStackDataIfCustomProfile)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public int get_CustomProfileId()
    {
        return Result();
    }

    public UserProfileView.Page get_SelectPage()
    {
        return Result();
    }

    public bool get_UseCustomProfile()
    {
        return Result();
    }

    public ScreenLayerCustomProfileViewer.BootArgs get_ViewerArgs()
    {
        return Result();
    }

    public bool get_WantUpdateContentOnStackDataIfCustomProfile()
    {
        return Result();
    }

    public bool get_WantUpdateOnStackData()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    public bool get_WantUpdateSettingOnStackData()
    {
        return Result();
    }

    public void set_SelectPage(UserProfileView.Page value)
    {
        return;
    }

}
