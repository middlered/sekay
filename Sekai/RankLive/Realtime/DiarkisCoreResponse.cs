// Sekai.RankLive.Realtime.DiarkisCoreResponse
namespace Sekai.RankLive.Realtime;

class DiarkisCoreResponse
{
    public DiarkisCoreResponse(MatchMakeDefine.MessageId messageId, string userId, MatchMakeDefine.DisconnectReason reason = (MatchMakeDefine.DisconnectReason)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

}
