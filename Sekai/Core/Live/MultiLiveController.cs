// Sekai.Core.Live.MultiLiveController
namespace Sekai.Core.Live;

class MultiLiveController
{
    public MultiLiveController()
    {
        TailCall(Sekai.Core.Live.BaseLiveController..ctor);
    }

    private LiveResultAnimationType GetLiveResultAnimationType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #3
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = Core.Live.ScoreLogic.IsAllPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B25;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B25:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = Core.Live.ScoreLogic.IsPerfectCombo;
        // cmp w0, #0
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
    }

    private void MultiLiveReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        LiveOutUIController.ShowMultiLiveWaitingDialog(/* … */);

    B6:
        LiveTransitioner.SafeFinish(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MultiLive.MultiLiveRoom.LiveReadyAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B9:
        UnresolvedCall();
    }

    protected override void OnAwake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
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
        UnresolvedCall();

    B64:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = MultiLive.LiveMultiLiveController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        MultiLive.LiveMultiLiveController.Setup(/* … */);
        if (x0 == 0) goto B47;
        _ = MultiLive.LiveMultiLiveController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = MultiLive.LiveMultiLiveController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = MultiLive.LiveMultiLiveController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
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
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;

    B52:
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.LT) goto B52;

    B69:
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        MultiLive.MultiLiveRoom.GetLiveId(/* … */);
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = MultiLive.MultiLiveRoomBase.IsTournamentScoreCalculate;
        UnresolvedCall();
        CallConstructor<Core.Live.MultiSkillLogic>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = MultiLive.MultiLiveRoomBase.IsTournamentScoreCalculate;
        UnresolvedCall();
        CallConstructor<Core.Live.MultiScoreLogic>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        Core.Live.LiveLogic.Setup(/* … */);
        if (x0 == 0) goto B47;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        if (x0 == 0) goto B47;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        goto B77;

    B76:
        UnresolvedCall();
        // cmp x0, x25
        if (ArmCondition.EQ) goto B79;

    B77:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B76;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B76;

    B48:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x23 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B40;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        if (x8 != 0) goto B41;
        goto B47;

    B40:
        UnresolvedCall();
        if (x8 == 0) goto B47;

    B41:
        if (x0 == 0) goto B47;
        LiveOutUIController.Initialize(/* … */);
        if (x21 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;

    B61:
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B61;

    B63:
        if (x0 == 0) goto B47;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B45;
        Core.Live.MultiLiveController.MultiLiveReady(/* … */);
        goto B83;

    B45:
        Core.Live.MultiLiveController.OnDisconnect(/* … */);

    B83:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B47:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDisconnect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.HS) goto B4;
        return;

    B4:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        MultiLive.LiveMultiLiveController.Exit(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        goto B29;

    B28:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B32;

    B29:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B28;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.TryGetAudioSyncedUnityTimer(/* … */);
        if (w0 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.PauseIngame(/* … */);

    B34:
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B21:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B21;

    B23:
        if (x0 == 0) goto B15;
        LiveOutUIController.CloseMultiLiveWaitingDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.LiveOutUIController.ShowDisconnectDialog);

    B15:
        UnresolvedCall();
    }

    private void OnErrorExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.StopAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Movie.MovieManager.FreeAll(/* … */);
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Live.ScreenConfig.ResetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.SceneManager.RequestScene);

    B14:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        // Generated implementations: 4, 256 bytes total.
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B106;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B106:
        Core.Live.BaseLiveController.OnExit(/* … */);
        if (x19 == 0) goto B107;
        // cmp w8, #1
        if (ArmCondition.LT) goto B107;

    B103:
        if (x0 == 0) goto B83;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B103;

    B107:
        if (x9 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B83;
        // cmp w11, w10
        if (ArmCondition.LO) goto B83;
        // cmp x9, x8
        if (ArmCondition.NE) goto B83;
        if (x8 == 0) goto B83;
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x21 == 0) goto B22;

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B111;
        goto B83;

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B83;

    B111:
        if (x8 == 0) goto B83;
        if (w8 == 0) goto B114;
        if (x1 == 0) goto B31;

    B113:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B34;
        goto B83;

    B114:
        UnresolvedCall();
        if (x1 != 0) goto B113;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B83;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if (x0 == 0) goto B80;
        goto B43;

    B42:
        if (x20 == 0) goto B80;

    B43:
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
        if ((w0 & (1UL << 0)) == 0) goto B115;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B82;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B42;
        if (x0 == 0) goto B84;
        UnresolvedCall();
        goto B42;

    B115:
        if (x21 == 0) goto B69;

    B62:
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);

    B69:
        if (x20 != 0) goto B86;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B83;
        if (x9 == 0) goto B83;
        if (x0 == 0) goto B83;
        _ = MultiLive.MultiLiveRoomBase.IsTournamentScoreCalculate;
        if (x8 == 0) goto B83;
        UnresolvedCall();
        // cmp w8, #2
        CallConstructor<MultiLiveResultData>(/* … */);
        if (x20 == 0) goto B83;
        UnresolvedCall();
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();

    B118:
        if (x8 == 0) goto B83;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B83;
        SceneManager.RequestScene(/* … */);
        return;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        UnresolvedCall();
        goto B85;

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B62;
        goto B69;

    B121:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnMasterStartLive(int delayMSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        LiveOutUIController.CloseMultiLiveWaitingDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Core.Live.BaseLiveController.MultiLivePrepareToStart(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

    public override void OnPlayedInGameCutIn(MasterInGameCutInCharactersModel cutIn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnPlayerLeftRoom(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        Core.Live.MultiScoreLogic.OtherPlayerLeftRoom(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiLive.MultiLiveRoom.GetCurrentRoomStepType(/* … */);
        // cmp w0, #6
        if (ArmCondition.GT) goto B12;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiLive.MultiLiveRoom.IsAllPlayerInLive(/* … */);
        if (w0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B12:
        return;

    B13:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.MultiLive.MultiLiveRoom.StartLive);

    B16:
        UnresolvedCall();
    }

    private void OnReadyAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MultiLive.MultiLiveRoom.StartLive);

    B7:
        UnresolvedCall();
    }

    private void OnReceivePlayerLiveInfo(string userId, PlayerLiveInfoPayload playerLiveInfo)
    {
        if (x0 == 0) goto B2;
        Core.Live.MultiScoreLogic.UpdatePlayerLiveInfo(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnReceivePraiseInfo(PlayerPraiseInfoPayload praiseInfo)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Live.MultiScoreLogic.UpdatePraiseScore);

    B5:
        UnresolvedCall();
    }

    private void OnReceiveSkillInfo(PlayerSkillInfoPayload skillInfo)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Live.MultiSkillLogic.ActivateSkillData);

    B5:
        UnresolvedCall();
    }

    private void OnStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;

    B9:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void OnSwitchMasterClient(Player masterPlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MultiLive.MultiLiveRoom.GetCurrentRoomStepType(/* … */);
        // cmp w0, #6
        if (ArmCondition.GT) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MultiLive.MultiLiveRoom.IsAllPlayerInLive(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.MultiLive.MultiLiveRoom.StartLive);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnSystemPause(bool pause)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.Core.Live.MultiLiveController.OnDisconnect);

    B2:
        return;
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        Core.Live.BaseLiveController.OnUpdate(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        CallIndirect(x9);
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x8 == 0) goto B23;
        // cmp w9, #2
        if (ArmCondition.NE) goto B12;
        if (x9 == 0) goto B23;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;
        if (x9 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.LT) goto B12;
        CallIndirect(x9);

    B12:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B20;
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        Core.Live.MultiScoreLogic.LotteryPraiseTarget(/* … */);

    B20:
        if (x0 == 0) goto B23;
        Core.Live.LiveLogic.OnInput(/* … */);
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B27:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        // cmp x19, x8
        if (ArmCondition.LT) goto B27;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    protected override void PreExit(float delay = 0, float waitTime = 4)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 != 0) goto B8;
        if (x8 == 0) goto B11;
        // cmp w8, #2

    B8:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B19;

    B18:
        UnresolvedCall();
        // cmp x0, x20
        if (ArmCondition.EQ) goto B22;

    B19:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B11:
        UnresolvedCall();
    }

    private IEnumerator ResultAnim(float waitTime = 4)
    {
        // Generated implementations: 6, 716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void SendPlayerScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = Core.Live.MultiScoreLogic.PlayerLiveInfoPayload;
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void SendPraiseInfo(string userId, int score, int count, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Core.Live.MultiScoreLogic.UpdatePraiseScore(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void SendSkillInfo(int userIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        Core.Live.MultiSkillLogic.ActivateSkillData(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailJumpIndirect(x4);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
