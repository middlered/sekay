// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalLiveResult
{
    public ScreenLayerCheerfulCarnivalLiveResult()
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

    private void CancelAutoDisconnect()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void ChangeStateTo(ScreenLayerCheerfulCarnivalLiveResult.ResultState toState)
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

    private void CheckRetryLive()
    {
        // Generated implementations: 4, 204 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        UnresolvedCall();
        if ((w20 & (1UL << 0)) == 0) goto B5;
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowRetryLiveDialog);

    B5:
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog);

    B6:
        UnresolvedCall();
    }

    private void FinishProcess()
    {
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.CheckRetryLive);

    B5:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.TransitionToHome);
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

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 4760 bytes, 355 blocks, 124 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CheerfulCarnival.LiveMultiplayController.get_Exsits x1
        // Async call: Sekai.CheerfulCarnival.MatchingController.GetOrCreateInstance x1
        // Async call: Sekai.CheerfulCarnival.MatchingController.SetupFromLive x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoom.ResultReady x1
        // Async call: Sekai.CheerfulCarnival.MultiplayConst.get_LivePhaseTransitionTimeoutSec x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.DestroyObject x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.get_InRoom x2
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.OnCatchErrorDisconnected x2
        // Async call: Sekai.EventBreakTimeController.Initialize x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x2
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_MyPlayerIsPurePrivateRoomMember x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus x1
        // Async call: Sekai.ResultUtility.GetUnreadPlayedCutInVoiceGroupIds x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x2
        // Async call: Sekai.ScreenLayerLiveResultBase.OnBoot x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveMusicAchievementButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveOverlayButton x1
        // Async call: Sekai.ScreenLayerLiveResultBase.SetActiveProgressButton x1
        // Async call: Sekai.ScreenLayerLoading.SetMultiLiveResultText x1
        // Async call: Sekai.ScreenLayerLoading.SetupLoading x1
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: Sekai.UserLiveCharacterArchiveVoiceModel..ctor x1
        // Async call: System.Action..ctor x8
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 5152 bytes total.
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

    private void OnCatchErrorDisconnected()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        return;

    B14:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B15;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x0 == 0) goto B9;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog);

    B9:
        UnresolvedCall();
    }

    private void OnClickToEventTopButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B5:
        if (w8 == 0) goto B12;

    B6:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B25;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        if (x0 == 0) goto B25;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B13:
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B17:
        if (w8 == 0) goto B23;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B24;
        goto B25;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B21:
        if (x19 == 0) goto B25;
        ScreenLayerHeader.set_EnableButton(/* … */);
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B24:
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B25:
        UnresolvedCall();
    }

    public void OnEventResultEnd()
    {
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.CheckRetryLive);

    B5:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.TransitionToHome);
    }

    protected override void OnExitStart()
    {
        ScreenLayerLiveResultBase.OnExitStart(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerLiveResultBase.OnExited(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Result.ResultCharacter3D.DestroyModel);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        ScreenLayerLiveResultBase.OnFinishStartAnimation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;
    }

    protected override void OnInitComponent()
    {
        ScreenLayerLiveResultBase.OnInitComponent(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Result.ResultCharacter3D.MovePosition);

    B4:
        UnresolvedCall();
    }

    protected override void OnProgressEvent()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.CheckRetryLive);

    B2:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.TransitionToHome);
    }

    private void OnRequireRecreateRoom()
    {
        // Generated implementations: 2, 272 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B5:
        if (w8 == 0) goto B35;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(CP.LogUtility.LogError);

    B11:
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

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x19 == 0) goto B32;
        if (w8 == 0) goto B23;
        if (x21 == 0) goto B24;

    B16:
        if (w8 == 0) goto B27;

    B17:
        if (x22 != 0) goto B31;
        goto B28;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B35:
        UnresolvedCall();
        goto B33;

    B23:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B27:
        UnresolvedCall();
        if (x22 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B31:
        CheerfulCarnival.MatchingController.StartRecreateRoom(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B32:
        UnresolvedCall();
    }

    private void OnResultAPIError()
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.OnCatchErrorDisconnected);
    }

    private void OnResultAlreadyEnd()
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.TransitionToHome);
    }

    private void OnResultAlreadyEndError()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.Destroy);

    B5:
        UnresolvedCall();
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

    public void OnRewardEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B12:
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.CheckRetryLive(/* … */);
        return;

    B14:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.TransitionToHome(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnSelectedRetryLiveForEventResult()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = EventUtility.CheckPlayableInSession;
        if (w0 == 0) goto B6;
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.CheckRetryLive);

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowNotPlayableEventDialog);

    B7:
        UnresolvedCall();
    }

    private void OnStartResult(PutUserLiveResultResponce result)
    {
        // Generated implementations: 5, 220 bytes total.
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
        ScreenLayerLiveResultBase.SetHasActiveEvent(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x19 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowWarningCheatUserDialog);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        MasterEvent.IsPlayableEvent(/* … */);
        goto B34;

    B8:

    B34:
        CallIndirect(x10);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if ((w0 & (1UL << 0)) != 0) goto B17;
        Multiplay.MultiLiveUtility.GetResultAutoDisconnectTime(/* … */);
        if (x0 == 0) goto B31;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x21 == 0) goto B31;
        CheerfulCarnival.MultiplayControllerBase<object>.TimeToDisconnect(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B17:
        _ = CheerfulCarnival.PutUserLiveResultResponce.ClearType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        _ = CheerfulCarnival.PutUserLiveResultResponce.CheerfulCarnivalLiveMatchResultType;
        UnresolvedCall();
        // cmp w22, #1
        CallConstructor<MultiPlayCommonLiveClearData>(/* … */);
        UnresolvedCall();
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetScreenData(/* … */);
        _ = CheerfulCarnival.PutUserLiveResultResponce.CheerfulCarnivalLiveMatchResultType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B38;
        // cmp w0, #3
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        EventUtility.ShowNotEnoughClearUserDialog(/* … */);
        goto B30;

    B23:
        _ = CheerfulCarnival.PutUserLiveResultResponce.ClearType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B37;
        // cmp w0, #3
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        EventUtility.ShowWarningCheatUserDialog(/* … */);
        goto B30;

    B37:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        EventUtility.ShowWarningNuisanceUserDialog(/* … */);
        goto B30;

    B38:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        EventUtility.ShowWarningOtherCheatUserDialog(/* … */);
        goto B30;

    B28:
        if (x0 == 0) goto B31;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B30:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetupInheritLimitData(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B3;
        Result.MultiLivePartyScoreDetail.StopMemorialAnimationsAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B3:
        UnresolvedCall();
    }

    public void SetActivePublicRoomOnceAgainButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveToEventTopButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetScreenData(PutUserLiveResultResponce result)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B94;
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

    B94:
        if (x27 == 0) goto B74;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B88;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CheerfulCarnival.PutUserLiveResultResponce.ScoreRank;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        MusicUtility.GetScoreRankStr(/* … */);
        MusicUtility.ScoreRankStrToEnum(/* … */);
        if (x8 == 0) goto B74;
        MusicUtility.GetScoreRankStr(/* … */);
        MusicUtility.ScoreRankStrToEnum(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x19 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x21 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x9 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x9 == 0) goto B74;
        if (x10 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<Result.CheerfulResultTop.Data>(/* … */);
        if (x0 == 0) goto B74;
        Result.CheerfulResultTop.SetData(/* … */);
        if (x8 == 0) goto B108;
        goto B109;

    B108:

    B109:
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<Result.MultiLiveMusicInfo.Data>(/* … */);
        if (x0 == 0) goto B74;
        Result.MultiLiveMusicInfo.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<Result.MultiLivePartyScoreDetail.Data>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B74;
        Result.MultiLivePartyScoreDetail.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<Result.SoloLiveScoreResult.Data>(/* … */);
        if (x0 == 0) goto B74;
        Result.SoloLiveScoreResult.SetData(/* … */);
        if (x0 == 0) goto B74;
        Result.SoloLiveScoreResult.SetupNormalView(/* … */);
        if (x0 == 0) goto B74;
        Result.SoloLiveScoreResult.ShowScoreRank(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.NE) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x8 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x8 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        Result.SoloLiveScoreResult.ShowFastRateFlick(/* … */);

    B56:
        UnresolvedCall();
        CallConstructor<Result.LiveReward.Data>(/* … */);
        if (x0 == 0) goto B74;
        Result.LiveReward.SetData(/* … */);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        DeckUtility.GetMainDeck(/* … */);
        UnresolvedCall();
        CallConstructor<Result.ExpReward.Data>(/* … */);
        if (x0 == 0) goto B74;
        Result.ExpReward.SetData(/* … */);
        if (x0 == 0) goto B118;
        MasterEvent.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B118;
        if (x8 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<Result.EventResult.Data>(/* … */);
        if (x0 == 0) goto B74;
        Result.EventResult.SetData(/* … */);

    B118:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.NE) goto B87;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B87;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.GetEventState(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B87;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        UnresolvedCall();
        UnresolvedCall();

    B87:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetupResultCharacter3D(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.SetupInheritLimitData(/* … */);
        return;

    B74:
        UnresolvedCall();
    }

    public void SetupEventBreakTimeGauge()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventBreakTimeController.Initialize);

    B5:
        UnresolvedCall();
    }

    private void SetupInheritLimitData(PutUserLiveResultResponce result)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = EventUtility.CheckExistInSession;
        if (w8 != 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = EventUtility.CheckExistInSession;
        if (w8 == 0) goto B2;

    B5:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x19 == 0) goto B12;

    B6:
        if (x8 == 0) goto B11;
        // cmp w8, #1
        // ccmp x0, #0, #4, eq
        if (ArmCondition.EQ) goto B11;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x8 == 0) goto B12;
        InheritLimitData.Add(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupResultCharacter3D(UserMultiLiveClearScoreResponse myScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w21, w9
        if (ArmCondition.HS) goto B32;
        if (x8 == 0) goto B14;
        goto B19;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B31;
        ResultUtility.GetLiveClearVoiceType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B31;
        if (x0 == 0) goto B31;
        CheerfulCarnival.CarnivalRoomBase.GetLiveId(/* … */);
        UnresolvedCall();
        CallConstructor<Result.ResultCharacter3D.Data>(/* … */);
        if (x0 == 0) goto B31;
        Result.ResultCharacter3D.SetData(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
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

    B2:
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.CheerfulResultTopState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.CheerfulPartyScoreDetailState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.CheerfulScoreDetailState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.CheerfulItemRewardState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.CheerfulExpRewardState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<Result.State.CheerfulEventResultState>(/* … */);
        if (x20 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetupStamp(ScreenLayerStamp.StampSetMode mode, MultiLiveStamp.StampSize size)
    {
        Multiplay.MultiLiveUtility.ShowStampScreen(/* … */);
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.UpdateStampPosition);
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

    private void TransitionMatchingRoom()
    {
        // Generated implementations: 1, 4 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B26;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.RemoveScreen(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B25;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B23:
        if (x19 == 0) goto B26;
        ScreenLayerHeader.ShowScreen(/* … */);

    B25:
        TailCall(Sekai.Multiplay.MultiLiveUtility.TransitionMatchingRoom);

    B26:
        UnresolvedCall();
    }

    private void TransitionToHome()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B20;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B7:
        if (w8 == 0) goto B13;

    B8:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B14;
        goto B20;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B11:
        if (x0 == 0) goto B20;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B14:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B43;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.RemoveScreen(/* … */);

    B43:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover);

    B20:
        UnresolvedCall();
    }

    private UniTask TransitionToHomeAfterUILayerIdle(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1036 bytes, 51 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult.TransitionToHome x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateStampPosition(ScreenLayerStamp.StampSetMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        // cmp w8, #2
        if (ArmCondition.HS) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;

    B9:
        // cmp x21, x9
        if (ArmCondition.GE) goto B21;
        if (x9 == 0) goto B14;
        // cmp x21, x10
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B14;
        ScreenLayerStamp.RegisterRect(/* … */);
        if (x8 != 0) goto B9;

    B14:
        UnresolvedCall();

    B15:
        // cmp w20, #3
        if (ArmCondition.NE) goto B21;
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x0 == 0) goto B14;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B19;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public Nullable<ScoreRank> get_CalculatedScoreRank()
    {
        return Result();
    }

    public CheerfulResultTop get_CheerfulResultTop()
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

    public bool get_IsPurePriveteRoomMemberOnBoot()
    {
        return Result();
    }

    public LiveReward get_LiveReward()
    {
        return Result();
    }

    protected override ExpReward get_MemorialMovieExpReward()
    {
        return Result();
    }

    public MultiLivePartyScoreDetail get_MultiLivePartyScoreDetail()
    {
        return Result();
    }

    public MultiLiveMusicInfo get_MusicInfo()
    {
        return Result();
    }

    public int get_ObtainTeamPoint()
    {
        return Result();
    }

    public int get_OpponentPartyScore()
    {
        return Result();
    }

    public ResultCharacter3D get_ResultCharacterModel()
    {
        return Result();
    }

    public SoloLiveScoreResult get_SoloLiveScoreResult()
    {
        return Result();
    }

    public ScoreRank get_SoloScoreRank()
    {
        return Result();
    }

    private void set_CalculatedScoreRank(Nullable<ScoreRank> value)
    {
        return;
    }

    private void set_IsPurePriveteRoomMemberOnBoot(bool value)
    {
        return;
    }

    private void set_ObtainTeamPoint(int value)
    {
        return;
    }

    private void set_OpponentPartyScore(int value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
