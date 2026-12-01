// Sekai.MusicVideoConfirmContent
namespace Sekai;

class MusicVideoConfirmContent
{
    public MusicVideoConfirmContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateData(DeckListView.DeckListData deckListData)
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
        if (x19 == 0) goto B25;
        if (x8 == 0) goto B25;

    B5:
        // cmp w23, w9
        if (ArmCondition.GE) goto B26;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        // cmp w23, w9
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x21 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.LT) goto B23;
        // cmp x10, x8
        // cmp x10, #8
        if (ArmCondition.HS) goto B18;
        goto B20;

    B16:
        // cmp w9, #0
        if (ArmCondition.LE) goto B23;
        goto B25;

    B18:

    B19:
        if (ArmCondition.NE) goto B19;

    B20:

    B21:
        // cmp x8, x10
        if (ArmCondition.EQ) goto B27;
        // cmp x9, x10
        if (ArmCondition.NE) goto B21;

    B23:
        DeckView.DeckData.GetConvertedDeckId(/* … */);
        if (x22 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B5;

    B25:
        UnresolvedCall();

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void ExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B13:
        if (x20 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        TailCall(Unresolved);
    }

    public void Initialize(MusicVideoConfirmContent.ContentData contentData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        MusicVideoConfirmContent.InitializeFormation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MasterMusicVocalModel.Id;
        if (x21 == 0) goto B15;
        LiveModeButton.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B12;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B14;

    B12:
        UnresolvedCall();

    B13:

    B14:
        UnresolvedCall();
        TailCall(Sekai.MusicVideoConfirmContent.SetupVocalView);

    B15:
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
        if (x8 == 0) goto B19;
        // cmp w9, #6
        if (ArmCondition.NE) goto B20;
        if (x9 == 0) goto B19;
        if (x9 == 0) goto B19;
        if (x9 == 0) goto B19;
        goto B10;

    B8:
        DeckDanceFormationCell.SetFormationPoint(/* … */);

    B9:
        if (x8 == 0) goto B19;

    B10:
        // cmp w20, w9
        if (ArmCondition.GE) goto B31;
        if (x0 == 0) goto B19;
        DeckDanceFormationCell.SetDancerCount(/* … */);
        if (x8 == 0) goto B19;
        // cmp w20, w9
        if (ArmCondition.HS) goto B32;
        if (x0 == 0) goto B19;
        // cmp w20, w21
        DeckDanceFormationCell.SetJoin(/* … */);
        // cmp w20, w21
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B19;
        // cmp w20, w9
        if (ArmCondition.HS) goto B32;
        if (x0 != 0) goto B8;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B24:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B27:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w9 == 0) goto B30;
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 != 0) goto B9;
        goto B23;

    B30:
        UnresolvedCall();
        MusicUtility.CheckDifferentDefaultMusic(/* … */);
        if (w0 == 0) goto B23;

    B9:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B33;
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B22;

    B33:
        UnresolvedCall();
        MusicUtility.CheckChangedVocal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B15:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B26;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = MasterMusicVocalModel.MusicId;
        if (x21 == 0) goto B26;
        MusicItemData.ChangeMusicVocal(/* … */);
        MusicVideoConfirmContent.SetupVocalBgm(/* … */);

    B22:
        MusicVideoConfirmContent.SetupVocalView(/* … */);

    B23:
        if (x20 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B26;
        TailCall(Sekai.LiveModeButton.Setup);

    B26:
        UnresolvedCall();
    }

    private void OnChangeOriginalMv(bool isOn)
    {
        return;
    }

    private void OnChangeVocal()
    {
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    public void OnClickDecide()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnEventSetDeck(DeckView.DeckData currentDeckData)
    {
        TailCall(Sekai.MusicVideoConfirmContent.UpdateFormation);
    }

    public void RefreshLiveMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B10;
        TailCall(Sekai.LiveModeButton.Setup);

    B10:
        UnresolvedCall();
    }

    public void SetCheckedTransitionLive(bool checkedTransitionLive)
    {
        return;
    }

    private void SetupVocalBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterMusicVocalModel.AssetBundleName;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B12:
        UnresolvedCall();
    }

    private void SetupVocalView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B30;
        _ = ApplicationLocalSettings.DefaultMusicType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B30;
        OriginalMemberButton.RemoveIcon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B17;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 == 0) goto B16;
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x0 == 0) goto B30;
        OriginalMemberButton.SetIcon(/* … */);
        if (x8 == 0) goto B30;
        // cmp w8, #5
        goto B20;

    B16:
        UnresolvedCall();
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 != 0) goto B13;

    B17:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B30;
        OriginalMemberButton.set_IsCheckOn(/* … */);
        goto B28;

    B26:
        if (x0 == 0) goto B30;
        OriginalMemberButton.set_IsCheckOn(/* … */);

    B28:

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public void StartLive(bool deckRet, int currentDeckIndex, int currentDeckId)
    {
        // Async MoveNext: 252 bytes, 15 blocks, 5 conditional branches.
        // Async call: Sekai.MusicVideoConfirmContent.TransitionLive x1
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void StartLiveForMVOnlyDeck()
    {
        // Async MoveNext: 212 bytes, 9 blocks, 3 conditional branches.
        // Async call: Sekai.MusicVideoConfirmContent.TransitionLiveForMVOnlyDeck x1
        // Generated implementations: 2, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void TransitionLive(int currentDeckIndex, int currentDeckId)
    {
        // Generated implementations: 2, 64 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B80;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B67;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B80;
        if (x9 == 0) goto B80;
        if (x9 == 0) goto B80;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B80;
        System.String.ToLower(/* … */);
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<MusicVideoLiveBootData>(/* … */);
        if (x22 == 0) goto B80;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        LiveModeButton.Get(/* … */);
        if (x22 == 0) goto B80;
        LiveBootDataBase.SetLiveMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x22 == 0) goto B80;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B80;
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B32;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B31;
        if (x0 == 0) goto B80;

    B31:
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B80;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B80;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x9 == 0) goto B80;
        if (x9 == 0) goto B80;
        if (x10 == 0) goto B80;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        AdjustManager.TrackEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicVideoWatchedData>(/* … */);
        if (x20 == 0) goto B80;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x9 == 0) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x19 == 0) goto B80;
        goto B75;

    B67:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B76;
        if ((w8 & (1UL << 0)) == 0) goto B77;

    B69:
        if (w8 == 0) goto B78;

    B70:
        if ((w8 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CP.LogUtility.LogError(/* … */);

    B75:
        return;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B69;

    B77:
        UnresolvedCall();
        if (w8 != 0) goto B70;

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B80:
        UnresolvedCall();
    }

    private void TransitionLiveForMVOnlyDeck()
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (x8 == 0) goto B61;
        if (x9 == 0) goto B61;
        if (x9 == 0) goto B61;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B61;
        System.String.ToLower(/* … */);
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = MasterMusicVocalModel.Id;
        UnresolvedCall();
        CallConstructor<MusicVideoLiveBootData>(/* … */);
        if (x20 == 0) goto B61;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        LiveModeButton.Get(/* … */);
        if (x20 == 0) goto B61;
        LiveBootDataBase.SetLiveMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x20 == 0) goto B61;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B26;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        if (x0 == 0) goto B61;

    B25:
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B61;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B61;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x9 == 0) goto B61;
        if (x9 == 0) goto B61;
        if (x10 == 0) goto B61;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        AdjustManager.TrackEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicVideoWatchedData>(/* … */);
        if (x20 == 0) goto B61;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x9 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x19 == 0) goto B61;
        return;

    B61:
        UnresolvedCall();
    }

    private void UpdateFormation(DeckView.DeckData currentDeckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        // cmp w8, #6
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B18;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.MusicVideoConfirmContent.UpdateFormationPoint);

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateFormationPoint(DeckView.DeckData currentDeckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x19 == 0) goto B21;
        goto B9;

    B25:
        DeckDanceFormationCell.SetFormationPoint(/* … */);

    B8:
        if (x8 == 0) goto B27;

    B9:
        // cmp w22, w8
        if (ArmCondition.GE) goto B22;
        DeckView.DeckData.ConvertDeckIndexToDeckId(/* … */);
        if (x21 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        // cmp w22, w9
        if (ArmCondition.HS) goto B23;
        if (x9 == 0) goto B27;
        // cmp w22, w10
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B27;
        // cmp w21, w24
        DeckDanceFormationCell.SetJoin(/* … */);
        // cmp w21, w24
        if (ArmCondition.GE) goto B8;
        if (x8 == 0) goto B27;
        // cmp w22, w9
        if (ArmCondition.HS) goto B23;
        if (x0 != 0) goto B25;

    B27:
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.GE) goto B27;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void UpdateView(MusicItemData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public bool get_CheckedTransitionLive()
    {
        return Result();
    }

    public bool get_IsActiveMvDeck()
    {
        return Result();
    }

    private MusicItemData get_ItemData()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public LiveSettingData.LiveModeType get_LiveMode()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveModeButton.Get);

    B5:
        UnresolvedCall();
    }

    private void set_IsActiveMvDeck(bool value)
    {
        return;
    }

}
