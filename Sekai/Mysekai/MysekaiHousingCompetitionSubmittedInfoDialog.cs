// Sekai.Mysekai.MysekaiHousingCompetitionSubmittedInfoDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmittedInfoDialog
{
    public MysekaiHousingCompetitionSubmittedInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B3:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose);

    B3:
        UnresolvedCall();
    }

    private void OnSubmitIdCopyCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSubmitIdCopiedDialog.Show);

    B9:
        UnresolvedCall();
    }

    private void Setup(MysekaiHousingCompetitionSubmittedInfoDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.SubmitInfoView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.ReviewIconView.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static UniTask<GetReviewRequestResultType> ShowAsync(int mysekaiHousingCompetitionId)
    {
        // Async MoveNext: 1844 bytes, 78 blocks, 25 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.CreateSubmittedInfoData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmittedInfoDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionGetReviewService..ctor x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionGetReviewService.ExecuteAsync x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1936 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
