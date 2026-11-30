// Sekai.AvatarSkinCell.CoordinateViewData
namespace Sekai;

class AvatarSkinCell.CoordinateViewData
{
    private CoordinateViewData()
    {
        TailCall(System.Object..ctor);
    }

    public CoordinateViewData(UserAvatarCoordinate user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static AvatarSkinCell.CoordinateViewData CreateUnset(bool isSettingUp)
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

    public int get_CoordinateId()
    {
        return Result();
    }

    public MasterAvatarCoordinate get_MasterAvatarCoordinate()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public void set_CoordinateId(int value)
    {
        return;
    }

    public void set_MasterAvatarCoordinate(MasterAvatarCoordinate value)
    {
        TailCall(Unresolved);
    }

    public void set_Seq(int value)
    {
        return;
    }

}
