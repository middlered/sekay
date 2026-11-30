// Sekai.Result.SoloLiveScoreSummary.Data
namespace Sekai.Result;

class SoloLiveScoreSummary.Data
{
    public Data(ScoreRank rank, int score, int life, ScoreGaugeCalculator scoreCalculator)
    {
        CallConstructor<System.Object>(/* … */);
        ResultUtility.CheckLiveClear(/* … */);
        // cmp w20, #0
        TailCall(Unresolved);
    }

    public bool get_IsLiveClear()
    {
        return Result();
    }

}
