// Sekai.ScreenLayerChallengeLiveFinalConfirm
namespace Sekai;

class ScreenLayerChallengeLiveFinalConfirm
{
    public ScreenLayerChallengeLiveFinalConfirm()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void AddCacheLoadAssetBundleMasterCard(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B8:
        UnresolvedCall();
    }

    private bool CanPlayAreaBGM(MenuScreenType nextType)
    {
        // cmp w1, #0x102
        // cmp w1, #0x46
        // cmp w1, #2
        return Result();
    }

    private void CancelLive()
    {
        if (x0 == 0) goto B3;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B3:
        UnresolvedCall();
    }

    private void CheckLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        ChallengeLiveFinalConfirmDeckView.DeckData.IsLeaderEdit(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B13;
        ScreenLayerFreeLiveCellPhone.PlayTapEffect(/* … */);
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.StartLive);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B13:
        UnresolvedCall();
    }

    private void CreateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetChallengeLiveSoloDeck(/* … */);
        CallConstructor<ChallengeLiveFinalConfirmDeckView.DeckData>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B20:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        ChallengeLiveFinalConfirmDeckView.DeckData.ToDeckViewData(/* … */);
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        goto B9;

    B8:
        if (x8 == 0) goto B19;

    B9:
        // cmp w24, w9
        if (ArmCondition.GE) goto B18;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x23 == 0) goto B8;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B8;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private TotalPowerDataModel CreateTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    private void ExecuteEditAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetChallengeLiveSoloDeck(/* … */);
        if (x0 == 0) goto B11;
        ChallengeLiveFinalConfirmDeckView.DeckData.IsSameUserDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B11:
        ChallengeLiveFinalConfirmDeckView.DeckData.IsLeaderEdit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B7:
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.PutDeckAPI);

    B8:
        UnresolvedCall();
    }

    private void ExecuteUnlockAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserOneTimeBehavior(/* … */);
        if (x0 == 0) goto B9;

    B4:
        return;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        UnresolvedCall();
        CallConstructor<PostUserChallengeLiveCharacterAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x59
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #0x46
        if (ArmCondition.NE) goto B8;

    B7:
        ScreenLayer.ScreenWillExitDone(/* … */);
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.StartChangeUIScreen);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B11;
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B15;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (x8 != 0) goto B21;
        goto B20;

    B11:
        UnresolvedCall();
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B12:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B20;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x20 == 0) goto B20;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        ScreenLayerChallengeLiveFinalConfirm.SetupVocalBgm(/* … */);

    B15:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B20;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x8 == 0) goto B20;

    B21:
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B20;
        TailCall(Sekai.LiveModeButton.SetupLiveMode);

    B20:
        UnresolvedCall();
    }

    private void OnAutoLiveToggleOff()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B5:
        UnresolvedCall();
    }

    private void OnAutoLiveToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B4:
        UnresolvedCall();
    }

    private void OnChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x20 == 0) goto B14;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B14;
        MusicSettingDataList.SaveToStorage(/* … */);
        ScreenLayerChallengeLiveFinalConfirm.SetupVocalBgm(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicVocalModel.Id;
        if (x20 == 0) goto B14;
        ScreenLayerFreeLiveCellPhone.MusicSelectData.Update(/* … */);
        if (x0 == 0) goto B14;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x0 == 0) goto B14;
        ScreenLayerFreeLiveCellPhone.PlayButtonEffect(/* … */);
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B14;
        TailCall(Sekai.LiveModeButton.SetupLiveMode);

    B14:
        UnresolvedCall();
    }

    private void OnCheckedNoteSpeed()
    {
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.CheckLive);
    }

    private void OnClickCard(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ChallengeLiveFinalConfirmDeckView.DeckData.ToDeckViewData(/* … */);
        UnresolvedCall();
        CallConstructor<ChallengeLiveDeckEditCardSelectViewModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckEditCardSelector.Open);

    B5:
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

    public void OnClickDeckEditCardSelectCell(CardDeckCutOutViewDataBase data)
    {
        if (x1 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B9:
        UnresolvedCall();
    }

    private void OnClickDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
    {
        if (x0 == 0) goto B28;
        DeckEditCardSelector.Close(/* … */);
        ChallengeLiveFinalConfirmDeckView.DeckData.ToDeckViewData(/* … */);
        if (x0 == 0) goto B28;
        if (x25 == 0) goto B28;
        if (x21 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x9 == 0) goto B21;
        goto B8;

    B34:
        // cmp w8, w23
        if (ArmCondition.EQ) goto B21;

    B8:
        if (x10 == 0) goto B28;
        if (x11 == 0) goto B34;
        // cmp w12, w11
        if (ArmCondition.NE) goto B34;
        // cmp w9, w23
        // ccmp w10, w11, #0, eq
        if (ArmCondition.EQ) goto B27;
        // cmp w9, w23
        if (ArmCondition.EQ) goto B22;
        // cmp w9, w8
        if (ArmCondition.HS) goto B29;
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        // cmp w27, w8
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        // cmp w23, w8
        if (ArmCondition.HS) goto B29;
        goto B41;

    B21:

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B30;
        // cmp w23, w8
        if (ArmCondition.HS) goto B29;

    B41:
        UnresolvedCall();
        CallConstructor<ChallengeLiveFinalConfirmDeckView.DeckData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        ChallengeLiveFinalConfirmDeckView.Setup(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickLiveSettingsButton()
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

    private ScreenLayerHeader.MenuStateType OnClickMenu()
    {
        UnresolvedCall();
        ScreenLayerChallengeLiveFinalConfirm.ExecuteEditAPI(/* … */);
        return Result();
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
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.CheckLive);

    B10:
        UnresolvedCall();
    }

    private void OnDownloadError()
    {
        if (x0 == 0) goto B3;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B3:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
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
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.RemoveCellPhoneIfNeeded);

    B12:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B46;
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

    B46:
        if (x0 == 0) goto B31;
        ChallengeLiveFinalConfirmDeckView.StopLeaderMemorialAnimationAsync(/* … */);
        if (w8 == 0) goto B49;
        if (x2 != 0) goto B53;
        goto B50;

    B49:
        UnresolvedCall();
        if (x2 != 0) goto B53;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ScreenLayerChallengeLiveFinalConfirm.SaveSelectedMusicData(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B57;
        // cmp w0, #0x102
        if (ArmCondition.EQ) goto B57;
        // cmp w0, #0x46
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B31;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B28;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x19 == 0) goto B29;
        AssetManager.Dispose(/* … */);
        goto B11;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B31;
        TailCall(Sekai.OutGameController.PlayBgm);

    B26:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B57:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishLiveAPI(APICore<UserChallengeLiveStartRequest, UserChallengeLiveStartResponse> apiCore)
    {
        // Generated implementations: 1, 124 bytes total.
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

    B2:
        if (x20 == 0) goto B44;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B14;
        goto B11;

    B7:
        if (x0 == 0) goto B44;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B44;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Cast<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x22 == 0) goto B44;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (x21 == 0) goto B44;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        ScreenLayerChallengeLiveFinalConfirm.SaveSelectedMusicData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        AdjustManager.TrackEvent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B44:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedAPI(APICoreParam param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x1 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B11;
        if (ArmCondition.EQ) goto B11;
        return;

    B11:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private void OnFinishedPreChangeUIScreenAPI(APICoreParam param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B28;
        // cmp w9, #0x46
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B25:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (x0 == 0) goto B16;
        ChallengeLiveFinalConfirmDeckView.EnableLeaderMemorialAnimation(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.ChallengeLiveFinalConfirmDeckView.UpdateLeaderMemorialAnimation);

    B28:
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
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.StartLive);

    B10:
        if (x0 == 0) goto B7;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B7:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B87;
        if (w8 == 0) goto B88;

    B86:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B89;
        goto B93;

    B87:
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
        if (w8 != 0) goto B86;

    B88:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B93;

    B89:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B60;
        DeckEditCardSelector.SetMemorializationPublishBaseTime(/* … */);

    B93:
        if (x0 == 0) goto B60;
        ChallengeLiveFinalConfirmDeckView.EnableLeaderMemorialAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x20 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B97;

    B9:
        UnresolvedCall();

    B10:

    B97:
        UnresolvedCall();
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B68;
        if (x0 == 0) goto B60;
        ChallengeLiveFinalConfirmDeckView.Setup(/* … */);
        if (w9 == 0) goto B70;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B72;

    B68:
        ScreenLayerChallengeLiveFinalConfirm.SetupView(/* … */);
        if (w9 == 0) goto B71;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B72;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B72;

    B20:
        if (x0 == 0) goto B60;
        DeckEditCardSelector.Initialize(/* … */);
        goto B72;

    B71:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B72;

    B23:
        if (x0 == 0) goto B60;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B60;
        DeckEditCardSelector.CloseImmediate(/* … */);

    B72:
        if (w9 == 0) goto B75;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B35;

    B75:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B29:
        if (x0 == 0) goto B60;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        ScreenManager.AddScreen(/* … */);

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B60;
        ScreenLayerFreeLiveCellPhone.set_OnClickStart(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B60;
        ScreenLayerFreeLiveCellPhone.set_OnClickSetting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B60;
        ScreenLayerFreeLiveCellPhone.set_OnClickChangeVocal(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = MasterMusicVocalModel.Id;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        UnresolvedCall();
        ChallengeLiveUtility.GetRemainingCount(/* … */);
        if (x0 == 0) goto B60;
        // cmp w8, #0
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x0 == 0) goto B60;
        ScreenLayerFreeLiveCellPhone.PlayButtonEffect(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x8 == 0) goto B60;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x21 == 0) goto B60;
        OutGameBGMController.LoadAndPlayAsync(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B60;
        TailCall(Unresolved);

    B60:
        UnresolvedCall();
    }

    private void OnLongPressCard(CardDeckCutOutViewDataBase data)
    {
        return;
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B23;

    B13:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (x21 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B23:
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 2152 bytes, 120 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.ChallengeLiveFinalConfirmDeckView.StopLeaderMemorialAnimationAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.String.Format x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PutDeckAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        ChallengeLiveFinalConfirmDeckView.DeckData.GetConvertedUserDeck(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserChallengeLiveSoloDeckAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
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
        // cmp w0, #0x46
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

    private void SaveSelectedMusicData()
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B5:
        UnresolvedCall();
    }

    public void SetData(ScreenLayerChallengeLiveFinalConfirm.DataShip data)
    {
        TailCall(Unresolved);
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        ScreenLayerChallengeLiveFinalConfirm.CreateData(/* … */);
        if (x9 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MasterMusicVocalModel.Id;
        if (x20 == 0) goto B13;
        LiveModeButton.SetupLiveMode(/* … */);
        if (x0 == 0) goto B13;
        ChallengeLiveFinalConfirmStageInfo.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        ChallengeLiveFinalConfirmDeckView.Setup(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.AutoLiveToggle.Setup);

    B13:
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
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private void StartChangeUIScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerChallengeLiveFinalConfirm.ExecuteEditAPI(/* … */);
        if (w8 == 0) goto B4;
        return;

    B4:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void StartLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        LiveModeButton.SaveChanges(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerChallengeLiveFinalConfirm.ExecuteEditAPI(/* … */);
        if (w8 != 0) goto B5;
        ScreenLayerChallengeLiveFinalConfirm.ExecuteUnlockAPI(/* … */);
        if (w8 == 0) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.ScreenLayerChallengeLiveFinalConfirm.TransitionLive);

    B7:
        UnresolvedCall();
    }

    private void TransitionLive()
    {
        // Generated implementations: 2, 160 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x20 == 0) goto B31;
        UserDataManager.set_LiveBeforeBoost(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B31;
        System.String.ToLower(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x1 != 0) goto B44;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Cast<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        MusicCollaborationUtility.GetMusicCollaborationModeState(/* … */);
        UnresolvedCall();
        CallConstructor<ChallengeLiveBootData>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B31;
        LiveBootDataBase.SetLiveMode(/* … */);
        if (x0 == 0) goto B31;
        _ = AutoLiveToggle.IsAuto;
        UnresolvedCall();
        CallConstructor<UserChallengeLiveStartRequest>(/* … */);
        if (x8 == 0) goto B31;
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B31;
        _ = MasterMusicDifficultyModel.Id;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = MasterMusicVocalModel.Id;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        UnresolvedCall();
        ChallengeLiveFinalConfirmDeckView.DeckData.GetConvertedUserDeck(/* … */);
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = AutoLiveToggle.IsAuto;
        UnresolvedCall();
        CallConstructor<PostUserChallengeLiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B31;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        MusicCollaborationUtility.CreateCollaborationMusicOutOfTermErrorHandler(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B31:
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

}
