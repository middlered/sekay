// Sekai.AvatarSkinCell.CostumeViewData
namespace Sekai;

class AvatarSkinCell.CostumeViewData
{
    public CostumeViewData(UserAvatarCostume user)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override string GetName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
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

    public int get_CostumeId()
    {
        return Result();
    }

    public MasterAvatarCostume get_MasterAvatarCostume()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public void set_CostumeId(int value)
    {
        return;
    }

    public void set_MasterAvatarCostume(MasterAvatarCostume value)
    {
        TailCall(Unresolved);
    }

    public void set_Seq(int value)
    {
        return;
    }

}
