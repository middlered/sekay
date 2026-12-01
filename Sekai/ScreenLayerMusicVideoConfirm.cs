// Sekai.ScreenLayerMusicVideoConfirm
namespace Sekai;

class ScreenLayerMusicVideoConfirm
{
    public ScreenLayerMusicVideoConfirm()
    {
        TailCall(Sekai.ScreenLayerDeckEditBase..ctor);
    }

    private void ChangeView()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B19;
        DeckListEditController.Hide(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        DeckListEditController.Show(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        DeckListEditController.SetInteractive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.DeckListView.SetDeckSelectorCellButtonEnable);

    B10:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        DeckListEditController.Show(/* … */);
        if (x0 == 0) goto B19;
        DeckListEditController.Hide(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        DeckListEditController.SetInteractive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.DeckListView.SetDeckSelectorCellButtonEnable);

    B19:
        UnresolvedCall();
    }

    private void CheckLive()
    {
        // Generated implementations: 2, 212 bytes total.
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
        if (x8 == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B4;
        _ = ScreenLayerDeckEditBase.CurrentDeckData;
        if (x0 == 0) goto B20;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if (w0 == 0) goto B12;
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B20;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.DeckUtility.ShowNotSavedDeckDialog);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B20;

    B4:
        return;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void CheckLiveForMVOnlyDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B16;
        _ = DeckListEditController.CurrentDeckData;
        if (x0 == 0) goto B16;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if (w0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B4:
        return;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    protected override void CreateData()
    {
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x20 == 0) goto B6;
        MusicVideoConfirmContent.CreateData(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x0 == 0) goto B5;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.DeckListEditController.CreateSupportDeckData);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override TotalPowerDataModel CreateTotalPowerDataModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<TotalPowerDataModel>(/* … */);
        return Result();
    }

    protected override IDeckEditCardSelectViewModel GetCardSelectDataShip(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        ScreenLayerDeckEditBase.GetCardSelectDataShip(/* … */);
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B14;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B20;

    B13:
        CallIndirect(x8);
        if (x8 != 0) goto B8;

    B14:
        UnresolvedCall();

    B15:

    B20:
        CallIndirect(x8);
        return Result();
    }

    private IDeckEditCardSelectViewModel GetMVOnlyDeckCardSelectDataShip(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = DeckListEditController.CurrentDeckData;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DeckEditCardSelectViewModel>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsWatchableMvVocal(MasterMusicVocalModel vocal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MusicUtility.HasAnyWatchableMv);

    B7:
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B6;
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x20 == 0) goto B10;
        MusicItemData.ChangeMusicVocal(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoConfirm.SetupVocalBgm);

