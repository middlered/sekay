// Sekai.UserChallengeLiveClearResponse
namespace Sekai;

class UserChallengeLiveClearResponse
{
    public UserChallengeLiveClearResponse()
    {
        TailCall(System.Object..ctor);
    }

    public ChallengeLivePlayDayRewardStatus get_ChallengeLivePlayDayRewardStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public ScoreRankType get_ScoreRank()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
