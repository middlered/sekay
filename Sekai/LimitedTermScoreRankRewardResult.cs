// Sekai.LimitedTermScoreRankRewardResult
namespace Sekai;

class LimitedTermScoreRankRewardResult
{
    public LimitedTermScoreRankRewardResult()
    {
        TailCall(System.Object..ctor);
    }

    public ScoreRankRewardType get_ScoreRankRewardType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
