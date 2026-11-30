// Sekai.RankLive.UserRankMatchResult
namespace Sekai.RankLive;

class UserRankMatchResult
{
    public UserRankMatchResult()
    {
        TailCall(System.Object..ctor);
    }

    public UserRankMatchResult.LiveStatus get_Status()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
