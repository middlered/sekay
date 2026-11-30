// Sekai.Core.Live.CheerfulCarnivalLiveController
namespace Sekai.Core.Live;

class CheerfulCarnivalLiveController
{
    public CheerfulCarnivalLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.BaseController..ctor);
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
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.IsAllPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B16;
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

    B16:
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.IsPerfectCombo;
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

    private bool IsTeamOwner()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        TailCall(System.String.op_Equality);

    B6:
        UnresolvedCall();
    }

    private void MultiLiveReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        LiveOutUIController.ShowMultiLiveWaitingDialog(/* … */);

    B6:
        LiveTransitioner.SafeFinish(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.CheerfulCarnival.LiveRoom.Ready);

    B9:
        UnresolvedCall();
    }

    protected override void OnAwake()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = CheerfulCarnival.MatchingController.Exists;
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B47;
        CheerfulCarnival.MultiplayControllerBase<object>.DestroyObject(/* … */);

    B11:
        CheerfulCarnival.LiveMultiplayController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        CheerfulCarnival.LiveMultiplayController.Setup(/* … */);
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        if (x0 == 0) goto B47;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;

    B29:
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.LT) goto B29;

    B53:
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        CheerfulCarnival.CarnivalRoomBase.GetLiveId(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.CheerfulCarnivalSkillLogic>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Live.CheerfulCarnivalScoreLogic>(/* … */);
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
        Core.Live.LiveLogic.add_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B42;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        // cmp x9, x1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        if (x8 != 0) goto B43;
        goto B47;

    B42:
        UnresolvedCall();
        if (x8 == 0) goto B47;

    B43:
        if (x0 == 0) goto B47;
        LiveOutUIController.Initialize(/* … */);
        if (x21 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;

    B59:
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B59;

    B61:
        Core.Live.CheerfulCarnivalLiveController.MultiLiveReady(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B46;
        Core.Live.CheerfulCarnivalLiveController.OnDisconnect(/* … */);

    B46:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void OnDisconnect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.HS) goto B4;
        return;

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CheerfulCarnival.LiveMultiplayController.Exit(/* … */);

    B11:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        Core.Live.LiveLogic.remove_OnFinished(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.TryGetAudioSyncedUnityTimer(/* … */);
        if (w0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.PauseIngame(/* … */);

    B23:
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B26:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B26;

    B28:
        if (x0 == 0) goto B20;
        LiveOutUIController.CloseMultiLiveWaitingDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.LiveOutUIController.ShowDisconnectDialog);

    B20:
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
        if (w8 == 0) goto B10;
        Live.ScreenConfig.ResetResolution(/* … */);
        if (w8 == 0) goto B11;

    B8:
        if (x8 != 0) goto B12;
        goto B14;

    B10:
        UnresolvedCall();
        Live.ScreenConfig.ResetResolution(/* … */);
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.SceneManager.RequestScene);

    B14:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B62:
        if (x0 == 0) goto B63;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B63:
        Core.Live.BaseLiveController.OnExit(/* … */);
        if (x20 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B68;

    B66:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B66;

    B68:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x10 == 0) goto B56;
        if (x9 == 0) goto B56;
        if (x10 == 0) goto B56;
        UnresolvedCall();
        if (x23 == 0) goto B56;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B29;
        goto B17;

    B70:
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        UnresolvedCall();

    B71:
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x22, w0, sxtw
        if (ArmCondition.GE) goto B30;

    B17:
        if (x8 == 0) goto B56;
        // cmp x22, x9
        if (ArmCondition.HS) goto B61;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B71;
        if (x8 == 0) goto B56;
        // cmp x22, x9
        if (ArmCondition.HS) goto B61;
        if (x25 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B56;
        // cmp w8, w9
        if (ArmCondition.HS) goto B61;
        if (x9 == 0) goto B56;
        // cmp x22, x10
        if (ArmCondition.HS) goto B61;
        UnresolvedCall();
        CallConstructor<CheerfulCarnivalLiveResultData.UserScoreInfo>(/* … */);
        if (x20 == 0) goto B56;
        if (x24 == 0) goto B70;
        UnresolvedCall();
        if (x0 != 0) goto B70;

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:

    B30:
        if (x21 == 0) goto B56;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B95;

    B34:
        if (x8 == 0) goto B56;
        // cmp x22, x9
        if (ArmCondition.HS) goto B61;
        if (x24 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B56;
        // cmp w8, w9
        if (ArmCondition.HS) goto B61;
        if (x9 == 0) goto B56;
        // cmp x22, x10
        if (ArmCondition.HS) goto B61;
        UnresolvedCall();
        CallConstructor<CheerfulCarnivalLiveResultData.UserScoreInfo>(/* … */);
        if (x20 == 0) goto B56;
        if (x23 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B41:
        // cmp w8, w9
        if (ArmCondition.HS) goto B61;
        UnresolvedCall();
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x22, w0, sxtw
        if (ArmCondition.LT) goto B34;

    B95:
        if (x24 == 0) goto B56;
        if (x0 == 0) goto B56;
        _ = Core.Live.LiveLogic.Score;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        // cmp w22, #2
        UnresolvedCall();
        CallConstructor<CheerfulCarnivalLiveResultData>(/* … */);
        if (x21 == 0) goto B56;
        UnresolvedCall();
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x8 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        SceneManager.RequestScene(/* … */);
        return;

    B56:
        UnresolvedCall();

    B61:
        UnresolvedCall();
    }

    private void OnLeaveOtherPlayer(string userId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.CheerfulCarnivalScoreLogic.OtherPlayerLeftRoom);

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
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

    private void OnReadyAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.CheerfulCarnival.LiveRoom.StartLive);

    B5:
        UnresolvedCall();
    }

    private void OnReceivePlayerLiveInfo(string userId, PlayerLiveInfoPayload playerLiveInfo)
    {
        if (x0 == 0) goto B2;
        Core.Live.CheerfulCarnivalScoreLogic.UpdatePlayerLiveInfo(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnReceivePraiseInfo(PlayerPraiseInfoPayload praiseInfo)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.CheerfulCarnivalScoreLogic.UpdatePraiseScore);

    B2:
        UnresolvedCall();
    }

    private void OnReceiveSkillInfo(PlayerSkillInfoPayload skillInfo)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.CheerfulCarnivalSkillLogic.ActivateSkillData);

    B2:
        UnresolvedCall();
    }

    private void OnStart()
    {
        // Generated implementations: 1, 4 bytes total.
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

    protected override void OnSystemPause(bool pause)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.Core.Live.CheerfulCarnivalLiveController.OnDisconnect);

    B2:
        return;
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        Core.BaseController.OnUpdate(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        _ = Core.Live.LiveLogic.IsNotesAllFinished;
        if (w0 == 0) goto B12;
        CallIndirect(x9);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B26;
        Core.Live.CheerfulCarnivalScoreLogic.LotteryPraiseTarget(/* … */);

    B23:
        if (x0 == 0) goto B26;
        Core.Live.LiveLogic.OnInput(/* … */);
        if (x20 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B31:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B31;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    protected override void PreExit(float delay = 0, float waitTime = 4)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 != 0) goto B8;
        if (x21 == 0) goto B10;
        // cmp w8, #2

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        Core.Live.LiveLogic.remove_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B10:
        UnresolvedCall();
    }

    private IEnumerator ResultAnim(float waitTime = 4)
    {
        // Generated implementations: 6, 668 bytes total.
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
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        Core.Live.CheerfulCarnivalScoreLogic.UpdatePlayerLiveInfo(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void SendPraiseInfo(string userId, int score, int count, float time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        Core.Live.CheerfulCarnivalScoreLogic.UpdatePraiseScore(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SendSkillInfo(string userId, int userIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        TailCall(Sekai.Core.Live.CheerfulCarnivalSkillLogic.ActivateSkillData);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

}
