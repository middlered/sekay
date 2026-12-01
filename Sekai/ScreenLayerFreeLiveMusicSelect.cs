// Sekai.ScreenLayerFreeLiveMusicSelect
namespace Sekai;

class ScreenLayerFreeLiveMusicSelect
{
    public ScreenLayerFreeLiveMusicSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.LimitedTimeMusicService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase..ctor);
    }

    private bool CheckNeedRecreateTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        // cmp w20, w0
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        // cmp w19, w0
        return Result();

    B6:
        return Result();
    }

    protected override CategoryTabType[] CreateFilteringTabDataList()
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.MyListIndexToCategoryType(/* … */);
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B8;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        goto B8;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    protected override void CreateTabData()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        ScreenLayerMusicSelectBase.ClearTabDataList(/* … */);

    B5:
        TailCall(Sekai.ScreenLayerMusicSelectBase.CreateTabData);
    }

    protected override LiveType GetLiveType()
    {
        return Result();
    }

    protected override MusicPlayType GetMusicPlayType()
    {
        return Result();
    }

    protected override MusicSelect.CellViewMode GetMusicSelectCellViewMode()
    {
        return Result();
    }

    protected override MenuScreenType GetNextUIForward()
    {
        // cmp w8, #1
        return Result();
    }

    private void HideTournamentHighScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.HideTournamentHighScore);

    B10:
        UnresolvedCall();
    }

    protected override void LoadSettingFromSaveData()
    {
        ScreenLayerMusicSelectBase.LoadSettingFromSaveData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void LoadSortFilterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FreeLiveMusicSelectSortFilterConfig>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicSelectSortFilterData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x65
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B10:
        if (x19 == 0) goto B17;

    B11:
        TailCall(Sekai.MusicSelectSortFilterData.SetFilterType);

    B12:
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B17:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 24 bytes total.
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

    B2:
        if (w8 == 0) goto B5;
        if (x19 != 0) goto B9;
        goto B12;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B53;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x65
        if (x19 == 0) goto B12;

    B9:
        // cmp w10, w9
        if (ArmCondition.LO) goto B54;
        // cmp x8, x1
        if (ArmCondition.NE) goto B54;
        if (w8 == 0) goto B55;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B53;
        ScreenManager.AddScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        // cmp w21, w0
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B39;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        // cmp w21, w0
        if (ArmCondition.NE) goto B24;

    B20:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        if (w8 == 0) goto B25;

    B21:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B26;
        goto B46;

    B23:

    B24:
        _ = PreliminaryTournamentUtility.CheckPlayableInSession;
        if (w8 != 0) goto B21;

    B25:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B46;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x21 == 0) goto B53;
        MasterDataManager.GetSpecialSeasonMusicVocals(/* … */);
        if (x0 == 0) goto B46;
        if (w9 == 0) goto B58;
        if (x21 != 0) goto B62;
        goto B59;

    B55:
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.BootArg>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B53;
        ScreenManager.AddScreen(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B39:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        // cmp w21, w0
        if (ArmCondition.EQ) goto B20;
        goto B24;

    B58:
        UnresolvedCall();
        if (x21 != 0) goto B62;

    B59:
        if (w10 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B47;

    B46:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B47:
        if (x0 == 0) goto B53;
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusicIds(/* … */);
        if (x0 == 0) goto B51;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B51:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);

    B52:
        PreliminaryTournamentUtility.CheckCurrentTournamentReleaseCondition(/* … */);
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnBoot);

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    private void OnChangeDifficulty(MusicDifficulty difficulty)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;

    B2:
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);
    }

    public override void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        ScreenLayerSoloLiveMusicSelectBase.OnClickDecide(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B23;
        goto B25;

    B14:
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.Id;
        CallConstructor<ScreenLayerTournamentFinalConfirmation.DataShip>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B23;

    B25:
        UnresolvedCall();

    B3:
        return;

    B23:
        UnresolvedCall();
    }

    private void OnClickGoToMusicShop()
    {
        ScreenLayerSoloLiveMusicSelectBase.ForceStopShuffle(/* … */);
        TailCall(Sekai.AreaUtility.TransitionMusicShop);
    }

    public void OnClickPreliminaryScoreDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x8 == 0) goto B11;
        PreliminaryTournamentUtility.GetCurrentPreliminaryTournamentResult(/* … */);
        if (x0 == 0) goto B3;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.PreliminaryTournamentHighScoreDialog.Setup);

    B3:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickShuffleButton()
    {
        if (x0 == 0) goto B2;
        TournamentModeToggle.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnClickShuffleButton);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        ScreenLayerMusicSelectBase.OnExitStart(/* … */);
        ScreenLayerFreeLiveMusicSelect.RemoveCellPhoneIfNeeded(/* … */);
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);
    }

    protected override void OnExited()
    {
        ScreenLayerSoloLiveMusicSelectBase.OnExited(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMusicSelectBase.OnFinishStartAnimation(/* … */);
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        AutoLiveUtility.IsExistAutoLiveFrontScreen(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B5:
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B18;
        goto B17;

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
        if (x0 == 0) goto B17;

    B18:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        ScreenLayerSoloLiveMusicSelectBase.OnInitComponent(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B11;
        if (x0 != 0) goto B12;
        goto B17;

    B10:
        goto B13;

    B11:
        if (x0 == 0) goto B17;

    B12:
        TournamentModeToggle.IsTournamentMode(/* … */);

    B13:
        ScreenLayerFreeLiveMusicSelect.SetupCellPhone(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B15:
        TailCall(Sekai.TournamentModeToggle.Initialize);

    B16:
        if (x20 != 0) goto B15;

    B17:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnScreenStart);
    }

    protected override void OnSelectCellCategoryTabList(CategoryTabType data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #0x10
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusicIds(/* … */);
        if (x0 == 0) goto B8;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        Service.LimitedTimeMusicService.GetMusicDifficulty(/* … */);

    B8:
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnSelectCellCategoryTabList);

    B9:
        UnresolvedCall();
    }

    private void OnTournamentModeToggleOff()
    {
        if (x0 == 0) goto B4;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.SetCurrentTournamentModeEnable(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SelectDifficulty);

    B4:
        UnresolvedCall();
    }

    private void OnTournamentModeToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetActivePreliminaryTournament(/* … */);
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B21;
        MusicViewDataBase.GetSelectedCellTournamentMusicDifficulty(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B21;
        MusicViewDataBase.IsReleased(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B21;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.SetCurrentTournamentModeEnable(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.NE) goto B24;
        return;

    B12:
        if (x0 == 0) goto B21;
        TournamentModeToggle.SetToggleState(/* … */);
        PreliminaryTournamentUtility.GetReleaseConditionSentence(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B16:
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateMusicListView);

    B24:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B21:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnWillExit);
    }

    private void RemoveCellPhoneIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x11
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #0xcc
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #0x102
        if (ArmCondition.EQ) goto B14;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B7;
        _ = ScreenLayerMusicSelectBase.SelectedMusicId;
        if (x21 == 0) goto B7;
        if (x21 == 0) goto B7;
        _ = ScreenLayerMusicSelectBase.MusicSelectViewMode;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    private void SetupCellPhone()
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
        if (x0 == 0) goto B7;
        _ = MusicViewDataBase.MusicId;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B21;
        _ = MasterMusicVocalModel.Id;
        if (x0 != 0) goto B22;
        goto B21;

    B7:

    B8:
        if (x0 == 0) goto B21;

    B22:
        _ = MusicSelectSortFilterData.SortType;
        CallIndirect(x9);
        _ = ScreenLayerMusicSelectBase.ExistsReleasedMusic;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickRandom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickRank(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickDecide(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        ScreenLayerFreeLiveCellPhone.set_OnClickDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B21;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.set_OnClickChangeVocal);

    B21:
        UnresolvedCall();
    }

    protected override void SetupInitialDataFromSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.SetupInitialDataFromSetting);

    B5:
        UnresolvedCall();
    }

    private void ShowTournamentHighScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.ShowTournamentHighScore);

    B10:
        UnresolvedCall();
    }

    private void SwitchViewMode(ScreenLayerFreeLiveMusicSelect.Mode mode, MusicDifficulty musicDifficulty = (MusicDifficulty)5)
    {
        if (x0 == 0) goto B8;
        // cmp w1, #1
        TournamentModeToggle.SetToggleState(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        ScreenLayerMusicSelectBase.UpdateDifficulty(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerFreeLiveCellPhone.RefreshDifficultyView(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerFreeLiveCellPhone.ConfirmDifficulty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w9 == 0) goto B30;

    B28:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B5;

    B16:
        ScreenLayerMusicSelectBase.UpdateDifficulty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        goto B25;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.HideTournamentHighScore);

    B29:
        UnresolvedCall();
        if (w9 != 0) goto B28;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B25:
        return;

    B5:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.ShowTournamentHighScore);

    B8:
        UnresolvedCall();
    }

    private void UpdateDifficulty()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    protected override void UpdateSelectedDataDisplay()
    {
        if (x0 == 0) goto B5;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B5:
        ScreenLayerMusicSelectBase.UpdateSelectedDataDisplay(/* … */);
        if (x8 == 0) goto B9;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        if (w9 == 0) goto B40;
        if (w0 == 0) goto B40;
        if (x8 == 0) goto B32;
        if (x0 != 0) goto B15;
        goto B32;

    B9:
        if (x8 == 0) goto B32;
        goto B17;

    B40:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B32;

    B15:
        if ((w11 & (1UL << 0)) == 0) goto B20;

    B17:
        if (x0 == 0) goto B32;
        ScreenLayerFreeLiveCellPhone.SelectDifficulty(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        if (x0 == 0) goto B32;
        TailCall(Sekai.TournamentModeToggle.SetActive);

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B27;
        TournamentModeToggle.IsTournamentMode(/* … */);
        if (w8 != 0) goto B28;

    B22:
        if (x0 == 0) goto B32;
        TournamentModeToggle.SetActive(/* … */);
        ScreenLayerFreeLiveMusicSelect.SwitchViewMode(/* … */);
        if (w1 == 0) goto B31;
        ScreenLayerMusicSelectBase.UpdateDifficulty(/* … */);
        if (x0 == 0) goto B32;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SelectDifficulty);

    B27:
        TournamentModeToggle.IsTournamentMode(/* … */);
        if (w8 == 0) goto B22;

    B28:
        if (x0 == 0) goto B32;
        TournamentModeToggle.SetActive(/* … */);
        if (x0 == 0) goto B32;
        MusicViewDataBase.GetSelectedCellTournamentMusicDifficulty(/* … */);
        TailCall(Sekai.ScreenLayerFreeLiveMusicSelect.SwitchViewMode);

    B42:
        if (x0 != 0) goto B15;

    B32:
        UnresolvedCall();

    B31:
        return;
    }

    protected override bool get_EnabledShuffle()
    {
        return Result();
    }

}
