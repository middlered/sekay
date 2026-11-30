// Sekai.CustomProfile.ProfileHonorButton.ViewData
namespace Sekai.CustomProfile;

class ProfileHonorButton.ViewData
{
    public ViewData(int seq, int id, int level)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public ViewData(int seq, int id, int level, HonorViewType bondsHonorViewType, int bondsHonorWordId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_BondsGroupId()
    {
        return Result();
    }

    public HonorViewType get_BondsHonorViewType()
    {
        return Result();
    }

    public int get_BondsHonorWordId()
    {
        return Result();
    }

    public HonorType get_HonorType()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public int get_Level()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public void set_BondsGroupId(int value)
    {
        return;
    }

}
