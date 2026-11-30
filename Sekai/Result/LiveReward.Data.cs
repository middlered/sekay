// Sekai.Result.LiveReward.Data
namespace Sekai.Result;

class LiveReward.Data
{
    public Data(ScoreRank scoreRank, UserResource[] rewards, UserResource[] extendedRewards, LimitedTermScoreRankRewardResult[] limitedRewards, int score, MusicDifficulty musicDifficulty, int liveBonus, UserLivePoint livePoint, UpdateExpResult updateExpResult)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public UserResource[] get_extendedRewards()
    {
        return Result();
    }

    public LimitedTermScoreRankRewardResult[] get_limitedRewards()
    {
        return Result();
    }

    public UserResource[] get_rewards()
    {
        return Result();
    }

    public void set_extendedRewards(UserResource[] value)
    {
        TailCall(Unresolved);
    }

    public void set_limitedRewards(LimitedTermScoreRankRewardResult[] value)
    {
        TailCall(Unresolved);
    }

    public void set_rewards(UserResource[] value)
    {
        TailCall(Unresolved);
    }

}
