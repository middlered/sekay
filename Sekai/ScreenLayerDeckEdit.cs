// Sekai.ScreenLayerDeckEdit
namespace Sekai;

class ScreenLayerDeckEdit
{
    public ScreenLayerDeckEdit()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private HashSet<string> CollectActiveMovieCardKeys(DeckCardView[] cardViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B30;
        // cmp w8, #1
        if (x20 == 0) goto B18;
        if (ArmCondition.LT) goto B31;
        goto B8;

    B6:
        _ = DeckCardView.MoviePlayerKey;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B7:
        // cmp x23, x8
        if (ArmCondition.GE) goto B31;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        // cmp x23, x8
        if (ArmCondition.HS) goto B32;
        if (x0 == 0) goto B30;
        _ = DeckCardView.NeedsMoviePlayback;
        if (w0 == 0) goto B7;
        // cmp x23, x8
        if (ArmCondition.HS) goto B32;
        if (x0 != 0) goto B6;
        goto B30;

    B18:
        if (ArmCondition.LT) goto B31;
        goto B21;

    B20:
        // cmp x23, x8
        if (ArmCondition.GE) goto B31;

    B21:
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B25:
        // cmp x23, x8
        if (ArmCondition.HS) goto B32;
        if (x0 == 0) goto B30;
        _ = DeckCardView.NeedsMoviePlayback;
        if (w0 == 0) goto B20;
        // cmp w23, w8
        if (ArmCondition.HS) goto B32;
        if (x0 != 0) goto B33;

    B30:
        UnresolvedCall();

    B31:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        _ = DeckCardView.MoviePlayerKey;
        UnresolvedCall();
    }

    protected override void CreateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B7:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        // cmp w21, w10
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        if (x8 != 0) goto B7;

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

