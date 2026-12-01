// Sekai.ScreenLayerFreeLiveFinalConfirmation
namespace Sekai;

class ScreenLayerFreeLiveFinalConfirmation
{
    public ScreenLayerFreeLiveFinalConfirmation()
    {
        TailCall(Sekai.ScreenLayerDeckEditBase..ctor);
    }

    private bool CanPlayAreaBGM(MenuScreenType nextType)
    {
        // cmp w1, #0xf
        // cmp w8, w1
        // ccmp w9, w1, #4, ne
        return Result();
    }

    private void CancelChangeUIScreen()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void CancelLive()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B5:
        UnresolvedCall();
    }

    private void CheckLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B35;
        _ = AutoLiveToggle.IsAuto;
        if (w0 == 0) goto B7;
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (w0 == 0) goto B27;

    B7:
        if (x0 == 0) goto B35;
        _ = DeckListEditController.CurrentDeckData;
        if (x0 == 0) goto B35;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = EventUtility.DisplayableWorldBloomEvent;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B35;
        DeckListEditController.IsDifferentLeader(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B35;
        _ = DeckListEditController.CurrentSupportDeckData;
        if (x0 == 0) goto B35;
        SupportDeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B16:
        if (x0 == 0) goto B35;
        DeckListEditController.IsValidCurrentDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ConfirmEnableSaveDeck);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B35;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B33:
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ShowConfirmRemoveSupportDeckMemberDialog);

    B34:
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ShowConfirmChangeLeaderDialog);

    B35:
        UnresolvedCall();
    }

    private void ConfirmEnableSaveDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B8;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.DeckUtility.ShowNotSavedDeckDialog);

    B7:
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.StartLive);

    B8:
        UnresolvedCall();
    }

    protected override void CreateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B41;

    B4:
        if (x8 == 0) goto B41;
        // cmp w22, w8
        if (ArmCondition.GE) goto B34;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B41;
        if (x20 == 0) goto B22;

    B14:
        if (x8 == 0) goto B41;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp x21, x8
        if (ArmCondition.GE) goto B27;
        // cmp x21, x8
        if (ArmCondition.HS) goto B39;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 != 0) goto B14;
        goto B41;

    B22:
        if (x8 == 0) goto B41;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp w8, #0
        if (ArmCondition.GT) goto B41;

    B27:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B41;
        DeckView.DeckData.GetConvertedDeckId(/* … */);
        if (x21 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 != 0) goto B4;

    B41:
        UnresolvedCall();

    B34:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x0 == 0) goto B38;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B41;
        DeckListEditController.CreateSupportDeckData(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    protected override TotalPowerDataModel CreateTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    private UniTask<bool> ExecuteAPIInternalAsync<T1, T2>(APICaller<T1, T2> api, Action<APICore<T1, T2>> onFinish, Action onSuccess, APICoreParam.ApiErrorHandlingMessageChangeHandler errorHandler)
    {
        if (x8 != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Color GetConsecutiveAutoLiveSpriteColor(bool isConsecutiveAutoLive)
    {
        // cmp w1, #0
        TailCall(Sekai.PaletteUtility.GetColor);
    }

    private LiveSettingData.LiveModeType GetLiveMode()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveModeButton.SaveChanges);

    B5:
        UnresolvedCall();
    }

    private void InitializeFormation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        // cmp w8, #5
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B20;
        _ = MasterMusicModel.DancerCount;
        if (x8 == 0) goto B20;
        goto B11;

    B9:
        DeckDanceFormationCell.SetFormationPoint(/* … */);

    B10:
        if (x8 == 0) goto B20;

    B11:
        // cmp w21, w9
        if (ArmCondition.GE) goto B32;
        if (x0 == 0) goto B20;
        DeckDanceFormationCell.SetDancerCount(/* … */);
        if (x8 == 0) goto B20;
        // cmp w21, w9
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B20;
        // cmp w21, w20
        DeckDanceFormationCell.SetJoin(/* … */);
        // cmp w21, w20
        if (ArmCondition.GE) goto B10;
        if (x8 == 0) goto B20;
        // cmp w21, w9
        if (ArmCondition.HS) goto B33;
        if (x0 != 0) goto B9;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B25:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B28:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 != 0) goto B7;

    B3:
        AutoLiveUtility.IsCreatedConsecutiveAutoLiveData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B11;
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B12:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x20 == 0) goto B27;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = MasterMusicVocalModel.Id;
        ScreenLayerFreeLiveFinalConfirmation.SetupVocalBgm(/* … */);

    B17:
        ScreenLayerFreeLiveFinalConfirmation.SetupVocalView(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        ScreenLayerFreeLiveCellPhone.MusicSelectData.Update(/* … */);
        if (x0 == 0) goto B27;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        SoloLiveTransitionEffectContent.PlayButtonEffect(/* … */);
        AutoLiveUtility.IsCreatedConsecutiveAutoLiveData(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B23:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(Sekai.LiveModeButton.SetupLiveMode);

    B27:
        UnresolvedCall();
    }

    private void OnAutoLiveToggleOff()
    {
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B3:
        UnresolvedCall();
    }

    private void OnAutoLiveToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerDeckEditBase.OnBoot);

    B5:
        UnresolvedCall();
    }

    private void OnChangeOriginalMv(bool isOn)
    {
        return;
    }

    private void OnChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x20 == 0) goto B11;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        ScreenLayerFreeLiveCellPhone.MusicSelectData.Update(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B11;
        MusicSettingDataList.SaveToStorage(/* … */);
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private void OnCheckedNoteSpeed()
    {
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.CheckLive);
    }

    private void OnClickCancelNotSavedDeckDialog()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B10:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B7:
        UnresolvedCall();
    }

    public void OnClickChangeFormation()
    {
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ShowDanceFormationDialog);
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
        if (x21 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B9;
        TailCall(Sekai.ChangeVocalSubWindowDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public void OnClickConsecutiveAutoLiveButton()
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.AutoLiveUtility.ShowConsecutiveAutoLiveSettingDialog);
    }

    private void OnClickDanceFormatinlDialogOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B6;
        DeckView.DeckData.ConvertDeckIndexToDeckId(/* … */);
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.UpdateFormationPoint(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void OnClickLiveSettingsButton()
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
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.OptionDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickOKNotSavedDeckDialog()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.StartLive);

    B2:
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.StartChangeUIScreen);
    }

    public void OnClickStart()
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
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.LiveNoteSpeedDialog.Setup);

    B9:
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.CheckLive);

    B10:
        UnresolvedCall();
    }

    private void OnConfirmedRemoveSupportDeckMember()
    {
        if (x20 == 0) goto B2;
        _ = DeckListEditController.CurrentDeckData;
        DeckListEditController.RemoveSupportDeckMemberIfNeeded(/* … */);
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ConfirmEnableSaveDeck);

    B2:
        UnresolvedCall();
    }

    private void OnConfirmedRemovedAllSupportDeckMember()
    {
        if (x0 == 0) goto B2;
        DeckListEditController.ResetSupportDeckData(/* … */);
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ConfirmEnableSaveDeck);

    B2:
        UnresolvedCall();
    }

    private void OnConfirmedToDeckEdit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        SoloLiveTransitionEffectContent.PlayButtonEffect(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B10:
        UnresolvedCall();
    }

    private void OnDownloadError()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B5:
        UnresolvedCall();
    }

    protected override void OnEventSetDeck()
    {
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.UpdateFormation);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        ScreenLayerDeckEditBase.OnExitStart(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UserDataManager.remove_OnUpdateUserInformation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.RemoveCellPhoneIfNeeded);

    B12:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayer.OnExited(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.SaveSelectedConfig(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x11
        if (ArmCondition.EQ) goto B7;
        // cmp w20, #0xf
        if (ArmCondition.NE) goto B8;

    B7:
        ScreenLayerDeckEditBase.DisposeCacheLoadAssetBundleMasterCard(/* … */);

    B8:
        // cmp w20, #0xf
        // cmp w9, w20
        if (ArmCondition.EQ) goto B21;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B19;
        OutGameController.PlayBgm(/* … */);

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        return;

    B19:
        UnresolvedCall();
    }

    private void OnFinishLiveAPI(LiveSettingData.LiveModeType liveMode, APICore<UserLiveRequest, UserLive> apiCore)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B111;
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
        UnresolvedCall();
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveFinalConfirmation.<>c__DisplayClass82_0>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        if (x21 == 0) goto B77;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x22 == 0) goto B77;
        UserDataManager.UpdateUserEventBreakTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        _ = TutorialManager.IsTutorial;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w24 == 0) goto B106;
        if (x8 == 0) goto B77;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B77;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<TutorialLiveBootData>(/* … */);
        if (x23 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x23 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        if (x22 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x0 == 0) goto B77;
        LiveBootDataBase.SetLiveMode(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 != 0) goto B118;
        goto B71;

    B80:
        if (x8 == 0) goto B77;
        MusicCollaborationUtility.IsCollaborationMusicOutOfTermError(/* … */);
        if (w0 == 0) goto B113;
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        SoloLiveTransitionEffectContent.PlayButtonEffect(/* … */);
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);
        AutoLiveUtility.RemoveConsecutiveAutoLiveFrontScreen(/* … */);
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B77;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B113:
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        LiveUtility.IsNotPublishMusicError(/* … */);
        UnresolvedCall();
        if (w22 == 0) goto B74;
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(Sekai.LiveUtility.OpenNotPublishMusicErrorDialog);

    B106:
        if (x8 == 0) goto B77;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B77;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        MusicCollaborationUtility.GetMusicCollaborationModeState(/* … */);
        UnresolvedCall();
        CallConstructor<FreeLiveBootData>(/* … */);
        if (x23 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B77;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x23 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        if (x22 == 0) goto B77;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x0 == 0) goto B77;
        LiveBootDataBase.SetLiveMode(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();

    B117:
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B77;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B54;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B77;
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B54:
        ScreenLayerFreeLiveFinalConfirmation.SaveSelectedConfig(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        AdjustManager.TrackEvent(/* … */);
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B71;

    B118:
        // cmp w8, #1
        if (ArmCondition.NE) goto B71;
        AutoLiveUtility.SaveConsecutiveAutoLiveData(/* … */);

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();

    B120:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B74:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        TailCall(Sekai.LiveUtility.OpenStartLiveAPIErrorRetryCancelDialog);

    B77:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.OnFinishStartAnimation(/* … */);
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        AutoLiveUtility.IsExistAutoLiveFrontScreen(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.AutoLiveUtility.ExecuteOrWaitForResume);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = ClientConfig.FreeLive.TutorialSlideShowLevel;
        // cmp w19, w0
        if (ArmCondition.GE) goto B10;
        return;

    B10:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B11:
        UnresolvedCall();
    }

    private void OnFinishedAPI(APICoreParam param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x1 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B14;
        if (ArmCondition.EQ) goto B15;
        if (x8 == 0) goto B9;

    B6:
        TailJumpIndirect(x2);

    B14:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B15:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnFinishedPreChangeUIScreenAPI(APICoreParam param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x19 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B21;
        // cmp w9, #0xf
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B20:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B21:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B16:
        UnresolvedCall();
    }

    private void OnFinishedPreLiveAPI(APICoreParam param)
    {
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.StartLive);

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B9:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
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

    B59:
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B58;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.AddScreen(/* … */);

    B11:
        if (w9 == 0) goto B15;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B25;

    B15:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B19:
        if (x0 == 0) goto B58;
        DeckEditCardSelector.Initialize(/* … */);
        goto B25;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x0 == 0) goto B58;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B58;
        DeckEditCardSelector.CloseImmediate(/* … */);

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B58;
        if (x0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B58;
        if (x0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B58;
        if (x0 == 0) goto B58;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B58;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        SoloLiveTransitionEffectContent.PlayButtonEffect(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B58;
        UserDataManager.add_OnUpdateUserInformation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x20 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B46;
        // cmp x9, x1
        if (ArmCondition.NE) goto B45;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B47;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        if (w8 == 0) goto B55;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B56;
        goto B57;

    B55:

    B56:

    B57:
        TailJumpIndirect(x2);

    B58:
        UnresolvedCall();
    }

    private void OnLastAPIBackResponceShowDanceFormationDialog(APICoreParam param)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.ShowDanceFormationDialog);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayer.OnScreenStart);
    }

    private void OnUpdateUserData(UserInformationModel information)
    {
        ScreenLayerFreeLiveFinalConfirmation.UpdateConsumedLiveBoost(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.AutoLiveToggle.Setup);

    B2:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerDeckEditBase.OnWillExit(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerDeckEditBase.OnWillExit(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x59
        if (ArmCondition.EQ) goto B8;
        // cmp w0, #0xf
        if (ArmCondition.NE) goto B13;

    B8:
        ScreenLayer.ScreenWillExitDone(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B15;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.DeckUtility.ShowNotSavedDeckDialog);

    B13:
        return;

    B14:
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.StartChangeUIScreen);

    B15:
        UnresolvedCall();
    }

    protected override void PreOpenHeader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        ScreenLayerDeckEditBase.ExecuteEditAPI(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTask<bool> PutDeckAPI(PutUserDeckRequest putUserDeckRequest, Action onSuccessCallback)
    {
        // Async MoveNext: 808 bytes, 30 blocks, 9 conditional branches.
        // Async call: Sekai.DeckListEditController.CreatePutUserDeckAPI x1
        // Async call: Sekai.ScreenLayerFreeLiveFinalConfirmation.ExecuteAPIInternalAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 900 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private void RemoveCellPhoneIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B13;
        // cmp w0, #0x102
        if (ArmCondition.EQ) goto B13;
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x8 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void SetAutoLiveView()
    {
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B3:
        UnresolvedCall();
    }

    protected override void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.SetCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetConsecutiveAutoLiveView(bool isConsecutiveAutoLive)
    {
        // cmp w1, #0
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        if ((w20 & (1UL << 0)) == 0) goto B5;
        if (x21 == 0) goto B8;
        LiveModeButton.SelectLiveMode(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.LiveModeButton.SetChangeButtonEnabled);

    B5:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x21 == 0) goto B8;
        TailCall(Sekai.LiveModeButton.SelectLiveMode);

    B8:
        UnresolvedCall();
    }

    public void SetData(ScreenLayerFreeLiveFinalConfirmation.DataShip data)
    {
        TailCall(Unresolved);
    }

    protected override void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.SetupView(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.InitializeFormation(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        LiveModeButton.SetupLiveMode(/* … */);
        if (x0 == 0) goto B15;
        AutoLiveToggle.Setup(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x21 == 0) goto B15;
        OutGameBGMController.LoadAndPlayAsync(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.UpdateConsumedLiveBoost(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.UpdateConsecutiveAutoLiveButton(/* … */);
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.SetupVocalView);

    B15:
        UnresolvedCall();
    }

    private void SetupVocalBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B11:
        UnresolvedCall();
    }

    private void SetupVocalView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        OriginalMemberButton.RemoveIcon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B25;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 == 0) goto B14;
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B25;
        OriginalMemberButton.SetIcon(/* … */);
        goto B18;

    B14:
        UnresolvedCall();
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 != 0) goto B12;

    B15:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B24;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B25;
        OriginalMemberButton.set_IsCheckOn(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void ShowConfirmChangeLeaderDialog()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ShowMultiButtonDialog<object>);

    B7:
        UnresolvedCall();
    }

    private void ShowConfirmRemoveSupportDeckMemberDialog()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ShowMultiButtonDialog<object>);

    B7:
        UnresolvedCall();
    }

    private void ShowDanceFormationDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B14;
        DeckView.DeckData.ConvertDeckIndexToDeckId(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B14;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B14;
        if (x23 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B14;
        DanceFormationDialog.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void StartChangeUIScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerDeckEditBase.ExecuteEditAPI(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B4;
        return;

    B4:
        ScreenLayer.ScreenWillExitDone(/* … */);
        return;
    }

    private void StartLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        LiveModeButton.SaveChanges(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListData;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B8;
        if (x21 == 0) goto B8;
        ScreenLayerDeckEditBase.ExecuteEditAPI(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        return;

    B7:
        ScreenLayerFreeLiveFinalConfirmation.TransitionLive(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    protected override void SwapMember(DeckView.DeckData deckData, CardDeckCutOutViewDataBase data, int editMemberIndex)
    {
        TailCall(Sekai.ScreenLayerDeckEditBase.SwapMember);
    }

    private void TransitionLive(LiveSettingData.LiveModeType liveMode)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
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

    B21:
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveFinalConfirmation.<>c__DisplayClass81_0>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        _ = MasterMusicDifficultyModel.Id;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B18;
        _ = AutoLiveToggle.IsAuto;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        LiveUtility.GetMusicCategoryByLiveMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x27 == 0) goto B18;
        UserDataManager.set_LiveBeforeBoost(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserLiveAPI>(/* … */);
        if (x0 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.PlayTapEffect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        MusicCollaborationUtility.CreateCollaborationMusicOutOfTermErrorHandler(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.ExecuteAPIInternalAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void TransitionLiveLoading()
    {
        // Async MoveNext: 1172 bytes, 74 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ScreenLayerFreeLiveCellPhone.PlayTransitionEffect x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action..ctor x1
        // Generated implementations: 2, 1184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdateAutoLiveToggle()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AutoLiveToggle.Setup);

    B5:
        UnresolvedCall();
    }

    private void UpdateConsecutiveAutoLiveButton()
    {
        AutoLiveUtility.IsCreatedConsecutiveAutoLiveData(/* … */);
        ScreenLayerFreeLiveFinalConfirmation.SetConsecutiveAutoLiveView(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        AutoLiveUtility.GetAutoLiveRemainingCount(/* … */);
        if (w0 == 0) goto B5;
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x8 != 0) goto B12;
        goto B19;

    B5:
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        LiveModeButton.RefreshChangeButtonEnabled(/* … */);
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (w0 != 0) goto B3;

    B9:
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        LiveModeButton.RefreshChangeButtonEnabled(/* … */);
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);
        if (x8 == 0) goto B19;

    B12:
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B15;
        return;

    B15:
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B19:
        UnresolvedCall();
    }

    private void UpdateConsumedLiveBoost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B5:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        Utility.UserDataUtility.GetBoostCount(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        UI.CustomText.SetWordingText(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateFormation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        // cmp w8, #5
        if (ArmCondition.NE) goto B11;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B22;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B22;
        if (x21 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B22;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.ScreenLayerFreeLiveFinalConfirmation.UpdateFormationPoint);

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B15:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateFormationPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B26;
        _ = MasterMusicModel.DancerCount;
        if (x8 == 0) goto B26;
        goto B8;

    B24:
        DeckDanceFormationCell.SetFormationPoint(/* … */);

    B7:
        if (x8 == 0) goto B26;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B21;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B26;
        DeckView.DeckData.ConvertDeckIndexToDeckId(/* … */);
        if (x21 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        // cmp w22, w9
        if (ArmCondition.HS) goto B22;
        if (x9 == 0) goto B26;
        // cmp w22, w10
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B26;
        // cmp w21, w20
        DeckDanceFormationCell.SetJoin(/* … */);
        // cmp w21, w20
        if (ArmCondition.GE) goto B7;
        if (x8 == 0) goto B26;
        // cmp w22, w9
        if (ArmCondition.HS) goto B22;
        if (x0 != 0) goto B24;

    B26:
        UnresolvedCall();

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    protected virtual void UpdateSelectedDataDisplay()
    {
        ScreenLayerFreeLiveFinalConfirmation.SetupVocalBgm(/* … */);
        if (x0 == 0) goto B4;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B4:
        UnresolvedCall();
    }

    protected override void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.UpdateView(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B11:
        UnresolvedCall();
    }

    protected override Nullable<LivePlayMode> get_LivePlayMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
