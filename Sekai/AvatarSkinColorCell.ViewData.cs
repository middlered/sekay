// Sekai.AvatarSkinColorCell.ViewData
namespace Sekai;

class AvatarSkinColorCell.ViewData
{
    public ViewData(UserAvatarSkinColor user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterAvatarSkinColor(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public int get_AvatarSkinColorId()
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

    public MasterAvatarSkinColor get_MasterAvatarSkinColor()
    {
        return Result();
    }

    public UserAvatarSkinColor get_UserAvatarSkinColor()
    {
        return Result();
    }

    public void set_AvatarSkinColorId(int value)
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

    public void set_MasterAvatarSkinColor(MasterAvatarSkinColor value)
    {
        TailCall(Unresolved);
    }

    public void set_UserAvatarSkinColor(UserAvatarSkinColor value)
    {
        TailCall(Unresolved);
    }

}
