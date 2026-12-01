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
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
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
        if (x22 == 0) goto B8;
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
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private LiveResultAnimationType GetLiveResultAnimationType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.LO) goto B29;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #2
        if (ArmCondition.NE) goto B26;
        return Result();

    B24:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Core.Live.ScoreLogic.IsAllPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B30;
        return Result();

    B26:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Debug.LogError(/* … */);

    B29:
        return Result();

    B30:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Core.Live.ScoreLogic.IsPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B34;
        return Result();

    B34:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp x8, #1
        if (ArmCondition.LT) goto B4;

    B4:
        TailCall(Sekai.Core.Live.BaseLiveController.MusicReady);

    B9:
        UnresolvedCall();
    }

    protected override void OnAwake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B74;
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

    B74:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;

    B6:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;

    B75:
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
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x21 == 0) goto B56;
        Core.Live.TechnicScoreLogic.GetScoreValueForm(/* … */);
        if (x8 == 0) goto B56;
        // cmp w10, #1
        if (ArmCondition.LT) goto B86;
        goto B21;

    B20:
        if (ArmCondition.EQ) goto B86;

    B21:
        if (x11 == 0) goto B20;
        // cmp w14, w13
        if (ArmCondition.LO) goto B20;
        // cmp x12, x9
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x20 == 0) goto B56;
        UnresolvedCall();

    B86:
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
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        goto B93;

    B92:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B96;

    B93:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B92;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B92;
        goto B103;

    B96:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();

    B99:
        goto B101;

    B100:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B104;

    B101:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B100;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B100;

    B103:
        UnresolvedCall();

    B104:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        LiveOutUIController.Initialize(/* … */);
        if (x20 == 0) goto B105;
        // cmp w8, #1
        if (ArmCondition.LT) goto B105;

    B53:
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B53;

    B105:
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
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        Core.Live.BaseLiveController.OnExit(/* … */);
        if (x20 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B5:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B42:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        goto B57;

    B7:
        // cmp w8, #3
        if (ArmCondition.GE) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x19 == 0) goto B52;
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsMusicScoreInfoReturnScreen(/* … */);
        if (w0 == 0) goto B54;
        goto B53;

    B34:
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
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B39;
        goto B24;

    B52:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsMusicScoreInfoReturnScreen(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B53:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;

    B39:

    B57:
        TailCall(Sekai.SceneManager.RequestScene);

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x19 == 0) goto B24;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B24;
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

    protected override void OnFinished()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #6
        if (ArmCondition.NE) goto B7;

    B5:
        return;

    B6:
        TailCall(Sekai.Core.Live.BaseLiveController.OnFinished);

    B7:
        Core.Live.SoloLiveController.UpdateFullComboDataHashIfNeeded(/* … */);
        TailCall(Sekai.Core.Live.SoloLiveController.ShowTestPlayFinishDialog);

    B8:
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
        if (w8 == 0) goto B27;

    B4:
        return;

    B27:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B5:
        Core.Live.SoloLiveController.PauseLive(/* … */);
        AutoLiveUtility.IsCreatedConsecutiveAutoLiveData(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B26;
        goto B31;

    B24:
        ConsecutiveAutoLiveView.Pause(/* … */);

    B8:
        if (x8 == 0) goto B26;

    B31:
        // cmp x23, x9
        if (ArmCondition.GE) goto B4;
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B14;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B14:
        if (x8 == 0) goto B26;
        // cmp x23, x9
        if (ArmCondition.HS) goto B22;
        if (x9 == 0) goto B8;
        // cmp w13, w12
        if (ArmCondition.LO) goto B8;
        // cmp x11, x10
        if (ArmCondition.NE) goto B8;
        if (x0 != 0) goto B24;

    B26:
        UnresolvedCall();

    B21:
        TailCall(Sekai.Core.Live.SoloLiveController.ShowPauseDialog);

    B22:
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        Core.Live.SoloLiveController.RetryProcess(/* … */);
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B15;

    B17:
        Core.Live.BaseLiveController.LiveStart(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        goto B21;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        Core.Live.SoloLiveController.ExecuteTournamentLiveRetryAPI(/* … */);
        goto B21;

    B6:
        Core.Live.SoloLiveController.RetryProcess(/* … */);
        Core.Live.SoloLiveController.ExecuteSoloLiveRetryAPI(/* … */);

    B21:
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

    private void OnReturnToMusicScoreMaker()
    {
        if (x0 == 0) goto B4;
        LiveOutUIController.Destroy(/* … */);
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w8, #0
        TailCall(Sekai.Core.Live.SoloLiveController.SetFinish);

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

    private void OnTestPlayConfirmCancel()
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
        TailCall(Sekai.LiveOutUIController.ShowMusicScoreMakerTestPlayPauseDialog);

    B4:
        UnresolvedCall();
    }

    private void OnTestPlayFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        // cmp w8, #6
        if (ArmCondition.NE) goto B3;

    B2:
        return;

    B3:
        Core.Live.SoloLiveController.UpdateFullComboDataHashIfNeeded(/* … */);
        TailCall(Sekai.Core.Live.SoloLiveController.ShowTestPlayFinishDialog);
    }

    private void OnTestPlayRetryConfirm()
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

    protected override void OnUpdate()
    {
        Core.Live.BaseLiveController.OnUpdate(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B74;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B69;
        if (x20 == 0) goto B32;
        if (x8 == 0) goto B32;
        goto B63;

    B62:
        if (x8 == 0) goto B32;

    B63:
        // cmp w22, w9
        if (ArmCondition.GE) goto B71;
        if (ArmCondition.HS) goto B75;
        if (x21 == 0) goto B32;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B62;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B71;
        CallIndirect(x9);
        goto B62;

    B69:
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.OnInput(/* … */);

    B71:
        _ = Core.Live.BaseLiveController.currentAudioLatencyMusicTimeMs;
        if (x20 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.LT) goto B74;

    B29:
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        // cmp x19, x8
        if (ArmCondition.LT) goto B29;

    B74:
        return;

    B32:
        UnresolvedCall();

    B75:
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
        // cmp w8, #6
        if (ArmCondition.NE) goto B48;
        return;

    B48:
        if (w8 != 0) goto B50;
        if (x8 == 0) goto B25;
        // cmp w8, #2

    B50:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w8, #0
        TailCall(Sekai.Core.Live.SoloLiveController.SetFinish);

    B25:
        UnresolvedCall();
    }

    private IEnumerator ResultAnim(float waitTime = 4, float finishWaitSeconds = 2)
    {
        // Generated implementations: 6, 636 bytes total.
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
        CallConstructor<Core.Live.NullSkillLogic>(/* … */);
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
        CallConstructor<Core.Live.ScoreLogic>(/* … */);
        if (x20 == 0) goto B32;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        goto B57;

    B56:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B60;

    B57:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B56;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B56;
        goto B67;

    B60:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        goto B65;

    B64:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B68;

    B65:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B64;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B64;

    B67:
        UnresolvedCall();

    B68:
        return;

    B32:
        UnresolvedCall();
    }

    private void SetFinish(float delay, float waitTime, float finishWaitSeconds)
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
        if (x19 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B8;

    B7:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B11;

    B8:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B7;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B18;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B16;

    B15:
        UnresolvedCall();
        // cmp x0, x20
        if (ArmCondition.EQ) goto B19;

    B16:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B15;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B15;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        TailCall(CP.DelayCall.Reserve);

    B20:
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowMusicScoreMakerFullComboCheckPauseDialog);

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowPauseDialog);

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LiveOutUIController.ShowMusicScoreMakerTestPlayPauseDialog);

    B4:
        UnresolvedCall();
    }

    private void ShowTestPlayFinishDialog()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B7;
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = Core.Live.ScoreLogic.IsPerfectCombo;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w24 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        TailCall(Sekai.LiveOutUIController.ShowMusicScoreMakerFullComboSuccessDialog);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        TailCall(Sekai.LiveOutUIController.ShowMusicScoreMakerTestPlayFinishDialog);

    B17:
        if (x21 == 0) goto B19;
        TailCall(Sekai.LiveOutUIController.ShowMusicScoreMakerFullComboFailedDialog);

    B19:
        UnresolvedCall();
    }

    private void UpdateFullComboDataHashIfNeeded()
    {
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Core.Live.ScoreLogic.IsPerfectCombo;
        if (w0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B9:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        return;

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void onFinishRetryAPI()
    {
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B10:
        Core.Live.BaseLiveController.LiveStart(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

}
