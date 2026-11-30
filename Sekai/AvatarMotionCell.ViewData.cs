// Sekai.AvatarMotionCell.ViewData
namespace Sekai;

class AvatarMotionCell.ViewData
{
    private ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public ViewData(UserAvatarMotion user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public ViewData(UserAvatarMotionFavorite user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static AvatarMotionCell.ViewData CreateEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public int get_AvatarMotionId()
    {
        return Result();
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsSettingUp()
    {
        return Result();
    }

    public MasterAvatarMotion get_MasterAvatarMotion()
    {
        return Result();
    }

    public int get_SettingNum()
    {
        return Result();
    }

    public UserAvatarMotion get_UserAvatarMotion()
    {
        return Result();
    }

    public void set_AvatarMotionId(int value)
    {
        return;
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_IsSettingUp(bool value)
    {
        return;
    }

    public void set_MasterAvatarMotion(MasterAvatarMotion value)
    {
        TailCall(Unresolved);
    }

    public void set_SettingNum(int value)
    {
        return;
    }

    public void set_UserAvatarMotion(UserAvatarMotion value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
