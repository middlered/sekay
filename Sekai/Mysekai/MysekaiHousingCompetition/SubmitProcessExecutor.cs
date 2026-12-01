// Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmitProcessExecutor
{
    public SubmitProcessExecutor(int mysekaiHousingCompetitionId)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public UniTask<SubmitProcessResultType> ExecuteAsync(Func<MysekaiSiteType, CancellationToken, UniTask<CaptureResult>> onCaptureProcess, CancellationToken ct)
    {
        // Async MoveNext: 3368 bytes, 169 blocks, 60 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.ExecuteConfirmResubmitAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.ExecuteConfirmSubmitAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.ExecuteSiteSelectionAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.ExecuteSubmitAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitRequestData.get_IsValid x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.IsNeedSiteExpansionAction x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel..ctor x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel.get_IsValid x1
        // Generated implementations: 2, 3460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> ExecuteConfirmResubmitAsync(SubmitRequestData submitRequestData, CancellationToken ct)
    {
        // Async MoveNext: 1444 bytes, 58 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ConfirmResubmitViewData.CreateAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.<>c__DisplayClass6_0..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionConfirmResubmitDialog.Show x1
        // Async call: System.Action..ctor x2
        // Generated implementations: 4, 1556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<SubmitRequestData> ExecuteConfirmSubmitAsync(MysekaiHousingCompetitionSubmissionScope submissionScope, CancellationToken ct)
    {
        // Async MoveNext: 1216 bytes, 54 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.<>c__DisplayClass5_0..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmitConfirmDialog.Show x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<SiteSelectionForSubmissionResult> ExecuteSiteSelectionAsync(CancellationToken ct)
    {
        // Async MoveNext: 1140 bytes, 52 blocks, 16 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.Show x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.<>c__DisplayClass4_0..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<SubmitRequestResultType> ExecuteSubmitAsync(SubmitRequestData submitRequestData, CancellationToken ct)
    {
        // Async MoveNext: 692 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Service.MysekaiHousingCompetitionSubmitService..ctor x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionSubmitService.ExecuteAsync x1
        // Generated implementations: 2, 784 bytes total.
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
        return Result();
    }

    private UniTask ShowSubmitCompletedAsync(CancellationToken ct)
    {
        // Async MoveNext: 856 bytes, 36 blocks, 13 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.CreateSubmittedInfoData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmitCompletedDialog.Show x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmitCompletedDialog.ViewData..ctor x1
        // Generated implementations: 2, 868 bytes total.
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
