// Sekai.ScreenLayerMultiLiveLoading
namespace Sekai;

class ScreenLayerMultiLiveLoading
{
    public ScreenLayerMultiLiveLoading()
    {
        TailCall(Sekai.ScreenLayerLiveLoadingBase..ctor);
    }

    private UniTask ExecuteMemberMultiLiveStartAPI()
    {
        // Async MoveNext: 1676 bytes, 90 blocks, 33 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsMasterClient x1
        // Async call: Sekai.MusicCollaborationUtility.CreateCollaborationMusicOutOfTermErrorHandler x1
        // Async call: Sekai.PostUserMultiLiveAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1788 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void FinishDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetBundleManager.StopDownloadCoroutine(/* … */);
        if (x8 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void HandleError(ErrorReason errorReason)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B12:
        if (w9 == 0) goto B15;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w9 != 0) goto B13;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B16:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);

    B11:
        UnresolvedCall();
    }

    private void NotifyCustomMusicScoreNotFound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnAllPlayerInGameReady()
    {
        // Async MoveNext: 1676 bytes, 105 blocks, 38 conditional branches.
        // Async call: AdjustManager.TrackEvent x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Multiplay.MultiLiveUtility.SaveConsumedBoostCount x1
        // Async call: Sekai.SceneManager.RequestScene x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x3
        // Async call: System.Int32.ToString x2
        // Generated implementations: 2, 1688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerMultiLiveLoading.SetupMatchingController(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnDissolutionParty()
    {
        TailCall(Sekai.ScreenLayerMultiLiveLoading.HandleError);
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.GE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B10:
        UnresolvedCall();
    }

    private IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 6, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnErrorDisconnected()
    {
        TailCall(Sekai.ScreenLayerMultiLiveLoading.HandleError);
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
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B12;
        OutGameController.PlayBgm(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMusicShortName(/* … */);
        if (x20 == 0) goto B13;
        SoundManager.UnloadSoundBundle(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
        goto B24;

    B13:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogException);

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishMasterMultiLivePrepareAPI(APICore<MultiLiveRequest, MultiLiveResponse> apiCore)
    {
        // Generated implementations: 2, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x19 == 0) goto B20;
        TailCall(Sekai.MultiLive.MatchingRoom.SuccessPrepareAPI);

    B21:
        if (x8 == 0) goto B20;
        MusicCollaborationUtility.IsCollaborationMusicOutOfTermError(/* … */);
        if (w0 == 0) goto B24;
        TailCall(Sekai.ScreenLayerMultiLiveLoading.OnInterruptionAPI);

    B24:
        if (w8 == 0) goto B27;
        LiveUtility.IsNotPublishMusicError(/* … */);
        if (w0 == 0) goto B28;

    B26:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.LiveUtility.OpenNotPublishMusicErrorDialog);

    B27:
        UnresolvedCall();
        LiveUtility.IsNotPublishMusicError(/* … */);
        if (w0 != 0) goto B26;

    B28:
        if (w8 == 0) goto B35;
        LiveUtility.IsCustomMusicScoreUnavailableError(/* … */);
        if (w0 == 0) goto B36;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailJumpIndirect(x2);

    B35:
        UnresolvedCall();
        LiveUtility.IsCustomMusicScoreUnavailableError(/* … */);
        if (w0 != 0) goto B30;

    B36:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(Sekai.LiveUtility.OpenStartLiveAPIErrorCancelDialog);

    B20:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishTransitionFadeOut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SceneManager.RequestScene);

    B6:
        UnresolvedCall();
    }

    private void OnFinishUserMultiLiveAPI(APICore<UserMultiLiveRequest, UserMultiLiveResponse> apiCore)
    {
        // Generated implementations: 2, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x0 == 0) goto B16;
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatusToInGameLiveReady);

    B17:
        if (x8 == 0) goto B16;
        MusicCollaborationUtility.IsCollaborationMusicOutOfTermError(/* … */);
        if (w0 == 0) goto B20;
        TailCall(Sekai.ScreenLayerMultiLiveLoading.OnInterruptionAPI);

    B20:
        if (w8 == 0) goto B23;
        LiveUtility.IsNotPublishMusicError(/* … */);
        if (w0 == 0) goto B24;

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B14;
        TailCall(Sekai.LiveUtility.OpenNotPublishMusicErrorDialog);

    B23:
        UnresolvedCall();
        LiveUtility.IsNotPublishMusicError(/* … */);
        if (w0 != 0) goto B22;

    B24:
        if (w8 == 0) goto B31;
        LiveUtility.IsCustomMusicScoreUnavailableError(/* … */);
        if (w0 == 0) goto B32;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
        TailCall(Sekai.LiveUtility.OpenNotPublishMusicErrorDialog);

    B31:
        UnresolvedCall();
        LiveUtility.IsCustomMusicScoreUnavailableError(/* … */);
        if (w0 != 0) goto B26;

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.LiveUtility.OpenStartLiveAPIErrorCancelDialog);

    B16:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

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
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        SoloLiveTransitionEffectContent.Setup(/* … */);
        ScreenLayerLiveLoadingBase.OnInitComponent(/* … */);
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B15;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B12:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B15;
        ScreenLayerMultiLiveLoading.SetupView(/* … */);
        ScreenLayerMultiLiveLoading.StartDownload(/* … */);
        TailCall(Sekai.InvitationUtility.CancelNoticeView);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);

    B16:
        UnresolvedCall();
    }

    private void OnInterruptionAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        MultiLive.MultiLiveRoomMatchingController.LeaveRoom(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        Multiplay.MultiLiveUtility.HideLoadScreen(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.TransitionMultiRoomSelect);

    B3:
        UnresolvedCall();
    }

    private void OnLoadCompleteAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x0 == 0) goto B20;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        ScreenLayerMultiLiveLoading.UpdateProgressSelf(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MultiLive.MatchingRoom.GetLiveId(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<PostMultiLiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        MusicCollaborationUtility.CreateCollaborationMusicOutOfTermErrorHandler(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);

    B18:
        return;

    B19:
        TailCall(Sekai.ScreenLayerMultiLiveLoading.HandleError);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B34;

    B22:
        UnresolvedCall();
        goto B34;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(CP.LogUtility.LogException);

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMainDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        // fcmp s0, s1
        // ccmp x1, #0, #0, ls
        if (ArmCondition.EQ) goto B5;
        TailCall(Sekai.ScreenLayerMultiLiveLoading.UpdateProgressSelf);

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

    private UniTaskVoid OnOkReceivedCustomMusicScoreNotFoundAsync()
    {
        // Async MoveNext: 1672 bytes, 110 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleManager.StopDownloadCoroutine x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.get_InRoom x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.RebuildScreen x1
        // Async call: Sekai.ScreenManager.RemoveScreenCoroutine x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnPreDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        TailCall(Sekai.ScreenLayerMultiLiveLoading.StartMainDownload);
    }

    private void OnPreDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        return;
    }

    private void OnPrepareAPIFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnReceiveCustomMusicScoreNotFound(string sendPlayerId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MultiLiveRoomBase.GetSelectedCustomScoreId(/* … */);
        if (x24 == 0) goto B26;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicSettingData.GetCustomMusicScoreId(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B27;
        MusicSettingData.SetCustomMusicScoreId(/* … */);

    B17:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        MusicSettingDataList.SaveToStorage(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B24;
        MultiLivePlayableCustomMusicScoresModel.RemoveScore(/* … */);

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        UserDataManager.RemoveCustomMusicScoreBookmark(/* … */);

    B26:
        ScreenLayerMultiLiveLoading.ShowCustomMusicScoreNotFoundDialog(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnUpdateLoadingProgress(string userId, float progress)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B14;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B12:
        return;

    B13:
        TailCall(Sekai.ScreenLayerMultiLiveLoading.UpdateProgress);

    B14:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private UniTask PlayTransitionEffect()
    {
        // Async MoveNext: 1260 bytes, 78 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ScreenLayerLiveLoadingBase.StartDummyTransitioner x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetPartyInfo(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        if (x8 == 0) goto B23;
        // cmp w21, w9
        if (ArmCondition.HS) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B23;
        MultiLiveLoadingPlayerCell.Setup(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;
        if (x8 != 0) goto B12;
        goto B23;

    B11:
        if (x8 == 0) goto B23;

    B12:

    B13:
        // cmp w21, w9
        if (ArmCondition.GE) goto B18;
        // cmp w21, w9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B23;
        MultiLiveLoadingPlayerCell.Empty(/* … */);
        if (x8 != 0) goto B13;

    B23:
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B23;
        ScreenLayerMultiLiveCellPhone.SetupLoadingContent(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B25;

    B30:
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
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B10:
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B25;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B26;
        TailCall(Unresolved);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MultiLive.MatchingRoom.GetDecidedPartyMusicId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B12;
        ScreenLayerMultiLiveCellPhone.SetupLoadingContent(/* … */);
        ScreenLayerMultiLiveLoading.SetPartyInfo(/* … */);
        if (x0 == 0) goto B12;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B11;
        Multiplay.MultiLiveUtility.GetCurrentMusicBundleName(/* … */);
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void ShowCustomMusicScoreNotFoundDialog()
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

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
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B10;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B10:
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
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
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
        // Async MoveNext: 4456 bytes, 251 blocks, 91 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x2
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x6
        // Async call: Sekai.AssetBundleNames.GetMusicVideoDataBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList x1
        // Async call: Sekai.BootAssetUtility.GetPrePreDownloadAssetBundleNameList x1
        // Async call: Sekai.CutInControlUtility.SetupCutInFlag x1
        // Async call: Sekai.LiveMusicData.set_MusicScore x1
        // Async call: Sekai.LiveUtility.ConvertToMusicScore x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader..ctor x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.ExecuteAsync x1
        // Async call: Sekai.ScreenLayerMultiLiveLoading.StartMainDownload x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.IsNullOrEmpty x3
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Generated implementations: 7, 4656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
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

    private void UpdateProgress(string userId, float progress)
    {
        if (x8 == 0) goto B11;
        goto B3;

    B2:
        if (x8 == 0) goto B11;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x22 == 0) goto B12;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        MultiLiveLoadingPlayerCell.UpdateProgress(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MultiLoadingContent.UpdateProgress(/* … */);
        goto B2;

    B10:
        return;

    B11:
        UnresolvedCall();
        goto B31;

    B12:
        UnresolvedCall();
        goto B31;

    B13:
        UnresolvedCall();
        goto B31;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator UpdateProgressCoroutine()
    {
        // Generated implementations: 6, 368 bytes total.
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
        TailCall(Sekai.ScreenLayerMultiLiveLoading.UpdateProgress);

    B8:
        UnresolvedCall();
    }

    public Action get_OnFinishedDownloadError()
    {
        return Result();
    }

    public void set_OnFinishedDownloadError(Action value)
    {
        TailCall(Unresolved);
    }

}
