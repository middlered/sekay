// Sekai.ScreenLayerMultiLiveMusicShuffle
namespace Sekai;

class ScreenLayerMultiLiveMusicShuffle
{
    public ScreenLayerMultiLiveMusicShuffle()
    {
        TailCall(Sekai.ScreenLayerMultiLiveBase..ctor);
    }

    private void CreateMusicListViewData(string targetUserId = "")
    {
        // Generated implementations: 1, 212 bytes total.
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

    B2:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        if (w8 == 0) goto B74;
        if (x21 != 0) goto B75;
        goto B13;

    B74:
        UnresolvedCall();
        if (x21 != 0) goto B75;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MultiLive.MatchingRoom.GetPlayerSelectedMusicId(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MultiLive.MatchingRoom.IsEntrustSelection(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListCell.ViewData>(/* … */);
        if (x24 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B86;

    B35:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B86;
        System.String.op_Equality(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B86;
        MusicSelectionTypeExtensions.IsEach(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        goto B86;

    B39:
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B86;
        System.String.op_Equality(/* … */);

    B86:
        // cmp w25, #0
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        if (w21 == 0) goto B52;
        MusicSelectionTypeExtensions.IsEach(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;

    B52:

    B90:
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x20, x8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.LT) goto B19;
        goto B93;

    B58:
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B90;
        System.String.op_Equality(/* … */);
        goto B90;

    B60:

    B93:
        // cmp x20, #4
        if (ArmCondition.HI) goto B68;
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListCell.ViewData>(/* … */);
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (x22 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x20, x8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();
        // cmp x22, #5
        if (ArmCondition.EQ) goto B68;
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListCell.ViewData>(/* … */);
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (x23 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x22, x8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();
        // cmp x22, #5
        if (ArmCondition.EQ) goto B68;
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListCell.ViewData>(/* … */);
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (x23 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x22, x8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();
        // cmp x22, #5
        if (ArmCondition.EQ) goto B68;
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListCell.ViewData>(/* … */);
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (x23 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x22, x8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();
        // cmp x20, #5
        if (ArmCondition.EQ) goto B68;
        UnresolvedCall();
        CallConstructor<MultiLiveMusicShuffleListCell.ViewData>(/* … */);
        if (x19 == 0) goto B69;
        UnresolvedCall();
        if (x21 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B70;
        // cmp x20, x8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();

    B68:
        return;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();

    B71:
        UnresolvedCall();
    }

    private void DoShuffle()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator ExecuteGetOtherPlayerCustomScore()
    {
        // Generated implementations: 9, 1564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private bool FinishedLoadJacket()
    {
        // cmp w8, #1
        return Result();
    }

    private void GoToFinalConfirmationScreen()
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
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    private void HandleError(ErrorReason errorReason)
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
        System.String.Format(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B4:
        if (w8 == 0) goto B14;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogError(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B20;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        goto B5;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private bool IsJustSelected(string memberUserId, string targetUserId, string selfUserId, string masterPlayerKey, bool isCustomRoom, MusicSelectionType musicSelectionType)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B2;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B2;
        if (w22 == 0) goto B2;
        MusicSelectionTypeExtensions.IsEach(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B2;
        TailCall(System.String.op_Equality);
    }

    private bool IsNextUIForward()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2f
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

    private void LoadJacketAssetBundle()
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
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (w8 == 0) goto B28;

    B5:
        CP.LogUtility.LogError(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B19;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B32;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        goto B6;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B28:
        UnresolvedCall();
        goto B5;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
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

    B2:
        ScreenLayerMultiLiveMusicShuffle.SetupStampScreen(/* … */);
        ScreenLayerMultiLiveMusicShuffle.SetupMatchingController(/* … */);
        if (x0 == 0) goto B17;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x0 == 0) goto B17;
        UnresolvedCall();

    B16:
        ScreenLayerMultiLiveMusicShuffle.SetupMusicListView(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B17:
        UnresolvedCall();
    }

    private void OnChangeCenterCell(ListViewItem item)
    {
        // cmp w8, #1
        if (ArmCondition.HI) goto B6;
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x8 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        TailCall(Sekai.MultiLiveMusicShuffleListCell.Setup);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnDissolutionParty()
    {
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        TailCall(Sekai.ScreenLayerMultiLiveMusicShuffle.HandleError);
    }

    private void OnErrorDisconnected()
    {
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        TailCall(Sekai.ScreenLayerMultiLiveMusicShuffle.HandleError);
    }

    protected virtual void OnExecuteSnapEnd()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        ScreenLayerMultiLiveBase.OnExitStart(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B22;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;

    B8:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2f
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B22;
        ScreenLayerHeader.set_EnableButton(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2f
        if (ArmCondition.NE) goto B20;
        return;

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B22:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B41;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B41;

    B8:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2f
        if (ArmCondition.NE) goto B42;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B27;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B41;
        TailCall(Sekai.OutGameController.PlayBgm);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B17:
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B27;
        MultiLive.MatchingRoom.GetDecidedPartyMusicId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleNames.GetMusicShortName(/* … */);
        if (x19 == 0) goto B41;
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B27:
        ScreenLayerMultiLiveMusicShuffle.HandleError(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B29:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B31:
        if (w8 == 0) goto B39;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveMusicShuffle.HandleError);

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B41:
        UnresolvedCall();
    }

    private void OnFinishShuffle()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedLoadJacketAssetBundle(AssetManager.BundleElement element)
    {
        return;
    }

    private void OnFixedSelectMusicAll()
    {
        TailCall(Sekai.ScreenLayerMultiLiveMusicShuffle.PrepareToShuffle);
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

    B2:
        ScreenLayerMultiLiveMusicShuffle.CreateMusicListViewData(/* … */);
        if (x0 == 0) goto B20;
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B20;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;

    B8:
        ScreenLayerMultiLiveMusicShuffle.SetupView(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerMultiLiveBase.OnInitComponent(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        ScreenLayerMultiLiveCellPhone.SetupMusicShuffle(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        MultiLiveMusicShuffleListCell.Initialize(/* … */);
        TailCall(Sekai.MultiLiveMusicShuffleListCell.SetSelectingReferenceTween);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void OnLoadedJacket(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        // cmp w8, #8
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B9;
        // cmp x10, x9
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 != 0) goto B10;
        goto B13;

    B8:
        return;

    B9:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B13;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        UnresolvedCall();
    }

    private void OnPlayerSelectMusic(string userId, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnUpdateCountDownTimer(int sec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        return;

    B12:
        TailCall(Sekai.ScreenLayerMultiLiveCountDown.OnUpdateCountDownTimer);

    B10:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private IEnumerator PlayerSelectMusic(string userId, int musicId)
    {
        // Generated implementations: 6, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PrepareToShuffle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        ScreenLayerMultiLiveMusicShuffle.UpdateSelecting(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MultiLive.MatchingRoom.GetShuffleMusicIds(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MultiLive.MultiLiveRoomBase.StopCountDownTimer(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MultiLive.MatchingRoom.MoveToShuffleRoomStep);

    B9:
        UnresolvedCall();
    }

    private void RemoveStampScreen()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B10:
        UnresolvedCall();
    }

    private void SetFixedMusic(int musicId, Action<AssetManager.BundleElement> onLoadedJacket)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiLiveMusicShuffleFixedMusic.Setup);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMultiLiveMusicShuffle.DataShip ds)
    {
        TailCall(Unresolved);
    }

    private void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B21;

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B8:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private void SetupMusicListView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x20 != 0) goto B6;
        goto B11;

    B4:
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
        if (x20 == 0) goto B11;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void SetupStampScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerStamp.SetStampSize(/* … */);
        if (x8 == 0) goto B11;
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B13;
        MultiLiveMusicShuffleListView.SkipHighlightTweenListViewItem(/* … */);
        if (x0 == 0) goto B13;
        MultiLiveMusicShuffleListView.EndHighlightListViewItem(/* … */);
        if (x1 == 0) goto B8;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        ScreenLayerMultiLiveMusicShuffle.UpdateSelecting(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.RemoveScreen(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.MultiLiveMusicShuffleFixedMusic.Setup);

    B13:
        UnresolvedCall();
    }

    private bool ShouldShowMusicName(string memberUserId, string masterPlayerKey, bool isCustomRoom, MusicSelectionType musicSelectionType)
    {
        if (w3 == 0) goto B4;
        MusicSelectionTypeExtensions.IsEach(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B3:
        return Result();

    B4:
        return Result();

    B5:
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B3;
        TailCall(System.String.op_Equality);
    }

    private IEnumerator Shuffle()
    {
        // Generated implementations: 6, 3012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void UpdateRandomFixedMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        // cmp w1, #0
        if (ArmCondition.LE) goto B7;
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        MultiLiveMusicShuffleFixedMusic.Setup(/* … */);
        return;

    B7:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B9:
        if (w8 == 0) goto B26;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.MultiLiveMusicShuffleFixedMusic.Setup);

    B16:
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        // cmp w21, w8
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;

    B22:
        MultiLiveMusicShuffleFixedMusic.Setup(/* … */);
        if (x0 == 0) goto B28;
        ScreenLayerMultiLiveCellPhone.UpdateJacket(/* … */);
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B28:
        UnresolvedCall();
    }

    private void UpdateSelecting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        // cmp w0, #0
        goto B26;

    B11:

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsRandom(/* … */);
        goto B22;

    B21:

    B22:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private void UpdateStampPoint()
    {
        if (x0 == 0) goto B7;
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
