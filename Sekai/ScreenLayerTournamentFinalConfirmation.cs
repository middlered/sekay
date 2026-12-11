// Sekai.ScreenLayerTournamentFinalConfirmation
namespace Sekai;

class ScreenLayerTournamentFinalConfirmation
{
    public ScreenLayerTournamentFinalConfirmation()
    {
        TailCall(Sekai.ScreenLayerDeckEditBase..ctor);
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
        if (x0 == 0) goto B3;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B3:
        UnresolvedCall();
    }

    private void CheckLive()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B37;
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

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetActivePreliminaryTournament(/* … */);
        if (x0 == 0) goto B17;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B35;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B35;
        if (x20 == 0) goto B35;
        // cmp w8, w9
        if (ArmCondition.HS) goto B36;
        if (x0 == 0) goto B35;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if (w0 == 0) goto B28;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B35;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if (w0 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.DeckUtility.ShowNotSavedDeckDialog);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x24 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B25:
        if (x20 == 0) goto B35;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 != 0) goto B32;
        goto B35;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B35;

    B32:
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B35;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B34:
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.StartLive);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    protected override void CreateData()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B4:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B48;

    B6:
        if (x8 == 0) goto B48;
        // cmp w25, w8
        if (ArmCondition.GE) goto B49;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w25, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B48;
        if (x23 == 0) goto B37;
        goto B17;

    B53:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B16:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B48;

    B17:
        if (x8 == 0) goto B48;
        // cmp w25, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w26, w8
        if (ArmCondition.GE) goto B42;
        // cmp w26, w8
        if (ArmCondition.HS) goto B50;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w25, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w26, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        if (x24 == 0) goto B16;
        if (x0 == 0) goto B48;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 != 0) goto B53;
        goto B48;

    B37:
        if (x8 == 0) goto B48;
        // cmp w25, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w8, #0
        if (ArmCondition.GT) goto B48;

    B42:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w25, w9
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B48;
        DeckView.DeckData.GetConvertedDeckId(/* … */);
        if (x24 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 != 0) goto B6;

    B48:
        UnresolvedCall();

    B49:
        return;

    B50:
        UnresolvedCall();
    }

    protected override TotalPowerDataModel CreateTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    private void ExecuteAPIInternalAsync<T1, T2>(APICaller<T1, T2> api, Action<APICore<T1, T2>> onFinish)
    {
        if (x8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ExecuteEditAPI(bool checkChangedMainDeck)
    {
        // Generated implementations: 1, 60 bytes total.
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<Service.DeckEditDataService>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B57;
        goto B12;

    B60:
        DeckView.DeckData.GetConvertedUserDeck(/* … */);
        UnresolvedCall();
        CallConstructor<UserDeckUpdate>(/* … */);
        if (x0 != 0) goto B10;
        goto B57;

    B12:
        if (x8 == 0) goto B57;
        // cmp x28, x8
        if (ArmCondition.GE) goto B44;
        UnresolvedCall();
        CallConstructor<ScreenLayerTournamentFinalConfirmation.<>c__DisplayClass74_0>(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        // cmp x28, x9
        if (ArmCondition.HS) goto B58;
        if (x24 == 0) goto B57;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B28;
        if (x0 == 0) goto B57;
        DeckView.DeckData.IsSameUserDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (x0 == 0) goto B57;
        DeckView.DeckData.EnabledSaveDeck(/* … */);
        if (w0 == 0) goto B63;
        if (x0 == 0) goto B57;
        DeckView.DeckData.GetConvertedUserDeck(/* … */);
        if (x0 == 0) goto B57;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        UnresolvedCall();
        CallConstructor<UserDeckUpdate>(/* … */);
        if (x0 == 0) goto B57;

    B10:
        UnresolvedCall();

    B63:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 != 0) goto B12;
        goto B57;

    B28:
        if (x0 == 0) goto B57;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (x0 == 0) goto B57;
        DeckView.DeckData.EnabledSaveDeck(/* … */);
        if (w0 == 0) goto B63;
        if (x0 != 0) goto B60;
        goto B57;

    B34:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        UnresolvedCall();
        if (x19 == 0) goto B57;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B59;

    B40:
        if (w8 == 0) goto B58;
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        goto B56;

    B44:
        if (w8 == 0) goto B51;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B57;
        DeckView.DeckData.ConvertDeckIndexToDeckId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        // cmp w20, w8
        if (ArmCondition.EQ) goto B51;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B51:
        UnresolvedCall();
        CallConstructor<PutUserDeckRequest>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B57;
        UnresolvedCall();
        if (x21 == 0) goto B57;
        Service.DeckEditDataService.IsValidRequest(/* … */);
        if (w0 == 0) goto B56;
        Service.DeckEditDataService.CreatePutUserDeckAPI(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerTournamentFinalConfirmation.ExecuteAPIInternalAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B56:
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetConsumedBoostCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        CP.MathUtility.ClampMax(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;
        goto B14;
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogException(/* … */);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B12:
        if (x20 == 0) goto B14;
        UserDataManager.set_LiveBeforeBoost(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B10;
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B11:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x20 == 0) goto B23;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        ScreenLayerTournamentFinalConfirmation.SetupVocalBgm(/* … */);

    B14:
        ScreenLayerTournamentFinalConfirmation.SetupVocalView(/* … */);

    B15:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        LiveModeButton.SetupLiveMode(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        ScreenLayerFreeLiveCellPhone.MusicSelectData.Update(/* … */);
        if (x0 == 0) goto B23;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B23:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerDeckEditBase.ApplyMemorializationPublishBaseTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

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
        if (x0 == 0) goto B13;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x20 == 0) goto B13;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        ScreenLayerTournamentFinalConfirmation.DataShip.SetMusicVocalId(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B13;
        MusicSettingDataList.SaveToStorage(/* … */);
        ScreenLayerTournamentFinalConfirmation.SetupVocalBgm(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        ScreenLayerFreeLiveCellPhone.MusicSelectData.Update(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerFreeLiveCellPhone.PlayButtonEffect(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.LiveModeButton.SetupLiveMode);

    B13:
        UnresolvedCall();
    }

    private void OnCheckedNoteSpeed()
    {
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.CheckLive);
    }

    private void OnClickCancelNotSavedDeckDialog()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B5;
        ScreenLayerFreeLiveCellPhone.StopAllEffect(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B8:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B5:
        UnresolvedCall();
    }

    private void OnClickCard(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B9;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B9;
        if (x21 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.HS) goto B10;
        UnresolvedCall();
        CallConstructor<DeckEditCardSelectViewModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeckEditCardSelector.Open);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void OnClickChangeFormation()
    {
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.ShowDanceFormationDialog);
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
        ScreenLayerTournamentFinalConfirmation.UpdateFormationPoint(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnClickDeckEditCardSelectCell(CardDeckCutOutViewDataBase data)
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B66;
        DeckEditCardSelector.Close(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B66;
        if (x20 == 0) goto B66;
        if (x8 == 0) goto B66;
        // cmp w9, w10
        if (ArmCondition.HS) goto B67;
        if (x23 == 0) goto B66;
        if (x22 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.LT) goto B81;
        if (x9 == 0) goto B81;
        goto B13;

    B12:
        // cmp w8, w25
        if (ArmCondition.EQ) goto B81;

    B13:
        if (x26 == 0) goto B66;
        if (x10 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.NE) goto B12;
        // cmp w8, w10
        goto B19;

    B17:

    B71:
        if (x22 == 0) goto B66;

    B19:
        // cmp w27, w10
        if (ArmCondition.GE) goto B45;
        if (x24 == 0) goto B66;
        if (x10 == 0) goto B71;
        if (x11 == 0) goto B66;
        // cmp w11, w10
        // ccmp w25, w27, #4, eq
        if (ArmCondition.EQ) goto B71;
        UnresolvedCall();
        if (x8 == 0) goto B66;
        UnresolvedCall();
        if (x21 == 0) goto B66;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B28:
        if (w8 == 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B31:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B34:
        // cmp w8, #2
        if (ArmCondition.LS) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B37:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B40:
        // cmp w8, #4
        if (ArmCondition.LS) goto B67;
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B17;
        goto B71;

    B45:
        if ((w9 & (1UL << 0)) == 0) goto B58;
        if (x10 == 0) goto B48;
        // cmp w25, w9
        // ccmp w10, w8, #0, eq
        if (ArmCondition.EQ) goto B65;

    B48:
        // cmn w25, #1
        if (ArmCondition.EQ) goto B84;
        // cmp w25, w9
        if (ArmCondition.EQ) goto B84;
        // cmp w9, w8
        if (ArmCondition.HS) goto B67;
        if (x21 == 0) goto B66;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        // cmp w24, w8
        if (ArmCondition.HS) goto B67;
        UnresolvedCall();
        if (x22 == 0) goto B66;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        goto B82;

    B58:

    B81:
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B59:

    B82:
        // cmp w25, w8
        if (ArmCondition.HS) goto B67;
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B66;
        DeckListView.UpdateView(/* … */);

    B65:
        return;

    B84:
        UnresolvedCall();
        if (x0 != 0) goto B59;

    B68:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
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
        // Generated implementations: 2, 104 bytes total.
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
        DeckUtility.ShowNotSavedDeckDialog(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        ScreenLayerTournamentFinalConfirmation.ExecuteEditAPI(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnClickOKNotSavedDeckDialog()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.StartLive);

    B2:
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.StartChangeUIScreen);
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
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.CheckLive);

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

    protected override void OnEventSetDeck()
    {
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.UpdateFormation);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UserDataManager.remove_OnUpdateUserInformation(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.RemoveCellPhoneIfNeeded);

    B13:
        UnresolvedCall();
    }

    protected override void OnExited()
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
        ScreenLayerTournamentFinalConfirmation.SaveSelectedMusicData(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xcc
        if (ArmCondition.EQ) goto B47;
        // cmp w0, #0xf
        if (ArmCondition.NE) goto B54;

    B47:
        if (x0 == 0) goto B42;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B49;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B14:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B21;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x19 == 0) goto B22;
        AssetManager.Dispose(/* … */);
        goto B9;

    B20:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B57;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B58;

    B54:
        // cmp w0, #0xf
        // cmp w9, w0
        if (ArmCondition.EQ) goto B57;
        // cmp w8, w0
        if (ArmCondition.EQ) goto B57;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B42;
        OutGameController.PlayBgm(/* … */);

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        return;

    B42:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishLiveAPI(APICore<UserPreliminaryTournamentLiveStartRequest, UserPreliminaryTournamentLiveStartResponse> apiCore)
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

    B2:
        if (x20 == 0) goto B55;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B55;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B55;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<FreeLiveBootData>(/* … */);
        if (x21 == 0) goto B55;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x21 == 0) goto B55;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x21 == 0) goto B55;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x0 == 0) goto B55;
        LiveBootDataBase.SetLiveMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B27;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B55;
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B27:
        ScreenLayerTournamentFinalConfirmation.SaveSelectedMusicData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        AdjustManager.TrackEvent(/* … */);
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B43;
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        LiveUtility.IsNotPublishMusicError(/* … */);
        UnresolvedCall();
        if (w21 == 0) goto B52;
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        TailCall(Sekai.LiveUtility.OpenNotPublishMusicErrorDialog);

    B52:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        TailCall(Sekai.LiveUtility.OpenStartLiveAPIErrorRetryCancelDialog);

    B55:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        AutoLiveUtility.IsExistAutoLiveFrontScreen(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #5
        if (ArmCondition.GE) goto B10;
        return;

    B10:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B11:
        UnresolvedCall();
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
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.StartLive);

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
        if ((w8 & (1UL << 0)) != 0) goto B49;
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

    B49:
        CallIndirect(x9);
        UnresolvedCall();
        if (w9 == 0) goto B6;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B50;

    B6:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B50;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B10:
        if (x0 == 0) goto B47;
        DeckEditCardSelector.Initialize(/* … */);
        goto B50;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B13:
        if (x0 == 0) goto B47;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B47;
        DeckEditCardSelector.CloseImmediate(/* … */);

    B50:
        ScreenLayerTournamentFinalConfirmation.SetupCellphone(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B47;
        UserDataManager.add_OnUpdateUserInformation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x20 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B37;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        if (w8 == 0) goto B38;

    B24:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B47;
        DeckListView.DeckListData.UpdateData(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B47;
        DeckListView.UpdateView(/* … */);
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B47;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x21 == 0) goto B47;
        OutGameBGMController.LoadAndPlayAsync(/* … */);
        if (w8 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;
        goto B42;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B38:
        ScreenLayerTournamentFinalConfirmation.SetupView(/* … */);
        goto B42;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B40:
        if (x0 == 0) goto B47;
        DeckEditCardSelector.Initialize(/* … */);

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B47;
        TailCall(Unresolved);

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void OnLastAPIBackResponceShowDanceFormationDialog(APICoreParam param)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.ShowDanceFormationDialog);

    B4:
        return;

    B5:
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

    private void OnUpdateUserData(UserInformationModel information)
    {
        return;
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
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.StartChangeUIScreen);

    B15:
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

    public void SetData(ScreenLayerTournamentFinalConfirmation.DataShip data)
    {
        TailCall(Unresolved);
    }

    private void SetupCellphone()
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

    B2:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.AddScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickStart(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickSetting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickChangeVocal(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.PlayButtonEffect);

    B21:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.SetupView(/* … */);
        CallIndirect(x9);
        ScreenLayerTournamentFinalConfirmation.InitializeFormation(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        LiveModeButton.SetupLiveMode(/* … */);
        ScreenLayerTournamentFinalConfirmation.SetupVocalView(/* … */);
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        if (x0 == 0) goto B12;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckEditCardSelector.CloseImmediate);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B18:
        return;

    B12:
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
        if (x0 == 0) goto B24;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        OriginalMemberButton.RemoveIcon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B24;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 == 0) goto B14;
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B24;
        OriginalMemberButton.SetIcon(/* … */);
        goto B18;

    B14:
        UnresolvedCall();
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 != 0) goto B12;

    B15:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B23;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        OriginalMemberButton.set_IsCheckOn(/* … */);

    B23:
        return;

    B24:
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerTournamentFinalConfirmation.ExecuteEditAPI(/* … */);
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
        if (x0 == 0) goto B6;
        LiveModeButton.SaveChanges(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerTournamentFinalConfirmation.ExecuteEditAPI(/* … */);
        if (w8 == 0) goto B5;
        return;

    B5:
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.TransitionLive);

    B6:
        UnresolvedCall();
    }

    private void TransitionLive()
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        _ = MasterMusicDifficultyModel.Id;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        ScreenLayerTournamentFinalConfirmation.GetConsumedBoostCount(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicVocalModel.Id;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        LiveUtility.GetMusicCategoryByLiveMode(/* … */);
        if (x0 == 0) goto B14;
        ScreenLayerFreeLiveCellPhone.PlayTapEffect(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserPreliminaryTournamentLiveAPI>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerTournamentFinalConfirmation.ExecuteAPIInternalAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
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
        TailCall(Sekai.ScreenLayerTournamentFinalConfirmation.UpdateFormationPoint);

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

    // Generated implementations without a unique parent method: 4.
}
