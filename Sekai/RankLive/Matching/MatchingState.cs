// Sekai.RankLive.Matching.MatchingState
namespace Sekai.RankLive.Matching;

class MatchingState
{
    public MatchingState(ScreenLayerRankLiveMatching owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void ChangeTo(MatchingSubState next)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void ExecuteMasterLiveStartApi()
    {
        // Generated implementations: 2, 360 bytes total.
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
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        LiveModeButton.SaveChanges(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        LiveUtility.GetMusicCategoryByLiveMode(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.MasterRankLiveStartAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void ExecuteSlaveLiveStartApi(string liveId)
    {
        // Generated implementations: 2, 308 bytes total.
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
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        LiveModeButton.SaveChanges(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        LiveUtility.GetMusicCategoryByLiveMode(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.SlaveRankLiveStartAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public string GetClientUserIdString()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailCall(System.Int64.ToString);

    B4:
        UnresolvedCall();
    }

    private void InterruptByCollaborationMusicOutOfTerm()
    {
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        RankLive.Matching.MatchingState.OnInterruptionAPI(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.TryRemoveCellPhoneScreen);

    B2:
        UnresolvedCall();
    }

    private void JoinRoom()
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
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        if (x9 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        CardUtility.GetMasterCard(/* … */);
        CardUtility.GetUserCard(/* … */);
        if (x0 == 0) goto B28;
        System.String.op_Equality(/* … */);
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B28;
        RankMatchUtility.GetMasterRankMatchTier(/* … */);
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x22 == 0) goto B28;
        // cmp w26, #1
        CallConstructor<Live.RankLive.RankLivePlayerInfoPayload>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        RankMatchUtility.GetMatchingScaleLimit(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B28;
        if (x20 == 0) goto B28;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        return;

    B28:
        UnresolvedCall();
    }

    private void LeaveRoom(Action onLeaved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B30;

    B9:

    B30:
        CallIndirect(x8);
        return;

    B11:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign LiveStartAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w8, #0x196
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #0x1f7
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B25;
        if (x19 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        RankLive.Matching.MatchingState.OnInvalidTermAPI(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B24:
        return Result();

    B11:
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        RankMatchUtility.UpdateLiveTopDialogReportType(/* … */);

    B25:
        MusicCollaborationUtility.IsCollaborationMusicOutOfTermError(/* … */);
        if (w8 == 0) goto B24;
        TailCall(Sekai.MusicCollaborationUtility.CreateCollaborationMusicOutOfTermErrorHandlerActionAssign);

    B20:
        RankLive.Matching.MatchingState.OnInterruptionAPI(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B108;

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

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B108;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B108;
        ScreenLayerInsertNoti.CancelAll(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B108;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B108;
        ScreenLayerHeader.set_EnableMenuButton(/* … */);
        ScreenLayerHeader.set_EnableCurrencyButton(/* … */);
        ScreenLayerHeader.set_EnableLiveBoostButton(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B108;
        if (x20 == 0) goto B108;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B109;
        if (x9 != 0) goto B22;
        goto B25;

    B21:
        if (x9 == 0) goto B25;

    B22:

    B23:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B109;
        if (x9 != 0) goto B38;
        goto B41;

    B37:
        if (x9 == 0) goto B41;

    B38:

    B39:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B109;
        if (x9 != 0) goto B54;
        goto B135;

    B53:
        if (x9 == 0) goto B135;

    B54:

    B55:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B137;
        if (ArmCondition.NE) goto B55;

    B135:
        UnresolvedCall();
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 != 0) goto B60;
        goto B108;

    B137:
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B108;

    B60:
        if (x20 == 0) goto B108;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B71;
        UnresolvedCall();
        if (x0 == 0) goto B109;
        if (x9 != 0) goto B72;
        goto B138;

    B71:
        if (x9 == 0) goto B138;

    B72:

    B73:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B140;
        if (ArmCondition.NE) goto B73;

    B138:
        UnresolvedCall();
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 != 0) goto B78;
        goto B108;

    B140:
        CallIndirect(x8);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B108;

    B78:
        if (x20 == 0) goto B108;
        if (x9 == 0) goto B83;

    B81:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B81;

    B83:
        UnresolvedCall();
        goto B85;

    B84:

    B85:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B89;
        UnresolvedCall();
        if (x0 == 0) goto B109;
        if (x9 != 0) goto B90;
        goto B93;

    B89:
        if (x9 == 0) goto B93;

    B90:

    B91:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B96;
        goto B108;

    B95:
        CallIndirect(x8);
        if (x8 == 0) goto B108;

    B96:
        if (x0 == 0) goto B108;
        RankLive.Matching.MatchingView.HideAllView(/* … */);
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B108;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B38;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B38;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B38;
        if (x22 == 0) goto B38;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B13;
        goto B38;

    B12:
        CallIndirect(x8);
        if (x21 == 0) goto B38;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B20;
        goto B38;

    B19:
        CallIndirect(x8);
        if (x20 == 0) goto B38;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B49;
        goto B38;

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B38;

    B49:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        RankLive.Matching.MatchingState.LeaveRoom(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        RankLive.Matching.MatchingView.HideAllView(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B38;
        ScreenLayerHeader.set_EnableMenuButton(/* … */);
        ScreenLayerHeader.set_EnableCurrencyButton(/* … */);
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        TailCall(Sekai.ScreenLayerHeader.ShowBackUIScreen);

    B38:
        UnresolvedCall();
    }

    private void OnInterruptionAPI(MatchMakeDefine.DisconnectReason disconnectReason = (MatchMakeDefine.DisconnectReason)1)
    {
        // Generated implementations: 1, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B29;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        if (x9 != 0) goto B23;
        goto B26;

    B22:
        if (x9 == 0) goto B26;

    B23:

    B24:
        // cmp x11, x21
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        TailJumpIndirect(x3);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void OnInvalidTermAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        TailJumpIndirect(x4);

    B11:
        UnresolvedCall();
    }

    private void OnPlayerUpdate(ResponseStatus status, Response<MatchingPlayerStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        return;
    }

    private void OnReceiveDisconnectedResponse(ResponseStatus status, Response<MatchMakeDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B13;
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.GetActiveDialog(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x21 == 0) goto B22;
        CallIndirect(x9);

    B11:
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B14;

    B13:
        return;

    B14:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        if (x2 == 0) goto B13;
        TailCall(Unresolved);

    B20:
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        if (x2 == 0) goto B13;
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    private void OnReceiveLeaveRoomResponse(ResponseStatus status, Response<MatchMakeDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B6;
        if (x20 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void OnReceiveMatchingJoinResponse(ResponseStatus status, Response<MatchMakeDefine.MessageId> response)
    {
        if (x2 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp w1, #0xc8
        if (ArmCondition.NE) goto B13;
        if (x9 == 0) goto B12;
        CallIndirect(x10);

    B12:
        TailCall(Unresolved);

    B6:
        return;

    B13:
        TailCall(Sekai.RankMatchUtility.ShowInternetNotReachableDialog);

    B8:
        UnresolvedCall();
    }

    private void OnRoomUpdate(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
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
        // cmp w21, #0x196
        if (ArmCondition.NE) goto B5;
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B37;
        TailCall(Sekai.RankLive.Realtime.RankMatchRoomMatchingController.DestroySelf);

    B5:
        if (x20 == 0) goto B37;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B44;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B19;

    B10:
        return;

    B11:
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        return;

    B44:
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B37;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.IsMasterClient;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        TailCall(Sekai.RankLive.Matching.MatchingState.ExecuteSlaveLiveStartApi);

    B19:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B56;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B37;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        UnresolvedCall();
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 != 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B27:
        if (x0 != 0) goto B36;
        goto B37;

    B56:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B37;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.IsMasterClient;
        if (w0 == 0) goto B10;
        TailCall(Sekai.RankLive.Matching.MatchingState.ExecuteMasterLiveStartApi);

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B35:
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B36:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B37:
        UnresolvedCall();
    }

    private void OnSuccessMasterLiveStartApi(MasterRankLiveStartResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B22;
        if (x22 == 0) goto B22;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();

    B45:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B22;
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B46;

    B20:

    B46:
        CallIndirect(x8);
        return;

    B22:
        UnresolvedCall();
    }

    private void OnSuccessSlaveLiveStartApi(SlaveRankLiveStartResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<RankLive.Realtime.Request<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B25;

    B9:

    B25:
        CallIndirect(x8);
        return;

    B11:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        UnresolvedCall();
    }

    public void SafeRejoinRoom(Action onJoined)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankLive.Matching.MatchingState.LeaveRoom);
    }

    public MatchingSubState get_CurrentState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_HasFinishedMasterStartApi()
    {
        return Result();
    }

    public PlayerStep get_LatestPlayerStep()
    {
        return Result();
    }

    public MatchingView get_MatchingView()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_MusicDifficultyId()
    {
        return Result();
    }

    public bool get_OpponentDisconnected()
    {
        return Result();
    }

    public MatchMakeDefine.DisconnectReason get_OwnDisconnectReason()
    {
        return Result();
    }

    public bool get_OwnDisconnected()
    {
        return Result();
    }

    public int get_SeasonId()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private void set_HasFinishedMasterStartApi(bool value)
    {
        return;
    }

    private void set_LatestPlayerStep(PlayerStep value)
    {
        return;
    }

    private void set_MusicDifficultyId(int value)
    {
        return;
    }

    public void set_OpponentDisconnected(bool value)
    {
        return;
    }

    public void set_OwnDisconnectReason(MatchMakeDefine.DisconnectReason value)
    {
        return;
    }

    public void set_OwnDisconnected(bool value)
    {
        return;
    }

}