    B10:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x20 == 0) goto B9;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        MusicItemData.ChangeMusicVocal(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B9;
        MusicSettingDataList.SaveToStorage(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicVideoConfirmContent.RefreshLiveMode);

    B9:
        UnresolvedCall();
    }

    private void OnClickChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MasterMusicVocalModel.Id;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.ChangeVocalSubWindowDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OnClickDecide()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.ScreenLayerMusicVideoConfirm.CheckLiveForMVOnlyDeck);

    B2:
        TailCall(Sekai.ScreenLayerMusicVideoConfirm.CheckLive);
    }

    private void OnClickMVOnlyDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        DeckListEditController.IsValidDeckEditCardSelect(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B11;
        DeckEditCardSelector.Close(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.DeckListEditController.OnClickMVOnlyDeckEditCardSelectDecide);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.DeckUtility.ShowConfirmRemoveSupportDeckMemberDialog);

    B11:
        UnresolvedCall();
    }

    protected override ScreenLayerHeader.MenuStateType OnClickMenu()
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B11;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B11;
        _ = DeckListEditController.CurrentDeckData;
        if (x0 == 0) goto B11;
        DeckView.DeckData.EnabledSaveDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CallIndirect(x9);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DeckUtility.ShowNotSavedDeckDialog(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    protected override void OnEventSetDeck()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B5;
        _ = DeckListEditController.CurrentDeckData;
        goto B9;

    B8:
        _ = ScreenLayerDeckEditBase.CurrentDeckData;

    B9:
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicVideoConfirmContent.OnEventSetDeck);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        TailCall(Sekai.MVOnlyDeckCacheData.SaveIsMusicVideoUseOnlyDeck);
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.OnExitStart(/* … */);
        if (x0 == 0) goto B18;
        MusicVideoConfirmContent.ExitStart(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x20 == 0) goto B18;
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
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x61
        if (ArmCondition.NE) goto B16;
        return;

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B18:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        // Generated implementations: 1, 16 bytes total.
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
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B6:
        if (w8 == 0) goto B16;

    B7:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;
        goto B29;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        if (x0 == 0) goto B29;
        ScreenLayerMusicVideoCellPhone.StopAllEffect(/* … */);
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B14:
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;

    B17:
        ScreenManager.GetNextUIScreenType(/* … */);
        if (x19 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B29;
        OutGameController.PlayBgm(/* … */);

    B25:
        // cmp w8, #2
        if (ArmCondition.NE) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        TailCall(Sekai.UserDataManager.SetMusicVideoWatchedDataFromMemorial);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B73;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x65
        if (ArmCondition.EQ) goto B70;
        // cmp w0, #0x61
        if (ArmCondition.NE) goto B71;
        if (x8 == 0) goto B67;
        if (w8 != 0) goto B22;
        goto B24;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B73;

    B15:
        if (x0 == 0) goto B67;
        DeckEditCardSelector.Initialize(/* … */);
        goto B73;

    B70:
        if (x8 == 0) goto B67;
        if (w8 == 0) goto B24;

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B73;

    B71:
        if (x8 == 0) goto B67;
        if (w8 != 0) goto B22;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B73;

    B25:
        if (x0 == 0) goto B67;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B67;
        DeckEditCardSelector.CloseImmediate(/* … */);

    B73:
        ScreenLayerDeckEditBase.OnInitComponent(/* … */);
        if (w9 == 0) goto B75;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        goto B34;

    B75:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B32:
        if (x0 == 0) goto B67;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.AddScreen(/* … */);

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = MasterMusicVocalModel.Id;
        if (x21 == 0) goto B67;
        ScreenLayerMusicVideoCellPhone.SetupFinalConfirm(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B67;
        ScreenLayerMusicVideoCellPhone.set_OnClickChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B67;
        ScreenLayerMusicVideoCellPhone.set_OnClickStart(/* … */);
        if (x0 == 0) goto B67;
        ScreenLayerMusicVideoCellPhone.PlayButtonEffect(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        if (x8 == 0) goto B67;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x21 == 0) goto B67;
        OutGameBGMController.LoadAndPlayAsync(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x20 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B65;
        // cmp x9, x1
        if (ArmCondition.NE) goto B64;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B66;

    B64:
        UnresolvedCall();

    B65:

    B66:
        TailCall(Unresolved);

    B67:
        UnresolvedCall();
    }

    private void OnResetMVOnlyData(CardDeckCutOutViewDataBase memberData)
    {
        if (x0 == 0) goto B4;
        _ = DeckListEditController.CurrentDeckData;
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        DeckView.DeckData.ResetDeckData(/* … */);
        MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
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
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerBackground.ChangeBackground);

    B8:
        UnresolvedCall();
    }

    private void OnSelectedMVOnlyDeckMember(CardDeckCutOutViewDataBase data)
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
        ScreenLayerMusicVideoConfirm.GetMVOnlyDeckCardSelectDataShip(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.DeckEditCardSelector.Open);

    B8:
        UnresolvedCall();
    }

    private void OnSwitchMVOnlyMemberSwapCheckBox(bool isOn)
    {
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        DeckListView.SetDeckSelectorCellButtonEnable(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = DeckListView.MvDeckCardView;
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckCardViewBase.SetActiveExpandClick);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnSwitchMemberSwapCheckBox(bool isOn)
    {
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = ScreenLayerDeckEditBase.DeckListView;
        if (x0 == 0) goto B9;
        _ = DeckListView.MvDeckCardView;
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeckCardViewBase.SetActiveExpandClick);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnToggleOff()
    {
        TailCall(Sekai.ScreenLayerMusicVideoConfirm.ChangeView);
    }

    private void OnToggleOn()
    {
        TailCall(Sekai.ScreenLayerMusicVideoConfirm.ChangeView);
    }

    public override void OnWillExit()
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.OnWillExit(/* … */);
        ScreenLayerMusicVideoConfirm.ChangeView(/* … */);
        if (x0 == 0) goto B24;
        DeckListEditController.ResetState(/* … */);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w8, #0xc
        if (ArmCondition.HI) goto B23;
        // tst w8, w9
        if (ArmCondition.EQ) goto B23;
        ScreenLayer.ScreenWillExitDone(/* … */);
        _ = ScreenLayerDeckEditBase.DeckListData;
        if (x0 == 0) goto B24;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B24;
        _ = DeckListEditController.CurrentDeckData;
        if (x0 == 0) goto B24;
        DeckView.DeckData.EnabledSaveDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B24;
        _ = DeckListEditController.CurrentDeckData;
        if (x0 == 0) goto B24;
        DeckView.DeckData.ConvertMVOnlyDeckCharacterLocalData(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        MVOnlyDeckCacheData.SaveToStorage(/* … */);
        goto B22;

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        DeckUtility.ShowNotSavedDeckDialog(/* … */);

    B22:
        MVOnlyDeckCacheData.SaveIsMusicVideoUseOnlyDeck(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void SetMVOnlyDeckEditCardSelect(CardDeckCutOutViewDataBase data)
    {
        if (x0 == 0) goto B3;
        DeckEditCardSelector.Close(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.DeckListEditController.OnClickMVOnlyDeckEditCardSelectDecide);

    B3:
        UnresolvedCall();
    }

    private void SetupMVOnlyDeckView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        DeckListEditController.CreateData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        DeckListEditController.SetCallback(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B17;
        DeckListEditController.Initialize(/* … */);
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B15;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B17;
        DeckEditCardSelector.CloseImmediate(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
    }

    protected override void SetupView()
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
        CallConstructor<MusicVideoConfirmContent.ContentData>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        MusicVideoConfirmContent.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w8, #0
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        ScreenLayerDeckEditBase.SetupView(/* … */);
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        DeckUtility.GetMainDeckId(/* … */);
        DeckView.DeckData.ConvertDeckIdToDeckIndex(/* … */);
        if (x21 == 0) goto B14;
        DeckListView.SetMainDeck(/* … */);
        ScreenLayerMusicVideoConfirm.SetupMVOnlyDeckView(/* … */);
        TailCall(Sekai.ScreenLayerMusicVideoConfirm.ChangeView);

    B14:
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

    private UniTask StartChangeUIScreen()
    {
        // Async MoveNext: 780 bytes, 38 blocks, 14 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: Sekai.ScreenLayerDeckEditBase.ExecuteEditAPI x1
        // Generated implementations: 2, 792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StartLive()
    {
        // Async MoveNext: 1500 bytes, 97 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.DeckView.DeckData.GetConvertedDeckId x1
        // Async call: Sekai.MusicVideoConfirmContent.StartLive x1
        // Async call: Sekai.ScreenLayerDeckEditBase.ExecuteEditAPI x1
        // Async call: Sekai.ScreenLayerDeckEditBase.get_CurrentDeckData x1
        // Async call: Sekai.ScreenLayerDeckEditBase.get_DeckListView x1
        // Async call: Sekai.ScreenLayerMusicVideoCellPhone.PlayTapEffect x1
        // Async call: Sekai.ScreenLayerMusicVideoCellPhone.PlayTransitionEffect x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void StartLiveForMVOnlyDeck()
    {
        // Async MoveNext: 1156 bytes, 83 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.DeckListEditController.get_CurrentDeckData x1
        // Async call: Sekai.DeckView.DeckData.ConvertMVOnlyDeckCharacterLocalData x1
        // Async call: Sekai.MVOnlyDeckCacheData.LoadFromStorage x1
        // Async call: Sekai.MVOnlyDeckCacheData.SaveToStorage x1
        // Async call: Sekai.MusicVideoConfirmContent.StartLiveForMVOnlyDeck x1
        // Async call: Sekai.ScreenLayerMusicVideoCellPhone.PlayTapEffect x1
        // Async call: Sekai.ScreenLayerMusicVideoCellPhone.PlayTransitionEffect x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected virtual void UpdateSelectedDataDisplay()
    {
        ScreenLayerMusicVideoConfirm.SetupVocalBgm(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B4;
        TailCall(Sekai.ScreenLayerMusicVideoCellPhone.SetupFinalConfirm);

    B4:
        UnresolvedCall();
    }

    protected override void UpdateView()
    {
        ScreenLayerDeckEditBase.UpdateView(/* … */);
        if (x0 == 0) goto B3;
        DeckListEditController.UpdateView(/* … */);
        ScreenLayerMusicVideoConfirm.ChangeView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicVideoConfirmContent.UpdateView);

    B3:
        UnresolvedCall();
    }

    public CategoryTabType get_CategoryTabType()
    {
        return Result();
    }

    private DeckView.DeckData get_CurrentMVOnlyDeckData()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckListEditController.get_CurrentDeckData);

    B5:
        UnresolvedCall();
    }

    private IEnumerable<MenuScreenType> get_ExcludePlayAreaBgmScreenTypes()
    {
        // Generated implementations: 8, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        return Result();
    }

    protected override bool get_IsAvailableCostumeSelection()
    {
        return Result();
    }

    public MusicItemData get_ItemData()
    {
        return Result();
    }

    protected override Nullable<LivePlayMode> get_LivePlayMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    public void set_CategoryTabType(CategoryTabType value)
    {
        return;
    }

    public void set_ItemData(MusicItemData value)
    {
        TailCall(Unresolved);
    }

}
