// Sekai.RankLive.RankLiveResultResponse
namespace Sekai.RankLive;

class RankLiveResultResponse
{
    public RankLiveResultResponse()
    {
        TailCall(System.Object..ctor);
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public ResultType get_Result()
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
