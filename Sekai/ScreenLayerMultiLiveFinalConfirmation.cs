// Sekai.ScreenLayerMultiLiveFinalConfirmation
namespace Sekai;

class ScreenLayerMultiLiveFinalConfirmation
{
    public ScreenLayerMultiLiveFinalConfirmation()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CloseDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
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

    private void FirstSelectFromSaveDataDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicUtility.GetMultiLiveAvailableDifficulty(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void HandleError(ErrorReason errorReason)
    {
        // Generated implementations: 1, 272 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B17:
        if (w8 == 0) goto B21;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B16;

    B19:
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

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B22:
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        // cmp w19, #0x197
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);

    B16:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.MultiLiveDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.SetupStampScreen(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.SetupMatchingController(/* … */);
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeVocal()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B42;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterMusicAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x22 == 0) goto B45;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B47;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (x21 == 0) goto B48;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B50;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B51;
        MusicSettingDataList.SaveToStorage(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x8 == 0) goto B55;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        SpecialSeasonUtility.GetAprilFoolVocalId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        SpecialSeasonUtility.SetAprilFoolVocalId(/* … */);

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x23 == 0) goto B54;
        OutGameBGMController.LoadAndPlayAsync(/* … */);

    B34:
        if (x0 == 0) goto B52;
        ScreenLayerMultiLiveCellPhone.UpdateJacket(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MusicInfoContent.SetMusicData(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
        goto B96;

    B40:
        UnresolvedCall();
        goto B96;

    B41:
        UnresolvedCall();
        goto B96;

    B42:
        UnresolvedCall();
        goto B96;

    B43:
        UnresolvedCall();
        goto B96;

    B44:
        UnresolvedCall();
        goto B96;

    B45:
        UnresolvedCall();
        goto B96;

    B46:
        UnresolvedCall();
        goto B96;

    B47:
        UnresolvedCall();
        goto B96;

    B48:
        UnresolvedCall();
        goto B96;

    B49:
        UnresolvedCall();
        goto B96;

    B50:
        UnresolvedCall();
        goto B96;

    B51:
        UnresolvedCall();
        goto B96;

    B52:
        UnresolvedCall();
        goto B96;

    B53:
        UnresolvedCall();
        goto B96;

    B54:
        UnresolvedCall();
        goto B96;

    B55:
        UnresolvedCall();
        goto B96;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        CP.LogUtility.LogException(/* … */);
        goto B38;

    B95:
        UnresolvedCall();
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickLiveSettingsButton()
    {
        // Generated implementations: 1, 84 bytes total.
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
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        OptionDialog.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void OnClickPrepare()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B9:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B23;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x0 == 0) goto B23;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToSelectDifficulty(/* … */);
        goto B25;

    B17:
        if (x0 == 0) goto B23;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToReadyToLive(/* … */);

    B25:
        ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay(/* … */);

    B8:
        return;

    B23:
        UnresolvedCall();
    }

    private void OnCountEnd()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        if (ArmCondition.EQ) goto B14;
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToReadyToLive(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay(/* … */);
        if (x8 == 0) goto B15;
        _ = ClientConfig.MultiLive.AutoDisconnectTime;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        MultiLive.MultiLiveRoomBase.StartDisconnectCountDownTimer(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnDissolutionParty()
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.HandleError);
    }

    private void OnErrorDisconnected()
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.HandleError);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B6:
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2f
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerHeader.set_EnableButton(/* … */);

    B13:
        if (x0 == 0) goto B19;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.RemoveScreen(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B19:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedConfig(/* … */);
        if (w8 == 0) goto B10;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x30
        if (ArmCondition.EQ) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B12;
        OutGameController.PlayBgm(/* … */);

    B8:
        return;

    B24:
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedConfig(/* … */);
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        goto B19;
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogException);

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnExpiredLimitedTimeMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        UI.BoostRecoveryDialog.CancelBoostRecoveryDialog(/* … */);
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.RemoveScreen(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        MultiLive.MultiLiveRoomMatchingController.LeaveRoom(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.TransitionMultiRoomSelect);

    B10:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.StartCountDown(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnFinishedDownloadError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CheerfulCarnival.MultiplayControllerBase<object>.InvokeDisconnectError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.CloseDialog);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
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
        if (x0 == 0) goto B17;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.SetupView(/* … */);
        return;

    B17:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogException);

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnPlayerReadyFinal(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B26;
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;
        if (x21 == 0) goto B24;
        goto B10;

    B28:
        if (x8 == 0) goto B26;
        // cmp w21, w9
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B26;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B26;

    B24:
        // cmp w21, w8
        if (ArmCondition.LT) goto B28;

    B25:
        return;

    B31:
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);

