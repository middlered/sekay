// Sekai.RankLive.Realtime.MatchingHealthCheckResponse
namespace Sekai.RankLive.Realtime;

class MatchingHealthCheckResponse
{
    public MatchingHealthCheckResponse(bool ownConnected, bool opponentConnected, string myUserId, string opponentUserId, bool isMasterClient)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        System.Int64.ToString(/* … */);
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SystemUtility.ToDebugString<__Il2CppFullySharedGenericType>);
    }

}
