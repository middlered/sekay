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
        // Async MoveNext: 1112 bytes, 45 blocks, 14 conditional branches.
        // Async call: Sekai.Extensions.Texture2DExtensions.CreateDeepCopy x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.CreateSubmittedInfoData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetSubmittablePeriod x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 2, 1204 bytes total.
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
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.Destroy(/* … */);
        if (x19 == 0) goto B9;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B6:
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if (x19 != 0) goto B4;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

}
