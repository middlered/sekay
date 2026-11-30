// Sekai.MasterRankMatchPenalty
namespace Sekai;

class MasterRankMatchPenalty
{
    public MasterRankMatchPenalty()
    {
        TailCall(System.Object..ctor);
    }

    public MasterRankMatchPenalty.RankMatchPenaltyType get_PenaltyType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
