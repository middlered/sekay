// Sekai.Core.Live.MusicVideoController
namespace Sekai.Core.Live;

class MusicVideoController
{
    public MusicVideoController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.BaseController..ctor);
    }

    private IEnumerator LiveExit(float waitTime)
    {
        // Generated implementations: 6, 436 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        Core.Live.BaseLiveController.LoadSound(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetLiveMusicName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B9:
        UnresolvedCall();
    }

    protected override IEnumerator MusicReady()
    {
        // Generated implementations: 6, 648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Core.Live.MusicVideoController.<MusicReady>d__5>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnAwake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        Core.Live.BaseLiveController.OnAwake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        Live.LiveViewFactory.Create(/* … */);
        UnresolvedCall();
        Core.Live.LiveViewExt.Setup(/* … */);
        Core.Live.LiveViewExt.OnLoad(/* … */);
        if (x8 == 0) goto B9;
        // cmp w8, #0
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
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
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        CallIndirect(x9);
        TailCall(Sekai.Core.Live.LiveViewExt.Pause);

    B21:
        TailJumpIndirect(x2);

    B22:
        return;
    }

    protected override void OnExit()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        Core.Live.LiveViewExt.Finish3D(/* … */);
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
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B17;
        TailCall(Sekai.LiveOutUIController.PlayLiveTransition);

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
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
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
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

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PauseIngame(/* … */);
        TailCall(Sekai.Core.Live.LiveViewExt.Pause);

    B20:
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
        TailCall(Sekai.Core.Live.LiveViewExt.Resume);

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
        if (w1 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        CallIndirect(x9);
        TailCall(Sekai.Core.Live.LiveViewExt.Pause);

    B18:
        return;
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        Core.BaseController.OnUpdate(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B23;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        TailCall(Sekai.Core.Live.LiveViewExt.OnUpdate);

    B23:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void PreExit(float delay = 0, float waitTime = 4)
    {
        // cmp w8, #6
        if (ArmCondition.NE) goto B9;
        return;

    B9:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // fcmp s0, s1

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void SystemPause()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        CallIndirect(x9);
        TailCall(Sekai.Core.Live.LiveViewExt.Pause);

    B16:
        return;
    }

}
