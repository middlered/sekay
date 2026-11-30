// Sekai.UserEventRankingResponse
namespace Sekai;

class UserEventRankingResponse
{
    public UserEventRankingResponse()
    {
        TailCall(System.Object..ctor);
    }

    public UserRankingStatus get_RankingStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
