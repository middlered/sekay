// Sekai.Core.Live.SoloLiveController
namespace Sekai.Core.Live;

class SoloLiveController
{
    public SoloLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.BaseController..ctor);
    }

    private void ExecuteSoloLiveRetryAPI()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<APIData.UserRetrySoloLiveRequest>(/* … */);
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B8;
        _ = Core.Live.LiveLogic.Score;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Scripts.API.PostUserLiveRetryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteTournamentLiveRetryAPI()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<PostUserPreliminaryTournamentLiveRetryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private LiveResultAnimationType GetLiveResultAnimationType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B13;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        return Result();

    B18:
        if (x0 == 0) goto B17;
        _ = Core.Live.LiveLogic.IsAllPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return Result();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);

    B13:
        return Result();

    B20:
        if (x0 == 0) goto B17;
        _ = Core.Live.LiveLogic.IsPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B22;
        return Result();

    B22:
        if (x0 == 0) goto B17;
        _ = Core.Live.LiveLogic.Score;
        // cmp w8, #0
        return Result();

    B17:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnAwake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.LT) goto B59;

    B6:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;

    B59:
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B56;
        Core.Live.LiveLogic.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        CallConstructor<Core.Live.NullSkillLogic>(/* … */);
        if (x21 == 0) goto B56;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.TechnicScoreLogic>(/* … */);
        if (x0 == 0) goto B56;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        if (x0 == 0) goto B56;
        _ = Core.Live.LiveLogic.Score;
        if (x21 == 0) goto B56;
        Core.Live.TechnicScoreLogic.GetScoreValueForm(/* … */);
        if (x10 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B21;

    B20:
        if (ArmCondition.EQ) goto B28;

    B21:
        if (x11 == 0) goto B20;
        // cmp w14, w13
        if (ArmCondition.LO) goto B20;
        // cmp x12, x9
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x22 == 0) goto B56;
        UnresolvedCall();

    B28:
        Core.Live.TechnicScoreLogic.SetupScore(/* … */);
        goto B32;

    B29:
        UnresolvedCall();
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x21 == 0) goto B56;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.ScoreLogic>(/* … */);
        if (x20 == 0) goto B56;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;
        Core.Live.LiveLogic.add_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;
        Core.Live.LiveLogic.add_OnFailure(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        LiveOutUIController.Initialize(/* … */);
        if (x20 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.LT) goto B70;

    B53:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B53;

    B70:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B56:
        UnresolvedCall();
    }

    private void OnConfirmCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowPauseDialog);

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x19 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        Core.Live.BaseLiveController.OnExit(/* … */);
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B7:
        // cmp w8, #3
        if (ArmCondition.GE) goto B27;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.SceneManager.RequestScene);

    B27:
        if (x0 == 0) goto B24;
        _ = Core.Live.LiveLogic.Score;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<FreeLiveResultData>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        SceneManager.RequestScene(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void OnFailure()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnMusicStart()
    {
        LiveTransitioner.SafeFinish(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.ResumePreparedPlaybackIngame(/* … */);
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        Core.Live.SoloLiveController.PauseLive(/* … */);
        AutoLiveUtility.IsCreatedConsecutiveAutoLiveData(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B22;
        goto B9;

    B8:
        if (x8 == 0) goto B22;

    B9:
        // cmp x24, x9
        if (ArmCondition.GE) goto B4;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B14:
        if (x8 == 0) goto B22;
        // cmp x24, x9
        if (ArmCondition.HS) goto B23;
        if (x9 == 0) goto B8;
        // cmp w13, w12
        if (ArmCondition.LO) goto B8;
        // cmp x11, x10
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B22;
        ConsecutiveAutoLiveView.Pause(/* … */);
        goto B8;

    B21:
        TailCall(Sekai.Core.Live.SoloLiveController.ShowPauseDialog);

    B22:
        UnresolvedCall();

    B23:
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

    protected override void OnResume()
    {
        if (x0 == 0) goto B10;
        LiveOutUIController.Destroy(/* … */);
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B10:
        UnresolvedCall();
    }

    protected override void OnRetire()
    {
        if (x0 == 0) goto B2;
        LiveOutUIController.Destroy(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    protected void OnRetireByMySelf()
    {
        if (x0 == 0) goto B2;
        LiveOutUIController.Destroy(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnRetireConfirm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowConfirmRetireDialog);

    B4:
        UnresolvedCall();
    }

    protected override void OnRetry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        Core.Live.SoloLiveController.ExecuteTournamentLiveRetryAPI(/* … */);
        goto B7;

    B6:
        Core.Live.SoloLiveController.RetryProcess(/* … */);
        Core.Live.SoloLiveController.ExecuteSoloLiveRetryAPI(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnRetryConfirm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowConfirmRetryDialog);

    B4:
        UnresolvedCall();
    }

    protected override void OnRhythmGameStart()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.Live.LiveLogic.RefreshInput);

    B7:
        UnresolvedCall();
    }

    protected override void OnSystemPause(bool pause)
    {
        if (w1 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnUpdate()
    {
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        Core.BaseController.OnUpdate(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B48;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x0 == 0) goto B32;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        _ = Core.Live.LiveLogic.IsNotesAllFinished;
        if (w0 == 0) goto B12;
        CallIndirect(x9);

    B12:
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B44;
        if (x0 == 0) goto B32;
        Core.Live.LiveLogic.OnAutoInput(/* … */);
        if (x20 != 0) goto B27;
        goto B48;

    B44:
        if (x0 == 0) goto B32;
        Core.Live.LiveLogic.OnInput(/* … */);
        if (x20 == 0) goto B48;

    B27:
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B29:
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B29;

    B48:
        return;

    B32:
        UnresolvedCall();
    }

    public void PauseLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        if (x1 == 0) goto B7;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.PauseIngame(/* … */);
        if (x20 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B12:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;
        goto B4;

    B15:
        UnresolvedCall();
    }

    protected override void PreExit(float delay = 0, float waitTime = 4)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 != 0) goto B8;
        if (x21 == 0) goto B25;
        // cmp w8, #2

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B25;
        Core.Live.LiveLogic.remove_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B25;
        Core.Live.LiveLogic.remove_OnFailure(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        TailCall(CP.DelayCall.Reserve);

    B25:
        UnresolvedCall();
    }

    private IEnumerator ResultAnim(float waitTime = 4)
    {
        // Generated implementations: 6, 608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ResumeCoroutine()
    {
        // Generated implementations: 6, 528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ResumeNoCountDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        LiveOutUIController.Destroy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.ResumeIngame(/* … */);
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.Core.Live.LiveLogic.RefreshInput);

    B11:
        UnresolvedCall();
    }

    public void RetryProcess(bool useTechnicalScore)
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
        if (x0 == 0) goto B32;
        LiveOutUIController.Destroy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        SoundManager.Stop(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        Core.Live.LiveLogic.Setup(/* … */);
        if (w20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Core.Live.NullSkillLogic>(/* … */);
        if (x22 == 0) goto B32;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.TechnicScoreLogic>(/* … */);
        if (x0 == 0) goto B32;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        if (x0 == 0) goto B32;
        _ = Core.Live.LiveLogic.Score;
        if (x20 == 0) goto B32;
        Core.Live.TechnicScoreLogic.GetScoreValueForm(/* … */);
        Core.Live.TechnicScoreLogic.SetupScore(/* … */);
        goto B15;

    B12:
        UnresolvedCall();
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x22 == 0) goto B32;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.ScoreLogic>(/* … */);
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.add_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.add_OnFailure(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    public void ShowConsecutiveAutoLiveRetireDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowConsecutiveAutoLiveConfirmRetireDialog);

    B4:
        UnresolvedCall();
    }

    public void ShowPauseDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowPauseDialog);

    B4:
        UnresolvedCall();
    }

    private void onFinishRetryAPI()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

}
