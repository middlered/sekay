// Sekai.Core.Live.SoloLiveController
namespace Sekai.Core.Live;

class SoloLiveController
{
    public SoloLiveController()
    {
        TailCall(Sekai.Core.Live.BaseLiveController..ctor);
    }

    private void ExecuteSoloLiveRetryAPI()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APIData.UserRetrySoloLiveRequest>(/* … */);
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x20 == 0) goto B8;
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
        // Generated implementations: 1, 212 bytes total.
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
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        return Result();

    B6:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w9, w10
        if (ArmCondition.NE) goto B14;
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

    B14:
        // cmp w9, w10
        if (ArmCondition.NE) goto B16;
        return Result();

    B16:
        // cmp w8, #0
        return Result();

    B17:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        TailCall(Sekai.Core.Live.BaseLiveController.MusicReady);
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

    B2:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;

    B8:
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
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x21 == 0) goto B56;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.TechnicScoreLogic>(/* … */);
        if (x0 == 0) goto B56;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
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
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B56;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B37;

    B36:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B40;

    B37:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B36;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B36;
        goto B47;

    B40:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        goto B45;

    B44:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B48;

    B45:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B44;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B44;

    B47:
        UnresolvedCall();

    B48:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        LiveOutUIController.Initialize(/* … */);
        if (x20 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B55;

    B53:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B53;

    B55:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Core.Live.BaseLiveController.LiveStart(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if (ArmCondition.GE) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B24;
        goto B22;

    B12:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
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

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.SceneManager.RequestScene);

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
        Core.Live.BaseLiveController.OnMusicStart(/* … */);
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x19, x8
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
        Core.Live.BaseLiveController.OnUpdate(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        CallIndirect(x9);
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x8 == 0) goto B32;
        // cmp w9, #2
        if (ArmCondition.NE) goto B12;
        if (x9 == 0) goto B32;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;
        if (x9 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.LT) goto B12;
        CallIndirect(x9);

    B12:
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B24;
        if (x20 == 0) goto B32;
        if (x8 == 0) goto B32;
        goto B18;

    B17:
        if (x8 == 0) goto B32;

    B18:
        // cmp w22, w9
        if (ArmCondition.GE) goto B26;
        if (ArmCondition.HS) goto B33;
        if (x21 == 0) goto B32;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B17;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B26;
        CallIndirect(x9);
        goto B17;

    B24:
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.OnInput(/* … */);

    B26:
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B29:
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        // cmp x19, x8
        if (ArmCondition.LT) goto B29;

    B31:
        return;

    B32:
        UnresolvedCall();

    B33:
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
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B12:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp x19, x8
        if (ArmCondition.LT) goto B12;
        goto B4;

    B15:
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B25;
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B13;

    B12:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B16;

    B13:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;
        goto B23;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B21;

    B20:
        UnresolvedCall();
        // cmp x0, x20
        if (ArmCondition.EQ) goto B24;

    B21:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B20;

    B23:
        UnresolvedCall();

    B24:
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
        // Generated implementations: 6, 504 bytes total.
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
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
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
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x22 == 0) goto B32;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.TechnicScoreLogic>(/* … */);
        if (x0 == 0) goto B32;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B20;

    B19:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B23;

    B20:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B19;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B19;
        goto B30;

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B28;

    B27:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B31;

    B28:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B27;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B27;

    B30:
        UnresolvedCall();

    B31:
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
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        Core.Live.BaseLiveController.LiveStart(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

}
