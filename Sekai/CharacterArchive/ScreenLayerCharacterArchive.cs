// Sekai.CharacterArchive.ScreenLayerCharacterArchive
namespace Sekai.CharacterArchive;

class ScreenLayerCharacterArchive
{
    public ScreenLayerCharacterArchive()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ArchiveBackButtonAddAction(Action action)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B8:
        UnresolvedCall();
    }

    public void ArchiveBackButtonRemoveAction()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    public void ArchiveBackButtonSetActive(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void ChangeEnableToggle(bool isEnable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeTabView(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B52;
        if (x8 == 0) goto B52;
        // cmp w10, w11
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B52;
        // cmp w19, #0
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B5;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B52:
        UnresolvedCall();
        goto B22;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private BaseCharacterArchivePageState CreateCostumePageController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.CostumeState>(/* … */);
        return Result();
    }

    private BaseCharacterArchivePageState CreateMysekaiState()
    {
        // Generated implementations: 2, 48 bytes total.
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
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.MysekaiState>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private BaseCharacterArchivePageState CreateVoiceState(long memorializationPublishBaseTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.VoiceState>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private string GetNoContentsMessage(bool isFiltered)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #0
        TailCall(Sekai.WordingManager.Get);
    }

    private void HideScreen()
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void InitializePage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.ChangeTo(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.SetupSortFilterButton(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void InitializeStateMachine(long memorializationPublishBaseTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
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

    B16:
        if (x21 != 0) goto B17;
        UnresolvedCall();
        CallConstructor<FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.CardState>(/* … */);
        if (x21 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.CreateCostumePageController(/* … */);
        if (x21 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.StampState>(/* … */);
        if (x21 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.AnotherVocalState>(/* … */);
        if (x21 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.AreaTalkState>(/* … */);
        if (x21 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.CreateVoiceState(/* … */);
        if (x21 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.CreateMysekaiState(/* … */);
        if (x20 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.AchieveState>(/* … */);
        if (x20 == 0) goto B13;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Add(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void InitializeTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Sekai.CharacterArchive.ScreenLayerCharacterArchive.ChangeTabView);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B25;

    B40:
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
        if (x0 == 0) goto B25;

    B6:
        if (x1 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        if (x19 != 0) goto B12;
        goto B25;

    B11:

    B12:
        UnresolvedCall();
        if (x9 == 0) goto B16;
        // cmp w9, #9
        if (ArmCondition.NE) goto B16;
        // cmp w8, #9
        if (ArmCondition.NE) goto B17;

    B16:

    B17:
        if (x0 == 0) goto B25;
        CharacterArchive.CharacterArchiveSortButtonGroup.Initialize(/* … */);
        if (x0 == 0) goto B25;
        CharacterArchive.CharacterArchiveSortButtonGroup.EnableClick(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        CharacterArchive.PageController.OnBoot(/* … */);
        if (x0 == 0) goto B25;
        UI.UIPartsCommonButton.Hide(/* … */);
        if (x0 == 0) goto B25;
        UI.UIPartsCommonButton.Hide(/* … */);
        if (x0 == 0) goto B25;
        UI.UIPartsCommonButton.Hide(/* … */);
        if (x0 == 0) goto B25;
        CharacterArchive.CharacterArchiveUnitTabController.Initialize(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TimeUtility.GetCurrentTimestamp(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.InitializeStateMachine(/* … */);
        UnresolvedCall();
        CallConstructor<GetUserActionSetAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B25;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void OnChangeToggle(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CharacterArchive.ScreenLayerCharacterArchive.ChangeTabView(/* … */);
        if (x0 == 0) goto B4;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.ChangeTo(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.SetupSortFilterButton(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickInfoButton()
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
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.CharacterMissionInformationDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OnClickProfileButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerCharacterProfile.BootArg>(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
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

    B2:
        HeaderUtility.ShowMenuButton(/* … */);
        if (x8 == 0) goto B4;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.AbortAll);

    B6:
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.CurrentState;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        _ = FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.StateList;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        CallIndirect(x9);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B21;
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.Clear(/* … */);
        if (x0 == 0) goto B21;
        CharacterArchive.PageController.ClearPage(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CharacterArchive.ScreenLayerCharacterArchive.InitializeTab(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.ScreenLayerCharacterArchive.InitializeTab(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B6:
        FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.ChangeTo(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.SetupSortFilterButton(/* … */);
        HeaderUtility.SetDisplayHeader(/* … */);
        if (x8 == 0) goto B11;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        HeaderUtility.SetScreenSubNameText(/* … */);
        CharacterArchive.ScreenLayerCharacterArchive.SetupCharacterName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSwitchCostumeList(SortFilterDisplayStatus displayStatus)
    {
        if (x0 == 0) goto B2;
        CharacterArchive.CharacterArchiveSortButtonGroup.UpdateDisplay(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnSwitchCostumeViewer(SortFilterDisplayStatus displayStatus)
    {
        if (x0 == 0) goto B2;
        CharacterArchive.CharacterArchiveSortButtonGroup.UpdateDisplay(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnUpdateSortFilter(SortFilterDisplayStatus displayStatus)
    {
        if (x0 == 0) goto B2;
        CharacterArchive.CharacterArchiveSortButtonGroup.UpdateDisplay(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SetActiveInfoButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveNoContentsMessage(bool isActive)
    {
        TailCall(Sekai.CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage);
    }

    public void SetActiveNoContentsMessage(bool isActive, bool isFiltered)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x22 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w21, #0
        WordingManager.Get(/* … */);
        UI.CustomTextMesh.SetText(/* … */);

    B12:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public void SetDisplayHeader()
    {
        HeaderUtility.SetDisplayHeader(/* … */);
        if (x8 == 0) goto B3;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B3;
        _ = MasterGameCharacter.FullName;
        TailCall(Sekai.HeaderUtility.SetScreenSubNameText);

    B3:
        UnresolvedCall();
    }

    private void SetupCharacterName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterGameCharacter.FullName;
        if (x19 == 0) goto B7;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        UnresolvedCall();
    }

    private void SetupSortFilterButton()
    {
        // Generated implementations: 2, 192 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.CurrentState;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B11;
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x19 == 0) goto B11;
        CharacterArchive.CharacterArchiveSortButtonGroup.UpdateDisplay(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void ShowScreen()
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

    private UniTask ShowScreenInternal()
    {
        // Async MoveNext: 1312 bytes, 74 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.CharacterUtility.GetMasterGameCharacter x1
        // Async call: Sekai.HeaderUtility.SetDisplayHeader x1
        // Async call: Sekai.HeaderUtility.SetScreenSubNameText x1
        // Async call: Sekai.MasterGameCharacter.get_FullName x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StopRefreshCoroutine(int pageInstanceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>.CurrentState;
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterArchive.State.BaseCharacterArchivePageState.StopRefreshCoroutine);

    B5:
        UnresolvedCall();
    }

    public CustomButton get_CharacterArchiveBackButton()
    {
        return Result();
    }

    public int get_CharacterId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ScreenLayerCharacterArchive.PageType get_CurrentPageType()
    {
        return Result();
    }

    public MissionNotice get_MissionNotice()
    {
        return Result();
    }

    public PageController get_PageController()
    {
        return Result();
    }

    public ScreenLayerCharacterArchive.PageType get_PrevPageType()
    {
        return Result();
    }

    private void set_CurrentPageType(ScreenLayerCharacterArchive.PageType value)
    {
        return;
    }

    private void set_PrevPageType(ScreenLayerCharacterArchive.PageType value)
    {
        return;
    }

}
