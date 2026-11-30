// Sekai.Core.Live.MusicVideoController
namespace Sekai.Core.Live;

class MusicVideoController
{
    public MusicVideoController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.BaseController..ctor);
    }

    private IEnumerator LiveExit(float waitTime)
    {
        // Generated implementations: 6, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void LoadSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.BaseLiveController.LoadSound(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveMusicName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B9:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        // Generated implementations: 6, 664 bytes total.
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

    B2:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B14:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B14;
        if (x22 == 0) goto B21;

    B17:
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B19;

    B21:
        if (x8 == 0) goto B9;
        // cmp w8, #0
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.LiveOutUIController.Initialize);

    B9:
        UnresolvedCall();
    }

    protected override void OnBackKey()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        CallIndirect(x9);
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B12:
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B22;

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        SoundManager.StopAll(/* … */);
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Live.ScreenConfig.ResetResolution(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B17;
        TailCall(Sekai.LiveOutUIController.PlayLiveTransition);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetReturnScreenTypeFromMusicVideo(/* … */);
        if (x19 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.SceneManager.RequestScene);

    B17:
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
        if (x20 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PauseIngame(/* … */);
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;

    B14:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnResume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.ResumeIngame(/* … */);
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnRetire()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;

    B11:
        TailCall(Sekai.Core.BaseController.Exit);

    B12:
        UnresolvedCall();
    }

    protected override void OnRhythmGameStart()
    {
        return;
    }

    protected override void OnSystemPause(bool pause)
    {
        if (w1 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        CallIndirect(x9);
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        Core.BaseController.OnUpdate(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;

    B14:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void PreExit(float delay = 0, float waitTime = 4)
    {
        // cmp w8, #6
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    protected override void Start()
    {
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B3;
        // fcmp s0, s1

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void SystemPause()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        CallIndirect(x9);
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
