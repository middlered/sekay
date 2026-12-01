// Sekai.ScreenLayerChallengeLiveMusicSelect
namespace Sekai;

class ScreenLayerChallengeLiveMusicSelect
{
    public ScreenLayerChallengeLiveMusicSelect()
    {
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase..ctor);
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.LimitedTimeMusicService>(/* … */);
        if (x20 == 0) goto B13;
        Service.LimitedTimeMusicService.GetOpenedCollaborationLimitedTimeMusics(/* … */);
        if (x0 == 0) goto B19;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);

    B19:

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.MyListIndexToCategoryType(/* … */);
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B4;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        goto B4;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B13:
        UnresolvedCall();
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
        return Result();
    }

    protected override void LoadSortFilterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ChallengeLiveMusicSelectSortFilterConfig>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicSelectSortFilterData>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.AddScreen(/* … */);
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase.OnBoot);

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

    public override void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();

    B3:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        ScreenLayerMusicSelectBase.OnExitStart(/* … */);
        TailCall(Sekai.ScreenLayerChallengeLiveMusicSelect.RemoveCellPhoneIfNeeded);
    }

    protected override void OnInitComponent()
    {
        ScreenLayerSoloLiveMusicSelectBase.OnInitComponent(/* … */);
        TailCall(Sekai.ScreenLayerChallengeLiveMusicSelect.SetupCellPhone);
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
        // cmp w0, #0x48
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

    protected override void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B6;
        _ = ScreenLayerMusicSelectBase.SelectedMusicId;
        if (x21 == 0) goto B6;
        if (x21 == 0) goto B6;
        _ = ScreenLayerMusicSelectBase.MusicSelectViewMode;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void SetupCellPhone()
    {
        // Generated implementations: 1, 12 bytes total.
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
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B18;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = MusicSelectSortFilterData.SortType;
        CallIndirect(x9);
        _ = ScreenLayerMusicSelectBase.ExistsReleasedMusic;
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.Setup(/* … */);
        if (x0 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.SelectDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.set_OnClickRandom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.set_OnClickRank(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.set_OnClickDecide(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        ScreenLayerFreeLiveCellPhone.set_OnClickDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.set_OnClickChangeVocal);

    B16:
        if (w8 != 0) goto B6;
        goto B5;

    B18:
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

    public void SetupSelectedCharacterData(ScreenLayerChallengeLiveMusicSelect.SelectedCharacterData selectedCharacterData)
    {
        return;
    }

    protected override bool get_EnabledShuffle()
    {
        return Result();
    }

}
