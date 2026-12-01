// Sekai.Core.Live.ChallengeLiveController
namespace Sekai.Core.Live;

class ChallengeLiveController
{
    public ChallengeLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B12;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B19;
        return Result();

    B6:
        if (x0 == 0) goto B18;
        _ = Core.Live.LiveLogic.IsAllPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Debug.LogError(/* … */);

    B12:
        return Result();

    B13:
        if (x0 == 0) goto B18;
        _ = Core.Live.LiveLogic.IsPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B16;
        return Result();

    B16:
        if (x0 == 0) goto B18;
        _ = Core.Live.LiveLogic.Score;
        // cmp w8, #0
        return Result();

    B18:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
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

    B2:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        Core.Live.LiveViewExt.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Core.Live.LiveLogic.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x20 == 0) goto B13;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.ScoreLogic>(/* … */);
        if (x20 == 0) goto B13;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        Core.Live.LiveLogic.add_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        Core.Live.LiveLogic.add_OnFailure(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        LiveOutUIController.Initialize(/* … */);
        Core.Live.LiveViewExt.OnLoad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B13:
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
        TailCall(Sekai.Core.Live.LiveViewExt.OnUnload);
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        Core.Live.BaseLiveController.OnExit(/* … */);
        Core.Live.LiveViewExt.Finish3D(/* … */);
        // cmp w8, #3
        if (ArmCondition.GE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        TailCall(Sekai.SceneManager.RequestScene);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B29;
        _ = Core.Live.LiveLogic.Score;
        if (x8 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<ChallengeLiveResultData>(/* … */);
        if (x28 == 0) goto B29;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x8 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        SceneManager.RequestScene(/* … */);
        return;

    B29:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.ResumePreparedPlaybackIngame(/* … */);
        TailCall(Sekai.Core.Live.LiveViewExt.MusicStart);

    B4:
        UnresolvedCall();
    }

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.GetTimeSyncedWithAudio(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PauseIngame(/* … */);
        Core.Live.LiveViewExt.Pause(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.LiveOutUIController.ShowPauseDialog);

    B23:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnResume()
    {
        if (x0 == 0) goto B4;
        LiveOutUIController.Destroy(/* … */);
        Core.Live.LiveViewExt.Countdown(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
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
        // Generated implementations: 1, 148 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<APIData.UserRetrySoloLiveRequest>(/* … */);
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.Score;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        LiveOutUIController.Destroy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.Stop(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Core.Live.LiveLogic.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x21 == 0) goto B22;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.ScoreLogic>(/* … */);
        if (x21 == 0) goto B22;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        Core.Live.LiveLogic.add_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        Core.Live.LiveLogic.add_OnFailure(/* … */);
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<Scripts.API.PostUserChallengeLiveRetryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B22:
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
        Core.Live.LiveViewExt.RhythmGameStart(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.LiveLogic.RefreshInput);

    B2:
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
        if (ArmCondition.EQ) goto B31;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        _ = Core.Live.LiveLogic.IsNotesAllFinished;
        if (w0 == 0) goto B10;
        CallIndirect(x9);

    B10:
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B18;
        Core.Live.LiveLogic.OnAutoInput(/* … */);
        goto B33;

    B31:
        return;

    B15:
        if (x0 == 0) goto B18;
        Core.Live.LiveLogic.OnInput(/* … */);

    B33:
        TailCall(Sekai.Core.Live.LiveViewExt.OnUpdate);

    B18:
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
        if (x20 == 0) goto B11;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 != 0) goto B8;
        if (x21 == 0) goto B11;
        // cmp w8, #2

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        Core.Live.LiveLogic.remove_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        Core.Live.LiveLogic.remove_OnFailure(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B11:
        UnresolvedCall();
    }

    private IEnumerator ResultAnim(float waitTime = 4)
    {
        // Generated implementations: 6, 464 bytes total.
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
        // Generated implementations: 6, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
