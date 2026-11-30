// Sekai.RankLive.Realtime.OtherPlayerLiveScoreResponse
namespace Sekai.RankLive.Realtime;

class OtherPlayerLiveScoreResponse
{
    public OtherPlayerLiveScoreResponse(RankLiveScoreInfo rankLiveScoreInfo, string userId, bool isrUdp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    public void Update(in RankLiveScoreInfo rankLiveScoreInfo, string userId, bool isRUdp)
    {
        UnresolvedCall();
        return;
    }

    public bool get_IsRUdp()
    {
        return Result();
    }

    public RankLiveScoreInfo get_RankLiveScoreInfo()
    {
        return Result();
    }

    public string get_TargetUserId()
    {
        return Result();
    }

    private void set_IsRUdp(bool value)
    {
        return;
    }

    private void set_RankLiveScoreInfo(RankLiveScoreInfo value)
    {
        return;
    }

}
