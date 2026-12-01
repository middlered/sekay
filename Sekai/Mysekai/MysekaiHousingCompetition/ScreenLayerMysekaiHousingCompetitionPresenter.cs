// Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ScreenLayerMysekaiHousingCompetitionPresenter
{
    public ScreenLayerMysekaiHousingCompetitionPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private UniTask AddSite(MysekaiSiteType siteType, CancellationToken ct)
    {
        // Async MoveNext: 964 bytes, 59 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.AddSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool CanSubmitEntry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 31)) != 0) goto B10;
        if (x9 == 0) goto B16;
        // cmp w8, w10
        if (ArmCondition.GE) goto B10;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsWithinSubmissionPeriod(/* … */);
        if (w0 != 0) goto B11;

    B9:
        return Result();

    B10:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsWithinSubmissionPeriod(/* … */);
        if (w0 == 0) goto B9;

    B11:
        Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B13:
        if (w8 == 0) goto B15;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private UniTask<CaptureResult> CaptureProcessAsync(MysekaiSiteType siteType, CancellationToken ct)
    {
        // Async MoveNext: 4872 bytes, 308 blocks, 151 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCapturePresenter..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCapturePresenter.Dispose x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCapturePresenter.ExecuteAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCapturePresenter.Setup x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x3
        // Async call: Sekai.ScreenManager.HideBackground x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x12
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 4964 bytes total.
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

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B16:
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView.Dispose(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.Dispose);

    B6:
        UnresolvedCall();
    }

    private void EntrySubmissionProcess(MysekaiHousingCompetitionSubmitData submitData, UserMysekaiHousingCompetitionEntryResponse entryResponse)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.PopScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.BackUIScreen(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitEntryData>(/* … */);
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.ExecuteEntrySubmit(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteEntrySubmit(SubmitEntryData submitData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.JoinMysekaiHousingCompetitionSubmitAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private UniTask ExecuteForceLotteryAsync()
    {
        // Async MoveNext: 1636 bytes, 89 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.DialogUtility.ShowToTitleDialog x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.ExecuteForceLotteryAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm x1
        // Generated implementations: 2, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecutePendingReviewBeforeNextEntryAsync()
    {
        // Async MoveNext: 1644 bytes, 102 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData.BeginReview x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData.RollbackReview x2
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.get_SubmitEntryData x1
        // Async call: Sekai.MysekaiHousingCompetitionVisitedBehaviour..ctor x1
        // Async call: Sekai.MysekaiHousingCompetitionVisitedBehaviour.ExecuteReview x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteSearchSubmitAsync(string submitId)
    {
        // Async MoveNext: 2228 bytes, 123 blocks, 50 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.ExecuteSearchSubmitAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.ShowSubmitNotFoundDialog x4
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2240 bytes total.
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

    private UniTask ExecuteSubmitProcessAsync()
    {
        // Async MoveNext: 3228 bytes, 173 blocks, 68 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.Dispose x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor.ExecuteAsync x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x3
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Action..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 4, 3404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void HandleOutOfTerm(bool isSearchSubmit = false, bool isSubmitCover = false)
    {
        // Generated implementations: 2, 328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B10;

    B6:
        if (w20 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        WordingManager.Get(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommonSubWindowDialog);

    B11:
        if (x0 == 0) goto B22;
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.RefreshCurrentCompetition(/* … */);
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B21:
        TailCall(Sekai.DialogUtility.ShowCommon1ButtonDialog);

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommon1ButtonDialog);

    B22:
        UnresolvedCall();
    }

    private bool HandleRefreshResult(LotteryResultRefreshResultType refreshResultType)
    {
        // cmp w1, #3
        if (ArmCondition.EQ) goto B3;
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #1
        return Result();

    B4:
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm(/* … */);
        return Result();

    B3:
        DialogUtility.ShowToTitleDialog(/* … */);
        return Result();
    }

    private void OnClickSearchSubmit(string submitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnDecideEntrySubmit(MysekaiHousingCompetitionSubmitData submitData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnEntrySubmit(SubmitId submitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.CreateSubmitData(/* … */);
        _ = Mysekai.MysekaiHousingCompetitionSubmitData.IsValid;
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.ShowSubmitNotFoundDialog(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void OnForceLottery()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.IsForcedLotteryCooldown;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnLotteryResultTabIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B24:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.RefreshViewData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.RefreshSubmitButtonInteractable(/* … */);
        return;

    B10:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B28;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B28:
        UnresolvedCall();
        goto B26;

    B23:
        UnresolvedCall();
    }

    private void OnMatchingSubmitFailed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommonSubWindowDialog);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        goto B4;
    }

    private void OnMatchingSubmitSuccess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.WriteLog(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        goto B4;

    B15:
        UnresolvedCall();
    }

    private void OnShowProfile(long ownerUserId)
    {
        // Generated implementations: 1, 464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp x8, x21
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x21 == 0) goto B28;
        goto B15;

    B10:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x23 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 31)) != 0) goto B36;
        if (x9 == 0) goto B28;
        // cmp w8, w10
        if (ArmCondition.GE) goto B36;
        goto B40;

    B36:

    B40:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x22 == 0) goto B28;

    B15:
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.AddScreenWithoutHeaderSetting(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 != 0) goto B27;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        return;

    B28:
        UnresolvedCall();
    }

    private void OnShowSubmittedInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnSubmitSelected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate(/* … */);
        if (w0 == 0) goto B25;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommonSubWindowDialog);

    B25:
        if (w8 == 0) goto B28;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B27:
        return;

    B28:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B13:
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 31)) != 0) goto B20;
        if (x9 == 0) goto B12;
        // cmp w8, w10
        if (ArmCondition.GE) goto B20;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsWithinSubmissionPeriod(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B11:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm);

    B20:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsWithinSubmissionPeriod(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnTabIndexChanged(int index)
    {
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        // cmp w9, w1
        if (ArmCondition.EQ) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.RefreshSubmitButtonInteractable(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnVisitingCharacterFromGateStatusChanged(MysekaiEventDataBase _)
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.RefreshSubmitButtonInteractable);
    }

    public UniTask PlayInAnimationAsync()
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStampAnimationIfNeededAsync()
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RefreshForceLotteryButtonAsync()
    {
        // Async MoveNext: 1144 bytes, 73 blocks, 31 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView.RefreshForceLotteryButton x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.RefreshForceLotteryButton x1
        // Generated implementations: 2, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RefreshLotteryResultAsync()
    {
        // Async MoveNext: 1500 bytes, 85 blocks, 34 conditional branches.
        // Async call: Sekai.DialogUtility.ShowToTitleDialog x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.TryRefreshAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm x1
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RefreshLotteryResultViewAsync()
    {
        // Async MoveNext: 1740 bytes, 103 blocks, 44 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView.Refresh x1
        // Generated implementations: 2, 1752 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshSubmitButtonInteractable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.CanSubmitEntry(/* … */);
        if (w8 == 0) goto B25;

    B22:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (x20 != 0) goto B4;
        goto B8;

    B24:
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.CanSubmitEntry(/* … */);
        if (w8 != 0) goto B22;

    B25:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (x20 == 0) goto B8;

    B4:
        if (x8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView.ApplySubmitEnable);

    B8:
        UnresolvedCall();
    }

    public void RefreshView()
    {
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView.RefreshTabGroup(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView.Refresh);

    B9:
        UnresolvedCall();
    }

    private UniTask RemoveSite(MysekaiSiteType siteType, CancellationToken ct)
    {
        // Async MoveNext: 592 bytes, 38 blocks, 15 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.RemoveSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Generated implementations: 2, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync(ScreenLayerMysekaiHousingCompetitionView view)
    {
        // Async MoveNext: 2128 bytes, 98 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.get_IsForcedLotteryCooldown x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.CanSubmitEntry x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.RefreshSubmitButtonInteractable x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView.Setup x1
        // Async call: System.Action..ctor x4
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x5
        // Generated implementations: 2, 2140 bytes total.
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

    private UniTask ShowConfirmVisitSubmitDialogAsync(MysekaiHousingCompetitionSubmitData submitData)
    {
        // Async MoveNext: 1648 bytes, 77 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader.ExecuteAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog.Show x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog.ViewData..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1736 bytes total.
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

    private void ShowSearchSubmitDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.ViewData>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.Show);
    }

    private void ShowSubmitNotFoundDialog(string key = "MSG_MYSEKAI_HOUSING_COMPETITION_SUBMIT_ID_NOT_FOUND")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private UniTask ShowSubmittedInfoAsync()
    {
        // Async MoveNext: 920 bytes, 55 blocks, 21 conditional branches.
        // Async call: Sekai.DialogUtility.ShowToTitleDialog x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmittedInfoDialog.ShowAsync x1
        // Generated implementations: 2, 932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask TryEntrySubmissionAsync(MysekaiHousingCompetitionSubmitData submitData)
    {
        // Async MoveNext: 2044 bytes, 112 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x2
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.TryEntrySubmissionAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.EntrySubmissionProcess x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter.HandleOutOfTerm x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2056 bytes total.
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
