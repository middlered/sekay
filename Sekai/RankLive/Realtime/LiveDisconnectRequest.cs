// Sekai.RankLive.Realtime.LiveDisconnectRequest
namespace Sekai.RankLive.Realtime;

class LiveDisconnectRequest
{
    public LiveDisconnectRequest(MatchMakeDefine.DisconnectReason reason)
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
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public LiveDisconnectRequest(string userId, MatchMakeDefine.DisconnectReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

}
