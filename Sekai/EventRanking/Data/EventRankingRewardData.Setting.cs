// Sekai.EventRanking.Data.EventRankingRewardData.Setting
namespace Sekai.EventRanking.Data;

class EventRankingRewardData.Setting
{
    public bool get_IsHonor()
    {
        return Result();
    }

    public bool get_IsNearYourRank()
    {
        return Result();
    }

    public bool get_IsRankRangeSame()
    {
        return Result();
    }

    public List<EventRankingRewardData.Setting.ResourceData> get_Resources()
    {
        return Result();
    }

    public EventRankingRewardData.Setting.RankingRewardRange get_RewardRange()
    {
        return Result();
    }

    public List<EventRankingRewardData.Setting.RankingReward> get_Rewards()
    {
        return Result();
    }

    public void set_IsHonor(bool value)
    {
        return;
    }

    public void set_IsNearYourRank(bool value)
    {
        return;
    }

    public void set_IsRankRangeSame(bool value)
    {
        return;
    }

    public void set_Resources(List<EventRankingRewardData.Setting.ResourceData> value)
    {
        TailCall(Unresolved);
    }

    public void set_RewardRange(EventRankingRewardData.Setting.RankingRewardRange value)
    {
        return;
    }

    public void set_Rewards(List<EventRankingRewardData.Setting.RankingReward> value)
    {
        TailCall(Unresolved);
    }

}
