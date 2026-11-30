// Sekai.AvatarPenlightCell.ViewData
namespace Sekai;

class AvatarPenlightCell.ViewData
{
    public ViewData(UserPenlight user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterPenlight(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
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

    public MasterPenlight get_MasterPenlight()
    {
        return Result();
    }

    public int get_PenlightId()
    {
        return Result();
    }

    public UserPenlight get_UserPenlight()
    {
        return Result();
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

    public void set_MasterPenlight(MasterPenlight value)
    {
        TailCall(Unresolved);
    }

    public void set_PenlightId(int value)
    {
        return;
    }

    public void set_UserPenlight(UserPenlight value)
    {
        TailCall(Unresolved);
    }

}
