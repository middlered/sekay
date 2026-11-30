// Sekai.Result.MultiLiveScoreSummary.Data
namespace Sekai.Result;

class MultiLiveScoreSummary.Data
{
    public Data(int musicId, ScoreRank rank, MultiPlayCommonLiveClearData clearData, MultiLivePartyInfo partyInfo, int playLevel, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
