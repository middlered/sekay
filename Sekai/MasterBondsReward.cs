// Sekai.MasterBondsReward
namespace Sekai;

class MasterBondsReward
{
    public MasterBondsReward()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        TailCall(CP.TextUtility.Intern);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public BondsRewardType get_GetBondsRewardType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
