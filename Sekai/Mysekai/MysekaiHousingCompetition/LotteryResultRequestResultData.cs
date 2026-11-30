// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultRequestResultData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class LotteryResultRequestResultData
{
    public LotteryResultRequestResultData(LotteryResultRequestResultType result, UserMysekaiHousingCompetitionGetResponse response)
    {
        TailCall(Unresolved);
    }

    public bool get_IsSuccess()
    {
        // cmp w8, #1
        return Result();
    }

}
