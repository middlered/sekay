// Sekai.Core.Live.TutorialLiveController
namespace Sekai.Core.Live;

class TutorialLiveController
{
    static TutorialLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public TutorialLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #3
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.IsAllPerfectCombo;
        if ((w0 & (1UL << 0)) == 0) goto B25;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B25:
        if (x0 == 0) goto B22;
        _ = Core.Live.LiveLogic.IsPerfectCombo;
        // cmp w0, #0
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B22:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnAwake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B6:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;

    B31:
        UnresolvedCall();
        CallConstructor<Core.Live.LiveLogic>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        Core.Live.LiveLogic.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        if (x20 == 0) goto B29;
        Core.Live.LiveLogic.SetSkillLogic(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.TutorialScoreLogic>(/* … */);
        if (x20 == 0) goto B29;
        Core.Live.LiveLogic.SetScoreLogic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B29;
        Core.Live.LiveLogic.add_OnFinished(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        LiveOutUIController.Initialize(/* … */);
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B24:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B24;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B29:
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
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Core.Live.BaseLiveController.OnExit(/* … */);
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B5:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x0 == 0) goto B15;
        _ = Core.Live.LiveLogic.Score;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<FreeLiveResultData>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SceneManager.RequestScene(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnMusicStart()
    {
        LiveTransitioner.SafeFinish(/* … */);
        if (x19 == 0) goto B6;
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

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B14;
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.PauseIngame(/* … */);
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.LiveOutUIController.ShowSkipDialog);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnResume()
    {
        if (x0 == 0) goto B9;
        LiveOutUIController.Destroy(/* … */);
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    protected override void OnRhythmGameStart()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.LiveOutUIController.ShowTutorialDialog);

    B9:
        UnresolvedCall();
    }

    private void OnSkip()
    {
        TailCall(Sekai.Core.BaseController.Exit);
    }

    protected override void OnUpdate()
    {
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        Core.BaseController.OnUpdate(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B11;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        Core.Live.LiveLogic.OnUpdate(/* … */);
        if (x0 == 0) goto B12;
        Core.Live.LiveLogic.OnInput(/* … */);
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void PreExit(float delay = 0, float waitTime = 4)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 != 0) goto B8;
        if (x21 == 0) goto B17;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B17;
        Core.Live.LiveLogic.remove_OnFinished(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B17:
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
        // Generated implementations: 6, 524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator TutorialDialogCallBack()
    {
        // Generated implementations: 6, 1244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected IEnumerator TutorialLiveStart(float waitTime)
    {
        // Generated implementations: 6, 564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
