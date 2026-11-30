// Sekai.RankLive.UserRankMatchPutResponseJson
namespace Sekai.RankLive;

class UserRankMatchPutResponseJson
{
    public UserRankMatchPutResponseJson()
    {
        TailCall(System.Object..ctor);
    }

    public RankMatchTierChangeType get_TierChangeType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
