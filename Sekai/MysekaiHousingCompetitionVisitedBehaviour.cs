// Sekai.MysekaiHousingCompetitionVisitedBehaviour
namespace Sekai;

class MysekaiHousingCompetitionVisitedBehaviour
{
    public MysekaiHousingCompetitionVisitedBehaviour(SubmitEntryData currentSubmitData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UniTask ExecuteReview(Action onFinish, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1460 bytes, 80 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData.get_CanSendReview x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionReviewService..ctor x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionReviewService.ExecuteAsync x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
