// Sekai.UserMultiLiveClearResponse
namespace Sekai;

class UserMultiLiveClearResponse
{
    public UserMultiLiveClearResponse()
    {
        TailCall(System.Object..ctor);
    }

    public ScoreRankType get_MultiScoreRank()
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
