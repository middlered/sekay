// Sekai.MysekaiHousingCompetitionVisitedBehaviour
namespace Sekai;

class MysekaiHousingCompetitionVisitedBehaviour
{
    public MysekaiHousingCompetitionVisitedBehaviour(SubmitEntryData currentSubmitData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UniTask ExecuteReview(Action onFinish)
    {
        // Async MoveNext: 1452 bytes, 79 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData.get_ShouldReview x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionReviewService..ctor x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionReviewService.ExecuteAsync x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
