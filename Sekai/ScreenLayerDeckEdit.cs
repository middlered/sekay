// Sekai.ScreenLayerDeckEdit
namespace Sekai;

class ScreenLayerDeckEdit
{
    public ScreenLayerDeckEdit()
    {
        TailCall(Sekai.ScreenLayerDeckEditBase..ctor);
    }

    protected override void CreateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B14;

    B7:
        if (x8 == 0) goto B14;
        // cmp w20, w8
        if (ArmCondition.GE) goto B15;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w20, w9
        if (ArmCondition.HS) goto B16;
        if (x8 == 0) goto B14;
        if (x22 == 0) goto B14;
        // cmp w20, w9
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 != 0) goto B7;

    B14:
        UnresolvedCall();

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override TotalPowerDataModel CreateTotalPowerDataModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TotalPowerDataModel.IsTotalPowerLimitEnabled(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B9;
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        CallConstructor<TotalPowerDataModel>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    protected virtual IDeckEditCardSelectViewModel GetSupportCardSelectViewModel(CardDeckCutOutViewDataBase data)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B10;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B10;
        if (x20 == 0) goto B10;
        // cmp w8, w9
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<SupportDeckEditCardSelectViewModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private bool IsValidSupportDeckEdit()
    {
        EventUtility.GetDisplayableMasterEvent(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterEvent.IsWorldBloomEvent);

    B2:
        return Result();
    }

    private void MoveMainDeck(PointerGestureData gestureData)
    {
        _ = ScreenLayerDeckEditBase.IsMemberSwapMode;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        TailCall(Sekai.ScreenLayerDeckEditBase.OnFlick);
    }

    private void MoveSupportDeck(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckListEditController.MoveNextSupportDeck);

    B7:
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckListEditController.MovePrevSupportDeck);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private bool NeedsSaveDeckByNextScreen(MenuScreenType nextScreen)
    {
        // cmp w1, #0xc
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B4:
        if (x0 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<DeckEditWorldBloomInitialModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B6:
        DeckEditWorldBloomInitialModel.SetInitialChapterType(/* … */);
        goto B8;

    B7:
        UnresolvedCall();
        CallConstructor<DeckEditWorldBloomInitialModel>(/* … */);
        UnresolvedCall();

    B8:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B11;
        ScreenLayerDeckEdit.SetupSupportDeckData(/* … */);
        goto B17;

    B11:
        if (x0 == 0) goto B13;
        DeckListEditController.ClearSupportDeckData(/* … */);

    B17:
        TailCall(Sekai.ScreenLayerDeckEditBase.OnBoot);

    B13:
        UnresolvedCall();
    }

    private void OnClickChangeDeckTypeButton()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.ScreenLayerDeckEdit.SetupDeckView);

    B5:
        UnresolvedCall();
    }

    private void OnClickMainDeckSetting()
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = EventUtility.DisplayableWorldBloomEvent;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B27;
        DeckListEditController.IsDifferentLeader(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B27;
        _ = DeckListEditController.CurrentSupportDeckData;
        if (x0 == 0) goto B27;
        SupportDeckData.IsEmptyDeck(/* … */);
        if (w0 == 0) goto B24;
        ScreenLayerDeckEdit.OnMainDeckSetting(/* … */);
        if (x0 == 0) goto B27;
        DeckListEditController.ResetSupportDeckData(/* … */);
        if (x0 == 0) goto B27;
        DeckListEditController.UpdateSupportDeckView(/* … */);
        if (x0 == 0) goto B27;
        DeckListEditController.UpdateSupportDeck(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.SetupEventBonusView);

    B15:
        if (x0 == 0) goto B27;
        DeckListEditController.IsValidCurrentDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        TailCall(Sekai.ScreenLayerDeckEdit.OnMainDeckSetting);

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B23;
        TailCall(Sekai.DeckUtility.ShowAttentionContainsSupportDeckDialog);

    B23:
        UnresolvedCall();
        TailCall(Sekai.DeckUtility.ShowAttentionContainsSupportDeckDialog);

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B26;
        TailCall(Sekai.DeckUtility.ShowConfirmChangeLeaderDialog);

    B26:
        UnresolvedCall();
        TailCall(Sekai.DeckUtility.ShowConfirmChangeLeaderDialog);

    B27:
        UnresolvedCall();
    }

    private void OnClickReset()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        TailCall(Sekai.ScreenLayerDeckEdit.ShowMainDeckResetConfirmDialog);

    B3:
        TailCall(Sekai.ScreenLayerDeckEdit.ShowSupportDeckResetConfirmDialog);

    B4:
        return;
    }

    private void OnEndEditErrorDialogOnClickOKNameEdit()
    {
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateNameEditInputFieldText);
    }

    private void OnEndEditSuccessNameEdit(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.NGWordChecker.ShowNGWordSubWindow);

    B13:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B11;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B11;
        if (x21 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateNameEditInputFieldText);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void OnEventInfoCallBack(MasterEvent master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.EventUtility.ShowTutorialSlide);
    }

    protected override void OnEventSetDeck()
    {
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
        ScreenLayerDeckEdit.UpdateNameEditInputFieldText(/* … */);
        ScreenLayerDeckEdit.UpdateTotalPowerView(/* … */);
        if (x8 == 0) goto B2;
        TailCall(Sekai.ScreenLayerDeckEdit.SetupEventBonusView);

    B2:
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayer.OnExited(/* … */);
        if (w8 == 0) goto B13;

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #9
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.ScreenLayerDeckEditBase.DisposeCacheLoadAssetBundleMasterCard);

    B4:
        UnresolvedCall();
        ScreenLayer.OnExited(/* … */);
        if (w8 != 0) goto B11;

    B13:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B10:
        UnresolvedCall();

    B9:
        return;
    }

    protected override void OnFlick(PointerGestureData gestureData)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B4;
        _ = ScreenLayerDeckEditBase.IsMemberSwapMode;
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B4:
        return;

    B11:
        TailCall(Sekai.ScreenLayerDeckEdit.MoveSupportDeck);

    B13:
        TailCall(Sekai.ScreenLayerDeckEditBase.OnFlick);
    }

    protected override void OnInitComponent()
    {
        ScreenLayerDeckEditBase.OnInitComponent(/* … */);
        ScreenLayerDeckEdit.SetupSupportDeck(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.SetupDeckView);
    }

    private void OnMainDeckSetting()
    {
        _ = ScreenLayerDeckEditBase.DeckListData;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B4;
        if (x20 == 0) goto B4;
        _ = ScreenLayerDeckEditBase.DeckListView;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B4;
        if (x20 == 0) goto B4;
        DeckListView.SetMainDeck(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);

    B4:
        UnresolvedCall();
    }

    private void OnResetMainDeck()
    {
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B11;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B11;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B11;
        DeckView.DeckData.CreateEmptyDeckData(/* … */);
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B18:
        // cmp w22, w8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        DeckCardOrderLocalSettings.LoadFromStorage(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        DeckCardOrderLocalSettings.RemoveDeckCardOrder(/* … */);
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnResetSupportDeck()
    {
        if (x0 == 0) goto B5;
        _ = DeckListEditController.CurrentSupportDeckData;
        if (x0 == 0) goto B3;
        SupportDeckData.ResetDeckDataAll(/* … */);

    B3:
        if (x0 == 0) goto B5;
        DeckListEditController.ResetSupportDeckListAnchorAll(/* … */);
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnResetSupportDeckMember(CardDeckCutOutViewDataBase memberData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B8;
        SupportDeckData.ResetDeckData(/* … */);
        CallIndirect(x9);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnSelectedSupportMember(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(Sekai.DeckEditCardSelector.Open);

    B8:
        UnresolvedCall();
    }

    private void OnSwitchMemberSwapCheckBox(bool onCheck)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsDeckEventBonus.DisableDeckTypeSwitchButton);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsDeckEventBonus.EnableDeckTypeSwitchButton);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 2, 180 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B19;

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
        if (x0 == 0) goto B19;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xc
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B19;
        DeckEditWorldBloomInitialModel.SetShouldSupportDeckCreateFlag(/* … */);
        TailCall(Sekai.ScreenLayerDeckEditBase.OnWillExit);

    B22:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B19;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if (w0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(Sekai.DeckUtility.ShowNotSavedDeckDialog);

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private UniTaskVoid SaveDeckWithExit()
    {
        // Async MoveNext: 664 bytes, 31 blocks, 10 conditional branches.
        // Async call: Sekai.DeckEditWorldBloomInitialModel.SetShouldSupportDeckCreateFlag x1
        // Async call: Sekai.ScreenLayerDeckEdit.<>n__0 x1
        // Async call: Sekai.ScreenLayerDeckEditBase.ExecuteEditAPI x1
        // Generated implementations: 2, 676 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        ScreenLayerDeckEditBase.SetCallback(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B9:
        UnresolvedCall();
    }

    protected override void SetInteractive(bool interactive)
    {
        ScreenLayerDeckEditBase.SetInteractive(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);
    }

    private void SetSupportDeckEditCardSelect(CardDeckCutOutViewDataBase data)
    {
        if (x0 == 0) goto B3;
        DeckEditCardSelector.Close(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.DeckListEditController.OnSelectSupportDeckEditCard);

    B3:
        UnresolvedCall();
    }

    private void SetupDeckView()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B8;
        TailCall(Sekai.ScreenLayerDeckEdit.SetupDefaultDeckEditView);

    B7:
        TailCall(Sekai.ScreenLayerDeckEdit.SetupSupportDeckEditView);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupDefaultDeckEditView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        if (x0 == 0) goto B11;
        DeckListEditController.SetupView(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
        ScreenLayerDeckEdit.SetupEventBonusView(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateTotalPowerView);

    B11:
        UnresolvedCall();
    }

    private void SetupEventBonusView()
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B13;
        if (x0 == 0) goto B23;
        _ = DeckListEditController.CurrentChapterSupportDeckData;
        goto B12;

    B7:
        if (x0 == 0) goto B23;
        UIPartsDeckEventBonus.set_Visible(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UIPartsDeckEventBonus.SetActive);

    B10:
        if (x0 == 0) goto B23;
        _ = DeckListEditController.CurrentSupportDeckData;

    B12:
        goto B14;

    B13:

    B14:
        UnresolvedCall();
        CallConstructor<UIPartsDeckEventBonus.ViewData>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = DeckListEditController.CurrentDeckData;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B23;
        UIPartsDeckEventBonus.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B23;
        UIPartsDeckEventBonus.SetOnClickInfoButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B23;
        UIPartsDeckEventBonus.SetOnClickBonusInfoButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B23;
        UIPartsDeckEventBonus.SetOnClickChangeDeckTypeButton(/* … */);
        if (x0 == 0) goto B23;
        UIPartsDeckEventBonus.set_Visible(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UIPartsDeckEventBonus.SetActive);

    B23:
        UnresolvedCall();
    }

    private void SetupSupportDeck()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.DeckListEditController.SetupSupportDeck);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupSupportDeckData()
    {
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B11;
        DeckListEditController.CreateSupportDeckData(/* … */);
        goto B15;

    B5:
        if (x0 == 0) goto B11;
        DeckListEditController.UpdateSupportDeckData(/* … */);

    B15:
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B10;
        if (x0 == 0) goto B11;
        TailCall(Sekai.DeckListEditController.SetupSupportDeckIndex);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupSupportDeckEditView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B12;

    B7:
        ScreenLayerDeckEdit.SetupDefaultDeckEditView(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.ShowExpiredSupportDeckEditDialog);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B14;
        DeckListEditController.SetupView(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.SetupEventBonusView);

    B14:
        UnresolvedCall();
    }

    protected override void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        ScreenLayerDeckEditBase.SetupView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateNameEditInputFieldText);

    B7:
        UnresolvedCall();
    }

    private void ShowDeckResetConfirmDialog()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        TailCall(Sekai.ScreenLayerDeckEdit.ShowMainDeckResetConfirmDialog);

    B3:
        TailCall(Sekai.ScreenLayerDeckEdit.ShowSupportDeckResetConfirmDialog);

    B4:
        return;
    }

    private void ShowExpiredSupportDeckEditDialog()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B8:
        if (x19 == 0) goto B14;

    B9:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B9;

    B14:
        UnresolvedCall();
    }

    private void ShowMainDeckResetConfirmDialog()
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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowSupportDeckResetConfirmDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B9;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B9;

    B6:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        // cmp x23, #1
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void ShowTotalDeckEditBonusDetailDialog(MasterEvent master, DeckView.DeckData deckData, SupportDeckData supportDeckData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DeckEditBonusDetailDialog.ViewData>(/* … */);
        if (x23 == 0) goto B8;
        TailCall(Sekai.DeckEditBonusDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void UpdateButton()
    {
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);
    }

    private void UpdateMainDeckResetButton()
    {
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B16;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B16;
        // cmp w20, w8
        if (ArmCondition.EQ) goto B8;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B16;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B16;
        if (x20 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B16;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B8:
        if (x0 != 0) goto B12;
        goto B16;

    B25:
        _ = ScreenLayerDeckEditBase.IsMemberSwapMode;
        if (x0 == 0) goto B16;

    B12:
        _ = UnityEngine.Behaviour.enabled;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void UpdateMainDeckSettingButton()
    {
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B14;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B14;
        // cmp w20, w8
        if (ArmCondition.NE) goto B19;
        goto B9;

    B19:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B14;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B14;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);

    B9:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Behaviour.enabled;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void UpdateNameEditInputFieldText()
    {
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B8;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B8;
        if (x21 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        TailCall(TMPro.TMP_InputField.set_text);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void UpdateResetButton()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B7;
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateMainDeckResetButton);

    B3:
        if (x8 == 0) goto B9;
        _ = DeckListEditController.CurrentSupportDeckData;
        if (x0 == 0) goto B8;
        SupportDeckData.IsEmptyDeck(/* … */);
        if (x19 == 0) goto B9;

    B6:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        return;

    B8:
        if (x19 != 0) goto B6;

    B9:
        UnresolvedCall();
    }

    private void UpdateSupportDeckResetButton()
    {
        if (x0 == 0) goto B5;
        _ = DeckListEditController.CurrentSupportDeckData;
        if (x0 == 0) goto B4;
        SupportDeckData.IsEmptyDeck(/* … */);
        if (x19 == 0) goto B5;

    B3:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        if (x19 != 0) goto B3;

    B5:
        UnresolvedCall();
    }

    private void UpdateTotalPowerView()
    {
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B9;
        return;

    B9:
        _ = DeckListEditController.CurrentDeckData;
        if (x20 == 0) goto B7;
        TotalPowerDataModel.UpdateDeckData(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B7;
        TailCall(Sekai.DeckListView.SetTotalPower);

    B7:
        UnresolvedCall();
    }

    protected override void UpdateView()
    {
        ScreenLayerDeckEditBase.UpdateView(/* … */);
        if (x0 == 0) goto B2;
        DeckListEditController.UpdateSupportDeckView(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateNameEditInputFieldText);

    B2:
        UnresolvedCall();
    }

    private bool get_IsDisplayableEvent()
    {
        // cmp x8, #0
        return Result();
    }

    private bool get_IsDisplayableWorldBloomEvent()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterEvent.IsWorldBloomEvent);

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
