// Sekai.RankLiveResultData
namespace Sekai;

class RankLiveResultData
{
    public RankLiveResultData(string userLiveId, int playMasterSeasonId, RankLivePlayerInfoPayload ownInfo, RankLivePlayerInfoPayload opponentInfo, LiveScore ownResult, int defaultLiveTotalScoreWithoutSkill, int tapCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public int get_DefaultLiveTotalScoreWithoutSkill()
    {
        return Result();
    }

    public RankLivePlayerInfoPayload get_OpponentInfo()
    {
        return Result();
    }

    public RankLivePlayerInfoPayload get_OwnInfo()
    {
        return Result();
    }

    public int get_PlayMasterSeasonId()
    {
        return Result();
    }

    public string get_UserLiveId()
    {
        return Result();
    }

}
