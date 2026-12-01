// Sekai.Mysekai.MysekaiHousingCompetition.ConfirmResubmitViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ConfirmResubmitViewData
{
    public ConfirmResubmitViewData(string submitTheme, string submitPeriod, SubmitInfoData beforeSubmitInfoData, SubmitInfoData afterSubmitInfoData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static UniTask<ConfirmResubmitViewData> CreateAsync(SubmitRequestData submitRequestData, CancellationToken ct)
    {
        // Async MoveNext: 1064 bytes, 45 blocks, 14 conditional branches.
        // Async call: Sekai.Extensions.Texture2DExtensions.CreateDeepCopy x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.CreateSubmittedInfoData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetSubmittablePeriod x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public void Dispose()
    {
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose);

    B9:
        UnresolvedCall();
    }

}
