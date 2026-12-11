// Sekai.RankLive.Result.ScreenLayerRankLiveResult
namespace Sekai.RankLive.Result;

class ScreenLayerRankLiveResult
{
    public ScreenLayerRankLiveResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveResultBase..ctor);
    }

    public void ChangeStateTo(ScreenLayerRankLiveResult.ResultState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B5;
        // cmp w19, #4
        ScreenShotCameraController.SetPosition(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void ChangeToHomeAfterLoadingCover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.GetLoadingScreenHoldingCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.ReleaseLoadingScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B16:
        if (w8 == 0) goto B22;

    B17:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B23;
        goto B24;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B20:
        if (x19 == 0) goto B24;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B23:
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B24:
        UnresolvedCall();
    }

    private void ExecuteFinishAPI(long userId, int seasonId, string liveId, IngameResultJson myScore, IngameResultJson rivalScore, MusicCategory musicCategory, bool isMirrored)
    {
        // Generated implementations: 1, 292 bytes total.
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
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B7;
        RankMatchUtility.GetJwtEncodedScore(/* … */);
        RankMatchUtility.GetJwtEncodedScore(/* … */);
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<RankLive.RankLiveFinishAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void ExecuteResultAPI(long userId, int seasonId, string liveId, IngameResultJson myScore, IngameResultJson rivalScore, MusicCategory musicCategory, bool isMirrored)
    {
        // Generated implementations: 1, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        RankMatchUtility.GetJwtEncodedScore(/* … */);
        RankMatchUtility.GetJwtEncodedScore(/* … */);
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.RankLiveResultAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B5;
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void HideStamp()
    {
        TailCall(Sekai.Multiplay.MultiLiveUtility.RemoveStampScreen);
    }

    public override bool IsPlayingResultVoice()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign LiveFinishAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        // Generated implementations: 1, 340 bytes total.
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
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B33;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B22;
        if (x20 == 0) goto B33;
        if (x8 == 0) goto B33;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B9:
        TailJumpIndirect(x3);

    B10:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B16:
        if (w8 == 0) goto B13;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:

    B34:
        return Result();

    B35:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        UnresolvedCall();
        CallConstructor<GetSuiteUserAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x23 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B33;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        goto B34;

    B33:
        UnresolvedCall();
    }

    protected override APIErrorHandleActionAssign LiveResultAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B25;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B18;
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B9:
        TailJumpIndirect(x3);

    B10:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        TailJumpIndirect(x2);

    B25:
        UnresolvedCall();
    }

    protected override APIErrorHandleActionAssign LiveResultInvalidLiveErrorHandler(string errorCode)
    {
        // Generated implementations: 2, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        RankLive.Result.ScreenLayerRankLiveResult.SafelyDisconnectAndCleanUp(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 4052 bytes, 260 blocks, 99 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.EventBreakTimeController.Initialize x1
        // Async call: Sekai.RankLive.Realtime.LiveRankMatchController.DestroySelf x1
        // Async call: Sekai.RankLive.Realtime.LiveRankMatchController.get_Exist x1
        // Async call: Sekai.RankLive.Realtime.LiveRankMatchController.get_Instance x1
        // Async call: Sekai.RankLive.Realtime.MatchingHealthCheckRequest..ctor x1
        // Async call: Sekai.RankLive.Realtime.RankMatchRoomMatchingController.TakeOver x1
        // Async call: Sekai.RankLive.Realtime.RankMatchRoomMatchingController.get_Instance x3
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.OnCatchDisconnected x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.SafelyDisconnectAndCleanUp x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x4
        // Async call: Sekai.ScreenLayerLiveResultBase.OnBoot x1
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x2
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Delegate.Combine x4
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Async call: UnityEngine.Events.UnityAction..ctor x2
        // Async call: UnityEngine.Events.UnityEvent.AddListener x2
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 5, 4644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnCatchDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        // Generated implementations: 2, 460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B9;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B9;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.SafelyDisconnectAndCleanUp);

    B9:
        UnresolvedCall();
    }

    private void OnClickGoToEventButton()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B12;
        if (x20 == 0) goto B13;

    B9:
        if (x19 == 0) goto B16;

    B10:
        TailCall(Sekai.ScreenManager.ShowBackground);

    B11:
        return;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B16:
        UnresolvedCall();
    }

    private void OnClickToRankTopButton()
    {
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.TransitionMatching);
    }

    protected override void OnEndScreenShot()
    {
        if (x0 == 0) goto B2;
        Result.RankLiveScorePanel.SetProfileButtonActive(/* … */);
        TailCall(Sekai.ScreenLayerLiveResultBase.OnEndScreenShot);

    B2:
        UnresolvedCall();
    }

    public void OnEventResultEnd()
    {
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.TransitionToHome);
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
        ScreenLayerLiveResultBase.OnExited(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Result.ResultCharacter3D.DestroyModel);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        ScreenLayerLiveResultBase.OnFinishStartAnimation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.TransitionToHome);

    B2:
        return;
    }

    protected override void OnInitComponent()
    {
        ScreenLayerLiveResultBase.OnInitComponent(/* … */);
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.OnStartResult);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnPushedOpenProfileButton(long userId)
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnPushedOpenProfileButton);
    }

    private void OnReceiveDisconnectResponse(ResponseStatus status, Response<MatchMakeDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;
        // cmp w8, #7
        if (ArmCondition.GT) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.OnCatchDisconnected);

    B12:
        UnresolvedCall();
        CallConstructor<RankLive.IngameResultJson>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    private void OnReceiveRivalScore(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void OnResponseHealthCheck(ResponseStatus status, Response<MatchMakeDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B22;
        // cmp w8, #5
        if (ArmCondition.NE) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B24;

    B5:
        return;

    B24:
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if ((w9 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        CallConstructor<RankLive.IngameResultJson>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x19 == 0) goto B22;
        return;

    B17:
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.OnCatchDisconnected);

    B18:
        System.Int64.TryParse(/* … */);
        if (w0 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B22;
        return;

    B22:
        UnresolvedCall();
    }

    private void OnResponseUpdateRoomStep(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnResultAPIError()
    {
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.OnCatchDisconnected);
    }

    public void OnRewardEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B10;
        ScreenShotCameraController.SetPosition(/* … */);
        return;

    B9:
        RankLive.Result.ScreenLayerRankLiveResult.TransitionToHome(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnStartResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowWarningRankMatchCheatUserDialog);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<MultiPlayCommonLiveClearData>(/* … */);
        UnresolvedCall();
        RankLive.Result.ScreenLayerRankLiveResult.SetupInheritLimitData(/* … */);
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnStartScreenShot()
    {
        if (x0 == 0) goto B2;
        Result.RankLiveScorePanel.SetProfileButtonActive(/* … */);
        TailCall(Sekai.ScreenLayerLiveResultBase.OnStartScreenShot);

    B2:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.SafelyDisconnectAndCleanUp);

    B5:
        UnresolvedCall();
    }

    private void SafelyCancelPreProcess()
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B2:
        return;

    B7:
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SafelyDisconnectAndCleanUp(Action onDisconnected)
    {
        // Generated implementations: 1, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Exist;
        if (w0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B38;
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B15;

    B11:
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:

    B15:
        CallIndirect(x8);
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x9 != 0) goto B26;
        goto B29;

    B25:
        if (x9 == 0) goto B29;

    B26:

    B27:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        TailJumpIndirect(x4);

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public void SetActiveGoToEventButton(bool isActive)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B6:
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B8:
        UnresolvedCall();
    }

    public void SetActiveToRankTopButton(bool isActive)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B8:
        UnresolvedCall();
    }

    protected override void SetScreenData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x23 == 0) goto B64;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        Core.Live.ScoreGaugeCalculator.GetScoreRank(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x8 == 0) goto B64;
        if (x20 == 0) goto B64;
        if (x9 == 0) goto B64;
        if (x10 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B64;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x8 == 0) goto B86;
        if (x28 != 0) goto B78;
        goto B64;

    B86:
        if (x28 == 0) goto B64;

    B78:
        UnresolvedCall();
        CallConstructor<Result.SoloLiveMusicInfo.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.SoloLiveMusicInfo.SetData(/* … */);
        if (x0 == 0) goto B64;
        Result.SoloLiveResultScoreGauge.Setup(/* … */);
        if (x0 == 0) goto B64;
        Result.SoloLiveResultScoreGauge.UpdateTotalScore(/* … */);
        UnresolvedCall();
        CallConstructor<Result.RankLiveResultTop.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.RankLiveResultTop.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        goto B33;

    B32:

    B33:
        _ = RankLive.RankLiveResultResponse.Result;
        UnresolvedCall();
        CallConstructor<Result.RankLiveScoreResult.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.RankLiveScoreResult.SetData(/* … */);
        _ = RankLive.RankLiveResultResponse.Result;
        UnresolvedCall();
        CallConstructor<Result.RankLiveBattleResult.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.RankLiveBattleResult.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x9 == 0) goto B64;
        // cmp w9, #1
        if (ArmCondition.NE) goto B44;
        goto B89;

    B44:

    B89:
        UnresolvedCall();
        CallConstructor<Result.RankLiveScorePanel.Data>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B64;
        Result.RankLiveScorePanel.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<Result.RankLivePointResult.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.RankLivePointResult.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<Result.LiveReward.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.LiveReward.SetData(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        DeckUtility.GetMainDeck(/* … */);
        UnresolvedCall();
        CallConstructor<Result.ExpReward.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.ExpReward.SetData(/* … */);
        if (x0 == 0) goto B66;
        MasterEvent.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B74;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        // cmp w0, #0
        goto B75;

    B74:

    B75:
        if (x10 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<Result.EventResult.Data>(/* … */);
        if (x0 == 0) goto B64;
        Result.EventResult.SetData(/* … */);

    B66:
        RankLive.Result.ScreenLayerRankLiveResult.SetupResultCharacter3D(/* … */);
        if (x0 == 0) goto B64;
        EventBreakTimeController.HideGauge(/* … */);
        return;

    B64:
        UnresolvedCall();
    }

    public void SetupEventBreakTimeGauge()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventBreakTimeController.Initialize);

    B5:
        UnresolvedCall();
    }

    private void SetupInheritLimitData(RankLiveResultResponse ResultResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B21;
        EventUtility.GetMasterEventInSession(/* … */);
        if (x19 != 0) goto B9;
        goto B16;

    B21:
        if (x19 == 0) goto B16;

    B9:
        if (x8 == 0) goto B15;
        // cmp w8, #1
        // ccmp x0, #0, #4, eq
        if (ArmCondition.EQ) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x8 == 0) goto B16;
        InheritLimitData.Add(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupResultCharacter3D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x20 == 0) goto B34;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w20, w9
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B14;
        goto B19;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        ResultUtility.GetLiveClearVoiceType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<Result.ResultCharacter3D.Data>(/* … */);
        if (x0 == 0) goto B34;
        Result.ResultCharacter3D.SetData(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        Result.ResultCharacter3D.MovePosition(/* … */);
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    protected override void SetupResultStateMachine(bool isPlayableEvent, bool isEventMaintenance)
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

    B2:
        if (x0 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveResultTopState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveScoreResultState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveBattleResultState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveScorePanelState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLivePointResultState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveItemRewardState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveExpRewardState>(/* … */);
        if (x21 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<Result.State.RankLiveEventResultState>(/* … */);
        if (x20 == 0) goto B14;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetupStamp(ScreenLayerStamp.StampSetMode mode, MultiLiveStamp.StampSize size)
    {
        Multiplay.MultiLiveUtility.ShowStampScreen(/* … */);
        UnresolvedCall();
        TailCall(Sekai.RankLive.Result.ScreenLayerRankLiveResult.UpdateStampPosition);
    }

    public void ShowDialogIfEventBreakPointMaxed()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerLiveResultBase.ShowDialogIfEventBreakPointMaxed);

    B5:
        UnresolvedCall();
    }

    public void ShowEventBreakTimeGauge()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.EventBreakTimeController.ShowGaugeWithRefresh);

    B3:
        UnresolvedCall();
    }

    private UniTask StartPreProcess(CancellationToken ctx)
    {
        // Async MoveNext: 5168 bytes, 347 blocks, 173 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.EventLiveResult.EventResultContent.ViewData..ctor x1
        // Async call: Sekai.RankLive.IngameResultJson..ctor x1
        // Async call: Sekai.RankLive.Realtime.RankMatchRoomMatchingController.get_Instance x1
        // Async call: Sekai.RankLive.Realtime.SendMyScoreRequest..ctor x1
        // Async call: Sekai.RankLive.Realtime.UpdatePlayerStatusRequest..ctor x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.ExecuteFinishAPI x1
        // Async call: Sekai.RankLive.Result.ScreenLayerRankLiveResult.ExecuteResultAPI x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetHasActiveEvent x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Int64.ToString x2
        // Generated implementations: 6, 5244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TransitionMatching()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.RemoveScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.GetLoadingScreenHoldingCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.ReleaseLoadingScreen(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B26:
        UnresolvedCall();
    }

    private void TransitionToHome()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B33;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.RemoveScreen(/* … */);

    B33:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover);

    B12:
        UnresolvedCall();
    }

    private void UpdateStampPosition(ScreenLayerStamp.StampSetMode mode)
    {
        if (x0 == 0) goto B31;
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        // cmp w20, #3
        if (ArmCondition.EQ) goto B25;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #1
        if (ArmCondition.NE) goto B30;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B32;
        if (x20 == 0) goto B31;
        ScreenLayerStamp.RegisterRect(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B31;
        // tst w9, #0xfffffffe
        if (ArmCondition.NE) goto B23;
        goto B32;

    B14:
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B32;
        if (x20 == 0) goto B31;
        ScreenLayerStamp.RegisterRect(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B31;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B32;

    B23:
        if (x20 == 0) goto B31;
        TailCall(Sekai.ScreenLayerStamp.RegisterRect);

    B25:
        if (x20 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B28:
        if (x0 == 0) goto B31;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B28;

    B30:
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public Nullable<ScoreRank> get_CalculatedScoreRank()
    {
        return Result();
    }

    public EventResult get_EventResult()
    {
        return Result();
    }

    public ExpReward get_ExpReward()
    {
        return Result();
    }

    public bool get_IsOpponentConnected()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public LiveReward get_LiveReward()
    {
        return Result();
    }

    protected override ExpReward get_MemorialMovieExpReward()
    {
        return Result();
    }

    public SoloLiveMusicInfo get_MusicInfo()
    {
        return Result();
    }

    public RankLiveBattleResult get_RankLiveBattleResult()
    {
        return Result();
    }

    public RankLivePointResult get_RankLivePointResult()
    {
        return Result();
    }

    public RankLiveResultTop get_RankLiveResultTop()
    {
        return Result();
    }

    public RankLiveScorePanel get_RankLiveScorePanel()
    {
        return Result();
    }

    public RankLiveScoreResult get_RankLiveScoreResult()
    {
        return Result();
    }

    public ResultCharacter3D get_ResultCharacterModel()
    {
        return Result();
    }

    public RankLiveResultResponse get_ResultResponse()
    {
        return Result();
    }

    public ScreenLayerStamp get_StampScreen()
    {
        return Result();
    }

    private void set_CalculatedScoreRank(Nullable<ScoreRank> value)
    {
        return;
    }

    private void set_ResultResponse(RankLiveResultResponse value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