    B9:
        if (x8 == 0) goto B26;

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B25;
        if (x8 == 0) goto B26;
        // cmp w24, w9
        if (ArmCondition.HS) goto B27;
        if (x22 == 0) goto B26;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        System.String.ToUpper(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        // cmp w24, w9
        if (ArmCondition.HS) goto B27;
        if (x0 != 0) goto B31;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void OnPlayerSelectDifficulty(Player player, MusicDifficulty difficulty)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B19;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        if (x8 == 0) goto B32;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
        UnresolvedCall();
    }

    private void OnPlayerSelectDifficulty(string userId)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B9;

    B3:
        // cmp w23, w8
        if (ArmCondition.GE) goto B10;
        if (x8 == 0) goto B9;
        // cmp w23, w9
        if (ArmCondition.HS) goto B15;
        if (x21 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (x8 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        if (x8 == 0) goto B9;
        // cmp w23, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MultiLiveFinalConfirmationPlayerCell.Setup);

    B15:
        UnresolvedCall();
    }

    private void OnPlayerStatusChanged(string userId)
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay);
    }

    private void OnPlayerStatusChanged(string userId, MultiLivePlayerProperty.Status status)
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay);
    }

    private void OnReadyFinalAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        ScreenLayerMultiLiveFinalConfirmation.CloseDialog(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MultiLiveRoomBase.StopCountDownTimer(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToLoading(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B31;
        MusicUtility.CheckLimitedTimeMusicExpiredAndShowDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B16:
        return;

    B31:
        UnresolvedCall();
        MusicUtility.CheckLimitedTimeMusicExpiredAndShowDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        CollaborationModeToggle.SwitchIsTouchable(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveFinalConfirmationPlayerCell.PlayScreenInTween(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    private void OnSelectDifficulty(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B15;
        MultiFinalConfirmButtonContent.SetMusicData(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        DifficultySelectContent.SelectDifficulty(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnUpdateCountDownTimer(int sec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMultiLiveCountDown.SetTimeDisplay);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        if (w9 != 0) goto B15;
        if (x20 == 0) goto B17;
        if (x9 == 0) goto B17;

    B15:
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

    private void SetPartyInfo(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;

    B3:
        if (x21 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B6:
        if (x8 == 0) goto B37;
        // cmp w23, w9
        if (ArmCondition.HS) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B37;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        // cmp w0, #6
        if (x8 == 0) goto B37;
        // cmp w23, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B37;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);
        // cmp w9, w8
        if (ArmCondition.LT) goto B6;
        if (x8 != 0) goto B28;
        goto B37;

    B17:
        if (x8 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;

    B20:
        // cmp x23, x8
        if (ArmCondition.GE) goto B3;
        UnresolvedCall();
        CallConstructor<MultiLiveFinalConfirmationPlayerCell.ViewData>(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x27 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        // cmp x23, x8
        if (ArmCondition.HS) goto B39;
        UnresolvedCall();
        if (x8 != 0) goto B20;
        goto B37;

    B27:
        if (x8 == 0) goto B37;

    B28:

    B29:
        // cmp w23, w8
        if (ArmCondition.GE) goto B38;
        if (x8 == 0) goto B37;
        // cmp w23, w9
        if (ArmCondition.HS) goto B39;
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B37;
        // cmp w23, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B37;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);
        if (x8 != 0) goto B29;

    B37:
        UnresolvedCall();

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B21;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B8:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private void SetupStampScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerStamp.SetStampSize);

    B9:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B78;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x0 == 0) goto B78;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.SetPartyInfo(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.UpdateStampPoint(/* … */);
        if (x8 == 0) goto B78;

    B15:
        // cmp w21, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B78;
        MultiLiveFinalConfirmationPlayerCell.SetPreparingReferenceTween(/* … */);
        if (x8 != 0) goto B15;

    B78:
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B78;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.SetPartyInfo);

    B21:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x21 == 0) goto B78;
        // cmp w0, #0
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.FirstSelectFromSaveDataDifficulty(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B78;
        goto B39;

    B35:
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B78;

    B39:
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        if (x21 == 0) goto B78;
        UnresolvedCall();

    B44:
        if (x20 == 0) goto B78;
        _ = MasterMusicAllModel.Id;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MasterMusicVocalModel.Id;
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x21 == 0) goto B78;
        ScreenLayerMultiLiveCellPhone.SetupFinalConfirm(/* … */);
        if (x0 == 0) goto B78;
        OriginalMemberButton.RemoveIcon(/* … */);
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        UnityEngine.GameObject.SetActive(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B78;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w8 == 0) goto B59;
        if (x0 == 0) goto B78;
        OriginalMemberButton.SetIcon(/* … */);
        goto B62;

    B59:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        UnityEngine.GameObject.SetActive(/* … */);

    B62:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B67;
        if (x0 == 0) goto B78;
        OriginalMemberButton.set_IsCheckOn(/* … */);

    B67:
        if (x0 == 0) goto B78;
        LiveModeButton.SetupLiveMode(/* … */);
        if (x0 == 0) goto B78;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B71;
        Multiplay.MultiLiveUtility.GetCurrentMusicBundleName(/* … */);
        UnresolvedCall();

    B71:
        ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay(/* … */);
        if (x19 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;

    B74:
        if (x0 == 0) goto B78;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B74;

    B76:
        return;
    }

    private void ShowChangeVocalDialog()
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
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B12;
        ChangeVocalSubWindowDialog.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ShowMultiLiveLoading()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerHeader.HideScreen(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private void TransitionLoading()
    {
        // Async MoveNext: 2568 bytes, 198 blocks, 64 conditional branches.
        // Async call: CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.LiveBootDataBase.SetLiveMode x1
        // Async call: Sekai.LiveModeButton.SaveChanges x1
        // Async call: Sekai.MasterMusicVocalModel.get_Id x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.GetPartyMembers x2
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsHiddenPlayerInfo x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsTournamentScoreCalculate x1
        // Async call: Sekai.MultiLiveBootData..ctor x1
        // Async call: Sekai.MultiLiveFinalConfirmationPlayerCell.PlayScreenOutTween x1
        // Async call: Sekai.Multiplay.MultiLivePartyInfo..ctor x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.CreateFormationDatas x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.GetLiveType x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.HideCountDown x1
        // Async call: Sekai.MusicCollaborationUtility.GetMusicCollaborationModeState x1
        // Async call: Sekai.OriginalMemberButton.get_IsCheckOn x2
        // Async call: Sekai.ScreenLayerMultiLiveFinalConfirmation.SaveSelectedConfig x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.HonorMissionDataService.StampUseHistory x1
        // Async call: Sekai.Service.MultiLiveDataService.LoadComboCutin x1
        // Async call: Sekai.UI.BoostRecoveryDialog.CancelBoostRecoveryDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Generated implementations: 2, 2580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdatePrepareDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.Int64.ToString(/* … */);
        if (x20 == 0) goto B16;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        // cmp w0, #6
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiFinalConfirmButtonContent.SwitchButtonState(/* … */);
        // cmp w20, #6
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B16;
        TailCall(Sekai.DifficultySelectContent.ConfirmDifficulty);

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.DifficultySelectContent.SelectDifficulty);

    B16:
        UnresolvedCall();
    }

    private void UpdateStampPoint(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        ScreenLayerStamp.SetStampSize(/* … */);
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B19;
        // cmp w24, w9
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B20;
        ScreenLayerStamp.RegisterRect(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public ScreenLayerMultiLiveFinalConfirmation.DataShip get_DataShipSetting()
    {
        return Result();
    }

    public void set_DataShipSetting(ScreenLayerMultiLiveFinalConfirmation.DataShip value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
