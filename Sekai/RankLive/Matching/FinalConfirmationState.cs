// Sekai.RankLive.Matching.FinalConfirmationState
namespace Sekai.RankLive.Matching;

class FinalConfirmationState
{
    public FinalConfirmationState(MatchingState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void CleanUpOnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B55;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x0 == 0) goto B44;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B44;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B55:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B44;
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        if (x9 != 0) goto B20;
        goto B56;

    B19:
        if (x9 == 0) goto B56;

    B20:

    B21:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B21;

    B56:
        UnresolvedCall();
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 != 0) goto B26;
        goto B44;

    B58:
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B44;

    B26:
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        if (x9 != 0) goto B38;
        goto B41;

    B37:
        if (x9 == 0) goto B41;

    B38:

    B39:
        // cmp x11, x21
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        TailJumpIndirect(x3);

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public void CloseDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        UI.BoostRecoveryDialog.CancelBoostRecoveryDialog(/* … */);
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
        UI.BoostRecoveryDialog.CancelBoostRecoveryDialog(/* … */);
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnChangeBackGround()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerMusicSelectBackground.ChangeJacket(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B18;

    B8:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogException);

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = MasterMusicAllModel.Id;
        if (x20 == 0) goto B8;
        TailCall(Sekai.ChangeVocalSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickChangeVocalDialogOK()
    {
        if (x0 == 0) goto B12;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterMusicAllModel.Id;
        if (x20 == 0) goto B12;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B12;
        MusicSettingDataList.SaveToStorage(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        ScreenLayerRankLiveCellPhone.UpdateMusicJacket(/* … */);
        RankLive.Matching.FinalConfirmationState.OnChangeBackGround(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.LiveModeButton.SetupLiveMode);

    B12:
        UnresolvedCall();
    }

    private void OnClickFinalConfirmButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B15;
        // cmp w8, #2
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B15;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B31;

    B13:

    B31:
        CallIndirect(x8);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnClickLiveSettingsButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailCall(Sekai.OptionDialog.Setup);

    B10:
        UnresolvedCall();
    }

    public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        // Generated implementations: 4, 808 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B36;

    B4:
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;

    B6:
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B17;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B17:
        if (x8 == 0) goto B36;
        // cmp w9, #4
        if (ArmCondition.GT) goto B16;
        if (x0 == 0) goto B24;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B36;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B36;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B24:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        RankMatchUtility.IsAnyPlayable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        // cmp w20, #1
        if (ArmCondition.NE) goto B35;
        RankMatchUtility.GetLatestLocalCachePenaltyJudgeStartAt(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankMatchUtility.ExecuteReportPenaltyApiForMatching);

    B31:
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B36;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B16:
        return;

    B35:
        RankMatchUtility.NeedReport(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankMatchUtility.SelfDisconnectBeforeLiveStart);

    B36:
        UnresolvedCall();
    }

    public void OnDissolution()
    {
        // Generated implementations: 1, 240 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B56;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;

    B6:
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B17;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B17:
        if (x8 == 0) goto B56;
        // cmp w8, #4
        if (ArmCondition.GT) goto B16;
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        RankMatchUtility.IsAnyPlayable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B42;
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.TryGetScreenLayerData(/* … */);
        if (w0 == 0) goto B42;
        HeaderUtility.SetDisplayHeader(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B56;
        ScreenLayerHeader.set_EnableMenuButton(/* … */);
        ScreenLayerHeader.set_EnableCurrencyButton(/* … */);
        ScreenLayerHeader.set_EnableLiveBoostButton(/* … */);

    B42:
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        RankLive.CommonView.ShowAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x0 == 0) goto B56;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        RankLive.Matching.ScreenLayerRankLiveMatching.TryRemoveCellPhoneScreen(/* … */);

    B16:
        return;

    B52:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B56;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B56:
        UnresolvedCall();
    }

    private void OnEndCountDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        ScreenLayerRankLiveCellPhone.ChangeEnableDecideButton(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        ScreenLayerRankLiveCellPhone.SwitchCollaborationToggleContent(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        ScreenLayerRankLiveCellPhone.SwitchButtonState(/* … */);
        RankLive.Matching.FinalConfirmationState.CloseDialog(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B51;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (x0 == 0) goto B26;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B26;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B51:
        return;

    B26:
        UnresolvedCall();
    }

    public void OnEnter()
    {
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
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        if (x8 == 0) goto B106;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B106;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x20 == 0) goto B106;
        ScreenLayerHeader.SetScreenSubName(/* … */);

    B12:
        if (x0 == 0) goto B106;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B106;
        if (x0 == 0) goto B106;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B106;
        if (x0 == 0) goto B106;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B106;
        _ = MasterMusicAllModel.Id;
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B106;
        _ = MasterMusicVocalModel.Id;
        MusicUtility.SafeAddScreenLayerMusicSelectBackground(/* … */);
        if (x8 == 0) goto B106;
        if (x9 == 0) goto B106;
        if (x9 == 0) goto B106;
        if (x9 == 0) goto B106;
        if (x20 == 0) goto B106;
        // cmp w9, #1
        if (ArmCondition.LT) goto B31;

    B133:
        if (x0 == 0) goto B106;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B133;
        if (x8 == 0) goto B106;

    B31:
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        if (x0 == 0) goto B106;
        RankLive.Matching.FinalConfirmationView.UpdateBottomUIAlpha(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        if (x0 == 0) goto B106;
        ScreenLayerRankLiveCellPhone.ShowCellPhone(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B106;
        ScreenLayerRankLiveCellPhone.set_OnClickReady(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B106;
        ScreenLayerRankLiveCellPhone.set_OnClickCancel(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B106;
        ScreenLayerRankLiveCellPhone.set_OnSettingButton(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B106;
        ScreenLayerRankLiveCellPhone.set_OnChangeVocalButton(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        if (x0 == 0) goto B106;
        ScreenLayerRankLiveCellPhone.ChangeEnableDecideButton(/* … */);
        if (x8 == 0) goto B106;
        // cmp w9, #1
        if (ArmCondition.NE) goto B123;
        TailCall(Sekai.RankLive.Matching.FinalConfirmationState.OnDisconnected);

    B123:
        // cmp w8, #1
        if (ArmCondition.NE) goto B141;
        TailCall(Sekai.RankLive.Matching.FinalConfirmationState.OnDissolution);

    B141:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B106;
        if (x20 == 0) goto B106;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        if (x9 != 0) goto B70;
        goto B142;

    B69:
        if (x9 == 0) goto B142;

    B70:

    B71:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B144;
        if (ArmCondition.NE) goto B71;

    B142:
        UnresolvedCall();
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 != 0) goto B76;
        goto B106;

    B144:
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B106;

    B76:
        if (x20 == 0) goto B106;
        if (x9 == 0) goto B81;

    B79:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B79;

    B81:
        UnresolvedCall();
        goto B83;

    B82:

    B83:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B87;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        if (x9 != 0) goto B88;
        goto B91;

    B87:
        if (x9 == 0) goto B91;

    B88:

    B89:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B89;

    B91:
        UnresolvedCall();
        goto B93;

    B92:

    B93:
        CallIndirect(x8);
        if (x0 == 0) goto B98;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B98;
        if (x0 == 0) goto B106;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B106;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.RankLive.FinalConfirmationTimer;
        _ = ClientConfig.RankLive.FinalConfirmationWarnTimer;
        if (x0 == 0) goto B106;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B125;
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B106;
        UnresolvedCall();
        return;

    B106:
        UnresolvedCall();

    B107:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B36;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B36;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B7:
        RankLive.Matching.FinalConfirmationState.CleanUpOnDestroy(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (w8 == 0) goto B20;
        MusicUtility.SafeRemoveScreenLayerMusicSelectBackground(/* … */);
        if (w8 == 0) goto B21;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B36;

    B20:
        UnresolvedCall();
        MusicUtility.SafeRemoveScreenLayerMusicSelectBackground(/* … */);
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;

    B22:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B27;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.RemoveScreen(/* … */);

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B32:
        if (x19 == 0) goto B36;
        TailCall(Sekai.ScreenLayerHeader.SetScreenSubName);

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    private void OnReceivePlayerStepUpdate(ResponseStatus status, Response<MatchingPlayerStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B5;
        if (x19 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        if (x21 == 0) goto B12;
        // cmp w1, #3
        if (x0 == 0) goto B12;
        ScreenLayerRankLiveCellPhone.SwitchConfirmButtonState(/* … */);
        // cmp w8, #3
        RankLive.Matching.FinalConfirmationView.UpdatePlayerStatus(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnReceiveRoomResponse(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B44;
        if (x19 == 0) goto B44;
        // cmp x8, x9
        if (ArmCondition.NE) goto B43;
        // cmp w10, #3
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        ScreenLayerRankLiveCellPhone.ChangeEnableDecideButton(/* … */);
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        ScreenLayerRankLiveCellPhone.SwitchCollaborationToggleContent(/* … */);
        if (x8 == 0) goto B50;
        if (x9 == 0) goto B50;
        if (x10 == 0) goto B50;
        if (x10 == 0) goto B50;
        if ((w11 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B50;
        ScreenLayerRankLiveCellPhone.SwitchConfirmButtonState(/* … */);
        if (x8 == 0) goto B50;

    B16:
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        RankLive.Matching.FinalConfirmationView.UpdatePlayerStatus(/* … */);
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        RankLive.Matching.FinalConfirmationView.UpdatePlayerStatus(/* … */);
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x21 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B78;
        if (x0 == 0) goto B50;
        _ = OriginalMemberButton.IsCheckOn;
        goto B79;

    B78:

    B79:
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B50;
        if (x9 == 0) goto B50;
        RankLive.Matching.ScreenLayerRankLiveMatching.GotoLiveGame(/* … */);
        if (x0 == 0) goto B42;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B42;
        if (x0 == 0) goto B50;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B50;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B42:

    B43:
        // cmp x8, x9
        if (ArmCondition.EQ) goto B45;

    B44:
        return;

    B45:
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        // cmp w8, #3
        RankLive.Matching.FinalConfirmationView.UpdatePlayerStatus(/* … */);
        return;

    B50:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // fcmp s0, s1
        // fcmp s0, #0.0
        RankLive.Matching.FinalConfirmationView.UpdateBottomUIAlpha(/* … */);
        _ = UnityEngine.Time.deltaTime;
        return;

    B5:
        UnresolvedCall();
    }

    private void SafeCancelTimerWhenTick()
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private UniTask StartTimer(int initSecond, int warnTime, CancellationToken ctx)
    {
        // Async MoveNext: 2400 bytes, 148 blocks, 64 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.DOTween.To x1
        // Async call: DG.Tweening.TweenExtensions.Kill x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.RankLive.Matching.FinalConfirmationState.OnEndCountDown x1
        // Async call: Sekai.RankLive.Matching.FinalConfirmationView.UpdateTimer x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.UI.Image.set_fillAmount x1
        // Generated implementations: 4, 2476 bytes total.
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
