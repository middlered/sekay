// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalLiveLoading
{
    public ScreenLayerCheerfulCarnivalLiveLoading()
    {
        TailCall(Sekai.ScreenLayerLiveLoadingBase..ctor);
    }

    private bool CanContinueTransitionLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        goto B15;

    B4:
        _ = CheerfulCarnival.MatchingController.Exists;
        if (w0 == 0) goto B15;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B9:
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B16;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B15;
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private void CreatePartyData(List<PlayerInfo> playerPartyMembers, List<PlayerInfo> rivalPartyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B5:
        // cmp w22, w8
        if (ArmCondition.GE) goto B10;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 != 0) goto B20;
        goto B19;

    B10:
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B14;

    B23:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 != 0) goto B23;

    B19:
        UnresolvedCall();

    B18:
        return;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CheerfulCarnival.MatchingController.Exists;
        if (w0 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x0 == 0) goto B47;
        if (x9 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B9:
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B47;
        UnresolvedCall();
        if (w9 == 0) goto B59;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B24:
        if (x8 == 0) goto B47;
        UnresolvedCall();
        goto B61;

    B27:
        ScreenLayer.ScreenBootDone(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B29:
        if (w8 == 0) goto B37;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        TailCall(CP.LogUtility.LogError);

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B37:
        UnresolvedCall();
        goto B30;

    B59:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B39:
        if (x8 == 0) goto B47;
        UnresolvedCall();

    B61:
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B47;
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B46;
        if (x8 == 0) goto B47;
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B46:
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B47:
        UnresolvedCall();
    }

    private void OnCancelStartAPI(bool showDialog, bool report)
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.OnErrorDisconnect);
    }

    private void OnCatchErrorDisconnect()
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.OnErrorDisconnect);
    }

    protected void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetBundleManager.StopDownloadCoroutine(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.OnErrorDisconnect);

    B7:
        UnresolvedCall();
    }

    private void OnErrorDisconnect(bool showErrorDialog, bool report = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w21 & (1UL << 0)) == 0) goto B5;

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B2;

    B5:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B3;

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B16:
        Multiplay.MultiLiveUtility.HideLoadScreen(/* … */);
        if (x8 != 0) goto B14;
        goto B3;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B11:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        Multiplay.MultiLiveUtility.HideLoadScreen(/* … */);
        if (x8 == 0) goto B3;

    B14:
        CallIndirect(x9);
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishStartAPI(APICore<PostUserStartLiveRequest, SuiteUserCommonResponse> apiCore)
    {
        // Generated implementations: 3, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B17:
        if (x8 == 0) goto B16;
        MusicCollaborationUtility.IsCollaborationMusicOutOfTermError(/* … */);
        if (w0 == 0) goto B7;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.OnErrorDisconnect);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        LiveUtility.IsNotPublishMusicError(/* … */);
        UnresolvedCall();
        if (w21 == 0) goto B13;
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.LiveUtility.OpenNotPublishMusicErrorDialog);

    B13:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(Sekai.LiveUtility.OpenStartLiveAPIErrorRetryCancelDialog);

    B16:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.OnErrorDisconnect);

    B2:
        return;
    }

    private void OnFinishTransitionFadeOut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.CanContinueTransitionLive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SceneManager.RequestScene);

    B18:
        LiveTransitioner.SafeForceFinish(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerLiveLoadingBase.OnInitComponent(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerLiveLoadingBase.OnInitComponent(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.SetupView(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.StartDownload);

    B15:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void OnLoadCompleteAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B65:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.UpdateProgressSelf(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B26;
        CheerfulCarnival.CarnivalRoomBase.GetLiveId(/* … */);
        if (x21 == 0) goto B27;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        if (x10 == 0) goto B30;
        if (x10 == 0) goto B31;
        if (x11 == 0) goto B32;
        if (x8 == 0) goto B33;
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B35;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PostUserStartLiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B36;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        MusicCollaborationUtility.CreateCollaborationMusicOutOfTermErrorHandler(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B23:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B61;

    B26:
        UnresolvedCall();
        goto B61;

    B27:
        UnresolvedCall();
        goto B61;

    B28:
        UnresolvedCall();
        goto B61;

    B29:
        UnresolvedCall();
        goto B61;

    B30:
        UnresolvedCall();
        goto B61;

    B31:
        UnresolvedCall();
        goto B61;

    B32:
        UnresolvedCall();
        goto B61;

    B33:
        UnresolvedCall();
        goto B61;

    B34:
        UnresolvedCall();
        goto B61;

    B35:
        UnresolvedCall();
        goto B61;

    B36:
        UnresolvedCall();
        goto B61;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        TailCall(CP.LogUtility.LogException);

    B60:
        UnresolvedCall();
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMainDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        // fcmp s0, s1
        // ccmp x1, #0, #0, ls
        if (ArmCondition.EQ) goto B5;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.UpdateProgressSelf);

    B5:
        UnresolvedCall();
    }

    private void OnMainDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        if (x1 == 0) goto B7;
        // fcmp s1, s0
        if (ArmCondition.HI) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnPreDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.StartMainDownload);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SetupView()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        CheerfulCarnival.CarnivalRoomBase.GetMusicId(/* … */);
        if (x20 == 0) goto B35;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B35;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueVsTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B35;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        if (x8 == 0) goto B35;
        if (x23 == 0) goto B35;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueVsTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B35;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x24 == 0) goto B35;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.CreatePartyData(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        ScreenLayerCheerfulLiveCellPhone.SetupLoadingContent(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B34;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B32:
        if (x19 == 0) goto B35;
        ScreenLayerHeader.HideScreen(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void StartDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<MusicVocalAssetCacheInfoUpdater>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(/* … */);
        MusicVocalAssetCacheInfoUpdater.Save(/* … */);
        MVSaveSettingUtility.AddMVCache(/* … */);
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private UniTaskVoid StartDownloadAsync(CancellationToken ct)
    {
        // Async MoveNext: 2564 bytes, 138 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x2
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x4
        // Async call: Sekai.AssetBundleNames.GetMusicVideoDataBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList x1
        // Async call: Sekai.BootAssetUtility.GetPrePreDownloadAssetBundleNameList x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.StartMainDownload x1
        // Async call: Sekai.CutInControlUtility.SetupCutInFlag x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 6, 2616 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void StartMainDownload()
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
        if (x0 == 0) goto B11;
        BootAssetUtility.GetDownloadAssetBundleNameList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x24 == 0) goto B11;
        AssetBundleManager.StartBundleListDownload(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B11:
        UnresolvedCall();
    }

    private void TransitionLive()
    {
        // Async MoveNext: 1112 bytes, 74 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.CanContinueTransitionLive x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.SaveConsumedBoostCount x1
        // Async call: Sekai.ScreenLayerLiveLoadingBase.StartTransition x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdateProgress(string userId, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B16;
        // fcmp s8, s0
        ScreenLayerCheerfulLiveCellPhone.UpdatePlayerTeamLoadingProgress(/* … */);

    B8:
        return;

    B9:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B18;
        // fcmp s8, s0
        ScreenLayerCheerfulLiveCellPhone.UpdateRivalTeamLoadingProgress(/* … */);
        goto B8;

    B14:
        UnresolvedCall();
        goto B33;

    B15:
        UnresolvedCall();
        goto B33;

    B16:
        UnresolvedCall();
        goto B33;

    B17:
        UnresolvedCall();
        goto B33;

    B18:
        UnresolvedCall();
        goto B33;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogException(/* … */);
        return;

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator UpdateProgressCoroutine()
    {
        // Generated implementations: 6, 356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void UpdateProgressSelf(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.Int64.ToString(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading.UpdateProgress);

    B8:
        UnresolvedCall();
    }

    public Action<bool> get_OnFinishedError()
    {
        return Result();
    }

    public void set_OnFinishedError(Action<bool> value)
    {
        TailCall(Unresolved);
    }

}
