// Sekai.ScreenLayerMultiLiveMusicSelect
namespace Sekai;

class ScreenLayerMultiLiveMusicSelect
{
    public ScreenLayerMultiLiveMusicSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerMusicSelectBase..ctor);
    }

    private void AutoSelectFirstCustomMusicScores(MusicSettingDataList settingDataList)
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

    B2:
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x27 == 0) goto B53;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x22 == 0) goto B13;
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x19 == 0) goto B34;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x22 == 0) goto B32;
        if (x0 == 0) goto B35;
        MusicSettingData.SetCustomMusicScoreId(/* … */);
        goto B13;

    B28:

    B29:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B4;
        goto B55;

    B31:
        UnresolvedCall();
        goto B56;

    B32:
        UnresolvedCall();
        goto B56;

    B33:
        UnresolvedCall();
        goto B56;

    B34:
        UnresolvedCall();
        goto B56;

    B35:
        UnresolvedCall();
        goto B56;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w21, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B50:

    B51:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B58;
        return;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        goto B68;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:

    B68:
        // cmp w21, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        goto B51;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckMatchingStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B12;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        ScreenLayerMultiLiveMusicSelect.HandleMatchingError(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    protected override void CreateData()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        ScreenLayerMusicSelectBase.CreateSelectMusicCellData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicSelect.SetMusicCustomScoreDataDic);

    B2:
        UnresolvedCall();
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

    private void DisableScreenControl()
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    protected override bool GetIsCustomRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B8;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override LiveType GetLiveType()
    {
        TailCall(Sekai.Multiplay.MultiLiveUtility.GetLiveType);
    }

    protected override Dictionary<int, MusicSelectMusicCustomScoreData> GetMusicCustomScoreDataDic()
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

    private int GetRandomMusicId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        Multiplay.MultiLiveUtility.GetValidMusicIdArray(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private int[] GetReleasedMusicIds()
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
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
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private void HandleMatchingError(ErrorReason errorReason)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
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
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B10:
        // cmp w19, #0x197
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);

    B11:
        UnresolvedCall();
    }

    private void InitMusicSelectInformationByPartyMembers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeCustomRoomMusicScoreSelection()
    {
        MusicSettingDataList.LoadFromStorage(/* … */);
        ScreenLayerMultiLiveMusicSelect.RestoreSelectedCustomMusicScores(/* … */);
        ScreenLayerMultiLiveMusicSelect.AutoSelectFirstCustomMusicScores(/* … */);
        TailCall(Sekai.MusicSettingDataList.SaveToStorage);
    }

    protected override void LoadSortFilterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<MultiLiveMusicSelectSortFilterConfig>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicSelectSortFilterData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (x19 == 0) goto B8;
        TailCall(Sekai.MusicSelectSortFilterData.SetEnableExistCustomMusicScore);

    B8:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        ScreenLayerMultiLiveMusicSelect.SetupMatchingController(/* … */);
        ScreenLayerMultiLiveMusicSelect.CheckMatchingStatus(/* … */);
        if (w0 == 0) goto B15;
        ScreenLayerMultiLiveMusicSelect.InitMusicSelectInformationByPartyMembers(/* … */);
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.CreateMusicCustomScoreDataDic(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B14;
        MusicSettingDataList.LoadFromStorage(/* … */);
        ScreenLayerMultiLiveMusicSelect.RestoreSelectedCustomMusicScores(/* … */);
        ScreenLayerMultiLiveMusicSelect.AutoSelectFirstCustomMusicScores(/* … */);
        MusicSettingDataList.SaveToStorage(/* … */);

    B14:
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnBoot);

    B15:
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.TransitionMusicShuffle);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public void OnClickEntrust()
    {
        ScreenLayerMultiLiveMusicSelect.GetRandomMusicId(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.TransitionMusicShuffle);
    }

    private void OnCountEnd()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMultiLiveMusicSelect.GetRandomMusicId(/* … */);
        ScreenLayerMultiLiveMusicSelect.TransitionMusicShuffle(/* … */);
        if (x8 == 0) goto B5;
        _ = ClientConfig.MultiLive.AutoDisconnectTime;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.StartDisconnectCountDownTimer);

    B5:
        UnresolvedCall();
    }

    private void OnDissolutionParty()
    {
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.HandleMatchingError);
    }

    private void OnErrorDisconnected()
    {
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.HandleMatchingError);
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B27;
        ScreenLayerMusicSelectBase.OnExitStart(/* … */);
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B12;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B6:
        if (w8 == 0) goto B15;

    B7:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B16;
        goto B24;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMusicSelectBase.OnExitStart(/* … */);
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B13:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B16:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2a
        if (ArmCondition.NE) goto B18;
        return;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B24;
        ScreenLayerHeader.set_EnableButton(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B24:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        CallIndirect(x9);
        ScreenLayer.OnExited(/* … */);
        ScreenLayerMultiLiveMusicSelect.RemoveBackgroundScreenIfNeeded(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetNextUIScreenType(/* … */);
        CallIndirect(x9);
        // cmp w20, w0
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x0 == 0) goto B17;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetMusicShortName(/* … */);
        if (x19 == 0) goto B17;
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B17;
        TailCall(Sekai.OutGameController.PlayBgm);

    B17:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.CheckMatchingStatus);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMultiLiveMusicSelect.CheckMatchingStatus(/* … */);
        if (w0 == 0) goto B6;
        ScreenLayerMusicSelectBase.OnInitComponent(/* … */);
        ScreenLayerMultiLiveMusicSelect.SetupCellPhone(/* … */);
        ScreenLayerMultiLiveMusicSelect.SetupView(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MultiLive.MatchingRoom.ResetSelectedMusicProperty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnPlayerSelectMusic(string userId, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ScreenLayerMultiLiveMusicSelect.SetPartyInfo(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.CheckMatchingStatus);
    }

    private void OnSelectDifficulty(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B9;
        MultiDifficultySelectDialog.SetDifficulty(/* … */);

    B11:
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B9:
        UnresolvedCall();
    }

    private void OnUpdateCountDownTimer(int sec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMultiLiveCountDown.OnUpdateCountDownTimer);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayerMusicSelectBase.OnWillExit);
    }

    private void RemoveBackgroundScreenIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetNextUIScreenType(/* … */);
        CallIndirect(x9);
        // cmp w20, w0
        if (ArmCondition.NE) goto B12;

    B11:
        return;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B16:
        UnresolvedCall();
    }

    private void RestoreSelectedCustomMusicScores(MusicSettingDataList settingDataList)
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
        if (x20 == 0) goto B67;
        if (x0 == 0) goto B67;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x20 == 0) goto B62;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B63;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B18;

    B17:
        MusicSettingData.SetCustomMusicScoreId(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x2 == 0) goto B17;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B18;

    B33:

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B5;
        goto B65;

    B36:
        UnresolvedCall();
        goto B66;

    B37:
        UnresolvedCall();
        goto B66;

    B38:
        UnresolvedCall();
        goto B66;

    B39:
        UnresolvedCall();
        goto B66;

    B40:
        UnresolvedCall();
        goto B66;

    B41:
        UnresolvedCall();
        goto B66;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w20, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        goto B34;

    B59:

    B60:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B68;
        return;

    B62:
        UnresolvedCall();
        goto B66;

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B81;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:

    B81:
        // cmp w20, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        goto B60;

    B84:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B7;
        _ = MusicSelect.SelectedMusicId;
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    private void SetPartyInfo(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsHost(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.SetupCustomRoomHostView);

    B8:
        ScreenLayerMultiLiveMusicSelect.SetupPartyMembersView(/* … */);
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;

    B11:
        // cmp x20, w9, sxtw
        if (ArmCondition.GE) goto B16;
        // cmp w20, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B15;
        MultiLiveMusicSelectPlayerCell.Setup(/* … */);
        if (x8 != 0) goto B11;

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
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

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B19;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = MusicSelectSortFilterData.SortType;
        UnresolvedCall();
        CallConstructor<ScreenLayerMultiLiveCellPhone.MusicSelectData>(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B19;
        ScreenLayerMultiLiveCellPhone.SetupMusicSelect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        ScreenLayerMultiLiveCellPhone.set_OnClickDecide(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        ScreenLayerMultiLiveCellPhone.set_OnClickRandom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        TailCall(Sekai.ScreenLayerMultiLiveCellPhone.set_OnClickChangeVocal);

    B17:
        if (w8 != 0) goto B6;
        goto B5;

    B19:
        UnresolvedCall();
    }

    protected override void SetupCellPhoneView(MusicViewDataBase cellData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B37;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B6:
        if (x20 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x8 == 0) goto B40;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B28;
        goto B48;

    B25:
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenLayerMultiLiveCellPhone.SetupEmpty);

    B40:
        // cmp w8, #6
        if (ArmCondition.NE) goto B48;

    B28:
        if (x23 == 0) goto B16;
        _ = MasterMusicAllModel.ExistsAppend;
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B48;
        if (x0 == 0) goto B16;
        MusicSelectMusicCustomScoreData.HasSelectableCustomMusicScore(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        goto B34;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        MusicUtility.GetMultiLiveAvailableDifficulty(/* … */);

    B34:
        if (x0 == 0) goto B16;
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B16;
        _ = MusicSelectSortFilterData.SortType;
        UnresolvedCall();
        CallConstructor<ScreenLayerMultiLiveCellPhone.MusicSelectData>(/* … */);
        if (x0 == 0) goto B16;
        ScreenLayerMultiLiveCellPhone.SetMusicData(/* … */);

    B37:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupCustomRoomHostView(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x19 == 0) goto B25;
        goto B6;

    B5:
        if (x8 == 0) goto B27;

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B26;
        // cmp x22, x9
        if (ArmCondition.GE) goto B22;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B27;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B27;
        MultiLiveMusicSelectPlayerCell.Setup(/* … */);
        goto B5;

    B22:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B25:
        // cmp w8, #0
        if (ArmCondition.GT) goto B27;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void SetupEmptyCell(MultiLiveMusicSelectPlayerCell cell)
    {
        if (x1 == 0) goto B2;
        MultiLiveMusicSelectPlayerCell.Setup(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void SetupEmptyCells(int startIndex)
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w19, w9
        if (ArmCondition.GE) goto B7;
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B6;
        MultiLiveMusicSelectPlayerCell.Setup(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void SetupInitialDataFromSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B18;
        ScreenLayerMusicSelectBase.SetupInitialDataFromSetting(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        if (x8 == 0) goto B18;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x8 == 0) goto B18;
        goto B16;

    B13:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B17;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B18;
        goto B15;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B18:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    private void SetupPartyMembersView(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B12:
        if (x8 == 0) goto B8;
        // cmp w21, w9
        if (ArmCondition.HS) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B8;
        MultiLiveMusicSelectPlayerCell.Setup(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void SetupPlayerCell(MultiLiveMusicSelectPlayerCell cell, PlayerInfo playerInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B5;
        MultiLiveMusicSelectPlayerCell.Setup(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.StartCountDown(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveMusicSelect.SetPartyInfo);

    B9:
        UnresolvedCall();
    }

    private void ShowDifficultySelectDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Sekai.MultiDifficultySelectDialog.Setup);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void TransitionMusicShuffle(int musicId, bool isEntrust)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x0 == 0) goto B12;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToFixedMusic(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    protected override void UpdateMusicDisplayCellData(CategoryTabType categoryTabType, MusicSelectSortFilterData sortFilterData)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        ScreenLayerMusicSelectBase.UpdateMusicDisplayCellData(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B15:
        return;

    B10:
        UnresolvedCall();
    }

}