    private void DeactivateInternalMoviePlayers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B19;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B7:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        DeckListView.GetDeckCardViews(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B13;

    B12:
        // cmp x22, x8
        if (ArmCondition.GE) goto B19;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if (x20 == 0) goto B20;
        DeckCardView.DeactivateInternalMoviePlayer(/* … */);
        goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private UniTask ExitAfterStopMemorialAnimationsAsync()
    {
        // Async MoveNext: 1376 bytes, 81 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.DeckListEditController.ResetState x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: Sekai.ScreenLayerDeckEdit.StopMemorialAnimationsAsync x1
        // Generated implementations: 2, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual IDeckEditCardSelectViewModel GetSupportCardSelectViewModel(CardDeckCutOutViewDataBase data)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w9, w10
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
        if (x0 == 0) goto B10;
        _ = DeckListEditController.IsMemberSwapMode;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return;

    B9:
        TailCall(Sekai.ScreenLayerDeckEditBase.OnFlick);

    B10:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B4;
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
        goto B19;

    B11:
        if (x0 == 0) goto B13;
        DeckListEditController.ClearSupportDeckData(/* … */);

    B19:
        ScreenLayerDeckEditBase.ApplyMemorializationPublishBaseTime(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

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
        // Generated implementations: 2, 240 bytes total.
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
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        DeckListView.SetMainDeck(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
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
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        DeckListView.SetMainDeck(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);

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
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.NGWordChecker.ShowNGWordSubWindow);

    B17:
        if (x8 == 0) goto B11;
        if (x10 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w9, w10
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
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
        ScreenLayerDeckEdit.UpdateNameEditInputFieldText(/* … */);
        ScreenLayerDeckEdit.UpdateTotalPowerView(/* … */);
        if (x8 == 0) goto B8;
        ScreenLayerDeckEdit.SetupEventBonusView(/* … */);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        ScreenLayerDeckEdit.StopMemorialAnimationsAsync(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ScreenLayer.OnExited(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #9
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B10;
        TailCall(Sekai.DeckListEditController.DisposeCacheLoadAssetBundleMasterCard);

    B22:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnFlick(PointerGestureData gestureData)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B4;
        if (x0 == 0) goto B17;
        _ = DeckListEditController.IsMemberSwapMode;
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B4:
        return;

    B11:
        TailCall(Sekai.ScreenLayerDeckEdit.MoveSupportDeck);

    B16:
        TailCall(Sekai.ScreenLayerDeckEditBase.OnFlick);

    B17:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        CallIndirect(x9);
        UnresolvedCall();
        // cmp w8, #0
        CallIndirect(x8);
        ScreenLayerDeckEdit.SetupSupportDeck(/* … */);
        ScreenLayerDeckEdit.DeactivateInternalMoviePlayers(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.SetupDeckView);
    }

    private void OnMainDeckSetting()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        DeckListView.SetMainDeck(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);

    B4:
        UnresolvedCall();
    }

    private void OnResetMainDeck()
    {
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        DeckView.DeckData.CreateEmptyDeckData(/* … */);
        if (x22 == 0) goto B11;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B26:
        // cmp w8, w9
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        DeckCardOrderLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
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
        // Generated implementations: 2, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xc
        if (ArmCondition.NE) goto B31;
        if (x0 == 0) goto B19;
        DeckEditWorldBloomInitialModel.SetShouldSupportDeckCreateFlag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B31:
        if (x8 == 0) goto B19;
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
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void PlayMovies(DeckCardView[] cardViews, CardMemorialImageCoverMoviePlayer[] players, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B38;
        // cmp w8, #1
        if (x21 == 0) goto B35;
        if (ArmCondition.LT) goto B36;
        goto B8;

    B6:
        DeckCardView.RestoreCoverImage(/* … */);

    B7:
        // cmp x24, x8
        if (ArmCondition.GE) goto B36;

    B8:
        // cmp x24, x8
        if (x1 == 0) goto B12;
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B38;
        DeckCardView.PlayMemorialMovie(/* … */);
        goto B7;

    B12:
        if (ArmCondition.HS) goto B37;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        // cmp x24, x8
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B38;
        _ = DeckCardView.NeedsMoviePlayback;
        if (w0 == 0) goto B7;
        // cmp x24, x8
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B38;
        _ = DeckCardView.MoviePlayerKey;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B24:
        if (w8 == 0) goto B32;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B26:
        if (w8 == 0) goto B34;

    B27:
        CP.LogUtility.LogError(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B37;
        if (x0 != 0) goto B6;
        goto B38;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B34:
        UnresolvedCall();
        goto B27;

    B35:
        if (ArmCondition.GE) goto B38;

    B36:
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private CardMemorialImageCoverMoviePlayer[] RentCoverPlayers(DeckCardView[] cardViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B8;

    B5:
        // cmp x24, x8
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();

    B7:
        // cmp x24, x8
        if (ArmCondition.GE) goto B24;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        // cmp x24, x8
        if (ArmCondition.HS) goto B26;
        if (x0 == 0) goto B25;
        _ = DeckCardView.NeedsMoviePlayback;
        if (w0 == 0) goto B7;
        // cmp x24, x8
        if (ArmCondition.HS) goto B26;
        if (x0 == 0) goto B25;
        _ = DeckCardView.MoviePlayerKey;
        // cmp x24, x8
        if (ArmCondition.HS) goto B26;
        if (x8 == 0) goto B25;
        if (x23 == 0) goto B25;
        ImageCoverMoviePlayerContainer.RentCoverPlayer(/* … */);
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void RestoreCoverImagesForNonMovieCards(DeckCardView[] cardViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B5:
        DeckCardView.RestoreCoverImage(/* … */);

    B6:
        // cmp x21, x8
        if (ArmCondition.GE) goto B17;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        // cmp x21, x8
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B16;
        _ = DeckCardView.NeedsMoviePlayback;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp x21, x8
        if (ArmCondition.HS) goto B18;
        if (x0 != 0) goto B5;

    B16:
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private UniTaskVoid SaveDeckWithExit()
    {
        // Async MoveNext: 1324 bytes, 70 blocks, 26 conditional branches.
        // Async call: Sekai.DeckEditWorldBloomInitialModel.SetShouldSupportDeckCreateFlag x1
        // Async call: Sekai.ScreenLayerDeckEditBase.ExecuteEditAPI x1
        // Generated implementations: 2, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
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
        if (x0 == 0) goto B6;
        DeckListEditController.SetInteractive(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);

    B6:
        UnresolvedCall();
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
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B14:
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
        ScreenLayerDeckEdit.UpdateTotalPowerView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B20;
        if (x2 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x2 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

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
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B12;

    B17:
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
        ScreenLayerDeckEdit.SetupEventBonusView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B23;
        if (x2 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x2 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    protected override void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        ScreenLayerDeckEditBase.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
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

    private void StopMemorialAnimations()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerDeckEdit.StopMemorialAnimationsAsync(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private UniTask StopMemorialAnimationsAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B18;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B10:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        DeckListView.GetDeckCardViews(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B16;

    B15:
        // cmp x23, w8, sxtw
        if (ArmCondition.GE) goto B18;

    B16:
        if (x21 == 0) goto B15;
        DeckCardView.DetachMoviePlayer(/* … */);
        DeckCardView.RestoreCoverImage(/* … */);
        goto B15;

    B18:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B20:
        if (x0 == 0) goto B26;
        ImageCoverMoviePlayerContainer.ReturnAll(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private void UpdateButton()
    {
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        TailCall(Sekai.ScreenLayerDeckEdit.UpdateResetButton);
    }

    private void UpdateMainDeckResetButton()
    {
        if (x8 == 0) goto B16;
        if (x10 == 0) goto B16;
        if (x9 == 0) goto B16;
        // cmp w8, w10
        if (ArmCondition.EQ) goto B8;
        if (x9 == 0) goto B16;
        // cmp w8, w10
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B16;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B8:
        if (x0 != 0) goto B12;
        goto B16;

    B32:
        if (x0 == 0) goto B16;
        _ = DeckListEditController.IsMemberSwapMode;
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
        if (x8 == 0) goto B14;
        if (x10 == 0) goto B14;
        if (x9 == 0) goto B14;
        // cmp w8, w10
        if (ArmCondition.NE) goto B27;
        goto B9;

    B27:
        if (x9 == 0) goto B14;
        // cmp w8, w10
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

    private UniTask UpdateMemorialAnimations()
    {
        // Async MoveNext: 1828 bytes, 124 blocks, 46 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.DeckCardView.RestoreCoverImage x1
        // Async call: Sekai.DeckCardView.get_NeedsMoviePlayback x1
        // Async call: Sekai.DeckListView.GetDeckCardViews x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.ReturnInactive x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.Setup x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.WaitForPendingDisposesAsync x1
        // Async call: Sekai.ScreenLayerDeckEdit.CollectActiveMovieCardKeys x1
        // Async call: Sekai.ScreenLayerDeckEdit.PlayMovies x1
        // Async call: Sekai.ScreenLayerDeckEdit.RentCoverPlayers x1
        // Async call: Sekai.ScreenLayerDeckEdit.RestoreCoverImagesForNonMovieCards x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x3
        // Generated implementations: 2, 1840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateNameEditInputFieldText()
    {
        if (x8 == 0) goto B8;
        if (x10 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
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
        if (w9 == 0) goto B12;
        return;

    B12:
        _ = DeckListEditController.CurrentDeckData;
        if (x19 == 0) goto B7;
        TotalPowerDataModel.UpdateDeckData(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.DeckListView.SetTotalPower);

    B7:
        UnresolvedCall();
    }

    protected override void UpdateView()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        ScreenLayerDeckEditBase.UpdateView(/* … */);
        if (x0 == 0) goto B2;
        DeckListEditController.UpdateSupportDeckView(/* … */);
        ScreenLayerDeckEdit.UpdateMainDeckSettingButton(/* … */);
        ScreenLayerDeckEdit.UpdateResetButton(/* … */);
        ScreenLayerDeckEdit.UpdateNameEditInputFieldText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B12;
        if (x22 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        if (x0 == 0) goto B2;
        DeckEditCardSelector.RefreshMemorializationIcons(/* … */);

    B22:
        return;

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
