// Sekai.MyList.ScreenLayerMyList
namespace Sekai.MyList;

class ScreenLayerMyList
{
    public ScreenLayerMyList()
    {
        TailCall(Sekai.ScreenLayerSoloLiveMusicSelectBase..ctor);
    }

    public void ChangeStateTo(ScreenLayerMyList.MyListState toState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void ClearMusicCheckList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        TailCall(System.Array.Clear);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void CreateCheckListFromCurrentList()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelect.CreateCheckListFromCurrentList);

    B5:
        UnresolvedCall();
    }

    protected override CategoryTabType[] CreateFilteringTabDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B7;

    B5:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    protected override void CreateTabData()
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        goto B7;

    B6:

    B7:

    B8:
        CallIndirect(x9);
        UnresolvedCall();
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w23 == 0) goto B10;
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B11;

    B10:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        ScreenLayerMusicSelectBase.InitializeCategoryTab(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public List<int> GetCheckMusicIds()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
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
        // cmp w8, #0
        return Result();
    }

    public void InitializeEditMyList()
    {
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x3);
    }

    public void InitializeShowMyList()
    {
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x3);
    }

    private bool IsNextMusicSelect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x46
        // cmp w0, w8
        // ccmp w0, w9, #4, ne
        return Result();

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

    protected override void LoadSortFilterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<MyListSelectSortFilterConfig>(/* … */);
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
        ScreenLayerSoloLiveMusicSelectBase.OnBoot(/* … */);
        if (x20 == 0) goto B6;
        // cmp w10, w9
        if (ArmCondition.LO) goto B20;
        // cmp x8, x1
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.AddScreen(/* … */);
        goto B15;

    B10:
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveCellPhone.BootArg>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.AddScreen(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.MyList.ScreenLayerMyList.RemoveCellPhoneIfNeeded);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B15;
        ScreenLayerHeader.set_EnableButton(/* … */);
        ScreenLayerSoloLiveMusicSelectBase.OnInitComponent(/* … */);
        MyList.ScreenLayerMyList.SetupCellPhone(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B15;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    protected override void OnSelectCellCategoryTabList(CategoryTabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerSoloLiveMusicSelectBase.OnSelectCellCategoryTabList(/* … */);
        if (w8 == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B13;
        MusicSelectUnitTabList.GetTabText(/* … */);
        if (x21 == 0) goto B13;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        if (w9 == 0) goto B23;
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B12;

    B8:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;

    B20:
        TailCall(Sekai.MyList.MusicMyListInfoContent.SetMusicCount);

    B23:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B8;

    B12:
        if (x0 != 0) goto B20;

    B13:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x103
        if (ArmCondition.EQ) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        OutGameController.PlayBgm(/* … */);

    B11:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B12:
        UnresolvedCall();
    }

    public void RecreateTab()
    {
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x3);
    }

    public void RefreshMyListListFromCurrentTab()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        TailJumpIndirect(x3);

    B4:
        return;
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
        // cmp w8, #0x39
        if (ArmCondition.HI) goto B9;
        // tst x8, x9
        if (ArmCondition.EQ) goto B9;

    B8:
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B14:
        UnresolvedCall();
    }

    protected override void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MyListLastSelectConfig>(/* … */);
        if (x20 == 0) goto B6;
        if (x21 == 0) goto B6;
        _ = ScreenLayerMusicSelectBase.SelectedMusicId;
        if (x8 == 0) goto B6;
        TailCall(Sekai.MyListLastSelectConfig.Save);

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
        CallConstructor<MyListLastSelectConfig>(/* … */);
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.SetupInitialDataFromSetting);

    B5:
        UnresolvedCall();
    }

    public void SwitchViewMode(ScreenLayerMyList.ViewMode viewMode)
    {
        if (w1 == 0) goto B6;
        // cmp w19, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B12;
        goto B10;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B12;

    B10:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateTabText(CategoryTabType tabType, string name)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicSelectUnitTabList.UpdateTabText);

    B5:
        UnresolvedCall();
    }

    protected override bool get_EnabledShuffle()
    {
        return Result();
    }

    public MusicMyListInfoContent get_InfoContent()
    {
        return Result();
    }

    public int get_SelectedMyListTabIndex()
    {
        return Result();
    }

}
