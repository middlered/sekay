// Sekai.MasterRankMatchPlacement
namespace Sekai;

class MasterRankMatchPlacement
{
    public MasterRankMatchPlacement()
    {
        TailCall(System.Object..ctor);
    }

    public MasterRankMatchPlacement.RankMatchPlacementConditionType get_PlacementConditionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public MasterRankMatchPlacement.RankMatchTierBehaviorType get_TierBehaviorType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
