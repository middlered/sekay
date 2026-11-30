// Sekai.AvatarSkinCell.AccessoryViewData
namespace Sekai;

class AvatarSkinCell.AccessoryViewData
{
    private AccessoryViewData()
    {
        TailCall(System.Object..ctor);
    }

    public AccessoryViewData(UserAvatarAccessory user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static AvatarSkinCell.AccessoryViewData CreateUnset(bool isSettingUp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public override string GetName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, #0
        return Result();
    }

    public override int GetResourceId()
    {
        return Result();
    }

    public override string GetResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public int get_AccessoryId()
    {
        return Result();
    }

    public MasterAvatarAccessory get_MasterAvatarAccessory()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public void set_AccessoryId(int value)
    {
        return;
    }

    public void set_MasterAvatarAccessory(MasterAvatarAccessory value)
    {
        TailCall(Unresolved);
    }

    public void set_Seq(int value)
    {
        return;
    }

}
