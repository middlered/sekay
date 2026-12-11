// Sekai.Core.Live.RankLiveController
namespace Sekai.Core.Live;

class RankLiveController
{
    public RankLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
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

    private IEnumerator MultiLiveReady()
    {
        // Generated implementations: 6, 1888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnAwake()
    {
        // Generated implementations: 2, 336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B89;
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

    B89:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.UpdateMyLiveScoreRequest>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (w9 == 0) goto B87;
        if (x8 == 0) goto B86;
        goto B21;

    B13:
        if (x8 == 0) goto B83;
        if ((w8 & (1UL << 0)) == 0) goto B84;

    B15:
        if (w8 == 0) goto B85;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        CP.LogUtility.LogError(/* … */);

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        if (x8 == 0) goto B86;
        RankMatchUtility.TryGetUserRankMatchSeason(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        if (x8 == 0) goto B96;

    B96:
        if ((w22 & (1UL << 0)) == 0) goto B30;
        CardMemorialUtility.ShouldPlayMemorialAnimation(/* … */);
        goto B31;

    B30:

    B31:
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B86;
        RankLive.Realtime.LiveRankMatchController.TakeOver(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Exist;
        if (w0 == 0) goto B35;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B86;
        RankLive.Realtime.RankMatchRoomMatchingController.DestroySelf(/* … */);

    B35:
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B86;
        if (x20 == 0) goto B86;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B63;
        if (x9 != 0) goto B48;
        goto B51;

    B47:
        if (x9 == 0) goto B51;

    B48:

    B49:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B86;
        if (x20 == 0) goto B86;
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B64;
        UnresolvedCall();
        if (x0 != 0) goto B65;

    B63:
        UnresolvedCall();

    B64:

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B94;

    B70:

    B94:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.TechnicScoreLogic>(/* … */);
        UnresolvedCall();
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B86;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x22 != 0) goto B78;
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B86;
        Core.Live.TechnicScoreLogic.GetScoreValueForm(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B84:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B85:
        UnresolvedCall();
        goto B16;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

    private void OnCalculatedScore(NoteResult result, int addScroe)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B5;
        // cmp w23, #0
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B12:
        if (x19 == 0) goto B5;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B5:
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
        // Async MoveNext: 1260 bytes, 82 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Core.Live.BaseLiveController.get_currentAudioLatencyMusicTimeMs x1
        // Async call: Sekai.LiveOutUIController.CloseMultiLiveWaitingDialog x1
        // Async call: Sekai.LiveOutUIController.ShowDisconnectDialog x1
        // Async call: Sekai.RankMatchUtility.ExecuteReportPenaltyApiForLive x1
        // Async call: Sekai.RankMatchUtility.GetLatestLocalCachePenaltyJudgeStartAt x1
        // Async call: Sekai.SoundManager.PauseIngame x1
        // Async call: Sekai.SoundManager.TryGetAudioSyncedUnityTimer x1
        // Async call: System.Action..ctor x3
        // Async call: System.Delegate.Remove x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 4, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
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
        UnresolvedCall();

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
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B46:
        Core.Live.BaseLiveController.OnExit(/* … */);
        if (x20 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;

    B49:
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B49;

    B51:
        if (x0 == 0) goto B52;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B52:
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        _ = Core.Live.TechnicScoreLogic.DefaultScoreWithoutSkill;
        UnresolvedCall();
        CallConstructor<RankLiveResultData>(/* … */);
        if (x23 == 0) goto B45;
        UnresolvedCall();
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B45;
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 != 0) goto B25;
        goto B45;

    B24:
        CallIndirect(x8);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B45;

    B25:
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 != 0) goto B33;
        goto B45;

    B32:
        CallIndirect(x8);
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B45;

    B33:
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B55;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B36;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x8 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        SceneManager.RequestScene(/* … */);
        return;

    B45:
        UnresolvedCall();
    }

    protected override void OnFinished()
    {
        Core.Live.BaseLiveController.OnFinished(/* … */);
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.RankLiveController.SendCurrentScoreInfo);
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

    private void OnRecieveMatchMakeResponse(ResponseStatus status, Response<LiveMatchMakeDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B22;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        return;

    B12:
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        LiveTransitioner.SafeFinish(/* … */);

    B21:
        return;

    B15:
        if (x8 == 0) goto B22;
        _ = ClientConfig.RankLive.LiveMaxGaugeScore;
        // cmp w20, w0
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    private void OnRecieveRoomResponse(ResponseStatus status, Response<LiveRoomStatusDefine.MessageId> response)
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
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B42;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        // cmp w8, #6
        if (ArmCondition.NE) goto B7;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        System.Math.Max(/* … */);
        TailCall(Sekai.Core.Live.RankLiveController.OnMasterStartLive);

    B6:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B9;

    B7:
        return;

    B9:
        if (x8 == 0) goto B42;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LE) goto B26;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.MI) goto B26;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.GE) goto B20;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B20:
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B44;

    B26:
        if (x8 == 0) goto B42;
        // cmp w20, #1
        if (ArmCondition.PL) goto B30;
        goto B44;

    B29:
        // cmp w20, #0
        if (ArmCondition.LE) goto B44;

    B30:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LE) goto B29;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.MI) goto B29;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.GT) goto B29;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B44:
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B47:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B47;
        goto B7;

    B42:
        UnresolvedCall();
    }

    private void OnStart()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Core.Live.LiveLogic.RefreshInput(/* … */);
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B12:
        _ = ClientConfig.RankLive.CheckSendPlayerInfoPerSec;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        _ = ClientConfig.RankLive.LiveSendPlayerInfoIntervalSec;
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnSystemPause(bool pause)
    {
        return;
    }

    protected override void OnUpdate()
    {
        Core.Live.BaseLiveController.OnUpdate(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        CallIndirect(x9);
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B36;
        if (x8 == 0) goto B13;
        // cmp w9, w8
        if (ArmCondition.LT) goto B36;
        if (x8 == 0) goto B13;
        // cmp w9, w8
        if (ArmCondition.LT) goto B36;
        CallIndirect(x9);
        if (x0 == 0) goto B13;

    B36:
        Core.Live.LiveLogic.OnInput(/* … */);
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B5:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        // cmp x19, x8
        if (ArmCondition.LT) goto B5;
        goto B26;

    B40:
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B10:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        // cmp x19, x8
        if (ArmCondition.LT) goto B10;

    B26:
        return;

    B13:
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
        if (x19 == 0) goto B10;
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

    B10:
        UnresolvedCall();
    }

    private IEnumerator ResultAnim(float waitTime = 4)
    {
        // Generated implementations: 6, 608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void SendCurrentScoreInfo(bool isReliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = RankLive.Realtime.LiveRankMatchController.Instance;
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        TailJumpIndirect(x4);

    B14:
        UnresolvedCall();
    }

    public int get_MaxTotalScore()
    {
        return Result();
    }

    public RankLivePlayerInfoPayload get_OpponentInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public RankLivePlayerInfoPayload get_OwnInfo()
    {
        return Result();
    }

    private void set_MaxTotalScore(int value)
    {
        return;
    }

    private void set_OwnInfo(RankLivePlayerInfoPayload value)
    {
        TailCall(Unresolved);
    }

}
