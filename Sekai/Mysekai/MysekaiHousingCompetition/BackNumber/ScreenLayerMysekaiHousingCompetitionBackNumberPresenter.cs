// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class ScreenLayerMysekaiHousingCompetitionBackNumberPresenter
{
    public ScreenLayerMysekaiHousingCompetitionBackNumberPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private UniTask ChangeDisplayToListAsync(int mysekaiHousingCompetitionId)
    {
        // Async MoveNext: 4548 bytes, 275 blocks, 137 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.SetOnBackUIScreenOverride x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView.Refresh x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.PlaySkipPageInAnimation x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 4732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ChangeDisplayToTopAsync()
    {
        // Async MoveNext: 3488 bytes, 221 blocks, 109 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.ClearOnBackUIScreenOverride x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView.Refresh x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.PlaySkipPageOutAnimation x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Generated implementations: 2, 3500 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ChangeSelectedYearAsync(int index)
    {
        // Async MoveNext: 1812 bytes, 111 blocks, 48 conditional branches.
        // Generated implementations: 2, 1824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ClearOnBackUIScreenOverride()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberModel.Dispose);

    B5:
        UnresolvedCall();
    }

    private void EntrySubmissionProcess(EntryRequestData entryRequestData, UserMysekaiHousingCompetitionEntryResponse entryResponse)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.ClearOnBackUIScreenOverride(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.ClearOnBackUIScreenOverride(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.PopScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.BackUIScreen(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitEntryData>(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.ExecuteSubmitEntryIfNeeded);

    B9:
        UnresolvedCall();
    }

    private UniTask ExecuteSearchSubmitAsync(string submitId)
    {
        // Async MoveNext: 2612 bytes, 148 blocks, 62 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.EntryRequestData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberModel.ExecuteSearchSubmitAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.ShowSubmitNotFoundDialog x5
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2624 bytes total.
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

    private void ExecuteSubmitEntryIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.JoinMysekaiHousingCompetitionSubmitAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnDecideEntrySubmission(EntryRequestData entryRequestData)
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

    private void OnEntryButtonClicked(SubmitId submitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.CreateEntryRequestData(/* … */);
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        DialogUtility.ShowCommonSubWindowDialog(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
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

    private void OnSearchSubmitButtonClicked()
    {
        // Generated implementations: 1, 204 bytes total.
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

    private void OnShowListButtonClicked(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnShowProfile(long ownerUserId)
    {
        // Generated implementations: 3, 420 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.AddScreenWithoutHeaderSetting(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.SetOnBackUIScreenOverride(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void OnYearTabIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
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

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 1096 bytes, 68 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView.Refresh x1
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetOnBackUIScreenOverride(Action<bool> onBackUIScreenOverride)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask SetupAsync(ScreenLayerMysekaiHousingCompetitionBackNumberView view)
    {
        // Async MoveNext: 1568 bytes, 76 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x4
        // Generated implementations: 2, 1580 bytes total.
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

    private UniTask ShowConfirmEntryDialogAsync(EntryRequestData entryRequestData)
    {
        // Async MoveNext: 1744 bytes, 91 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader.ExecuteAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog.Show x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog.ViewData..ctor x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1788 bytes total.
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

    private UniTask TryEntrySubmissionAsync(EntryRequestData entryRequestData)
    {
        // Async MoveNext: 1432 bytes, 79 blocks, 29 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x2
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberModel.TryEntrySubmissionAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberPresenter.EntrySubmissionProcess x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1444 bytes total.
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

    // Generated implementations without a unique parent method: 2.
}
