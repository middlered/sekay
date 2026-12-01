// Sekai.Core.Live.BaseLiveController
namespace Sekai.Core.Live;

class BaseLiveController
{
    public BaseLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.BaseController..ctor);
    }

    private void ApplyShaderPerformanceTime(float accumulateTimeApartFromPause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Core.LiveMonitorManager.SetTime(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Core.SekaiGlobalFlipBookProjector.SetTime(/* … */);
        Core.CharacterModel.set_MusicTime(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.Shader.SetGlobalFloat);

    B8:
        UnresolvedCall();
    }

    protected void CallPreExit()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailJumpIndirect(x2);

    B4:
        // cmp x8, #0
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void CheckBackKey()
    {
        TailCall(UnityEngine.Input.GetKeyDown);
    }

    protected IEnumerator LiveStart(float waitTime)
    {
        // Generated implementations: 6, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected virtual void LoadSound()
    {
        // Generated implementations: 1, 60 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLiveSEBundleName(/* … */);
        if (x20 == 0) goto B57;
        SoundManager.LoadSoundBundle(/* … */);
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<Live.Model.LiveSEAssetBundleModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B57;
        if (x0 == 0) goto B57;
        SoundManager.LoadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        AssetBundleNames.GetLiveMusicName(/* … */);
        if (x20 == 0) goto B57;
        SoundManager.LoadSoundBundle(/* … */);
        if (x8 == 0) goto B57;
        goto B15;

    B64:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x20 == 0) goto B57;
        SoundManager.LoadSoundBundle(/* … */);

    B14:
        if (x8 == 0) goto B57;

    B15:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B57;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w28, w20
        if (ArmCondition.GE) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B52;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        // cmp w28, w9
        if (ArmCondition.HS) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x20 == 0) goto B57;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x20 == 0) goto B57;
        SoundManager.LoadSoundBundle(/* … */);

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x20 == 0) goto B57;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (w9 != 0) goto B64;
        UnresolvedCall();
        goto B64;

    B52:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        CP.CRI.CriCore<object>.GetCueInfos(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, x9
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
    }

    protected IEnumerator MultiLivePrepareToStart(Action OnStart)
    {
        // Generated implementations: 6, 656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual IEnumerator MusicReady()
    {
        // Generated implementations: 6, 1012 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Application.set_backgroundLoadingPriority(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        Live.LiveConfig.LoadMasterConfig(/* … */);
        Live.LiveConfig.LoadOptionData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        NativeInput.Enable(/* … */);
        UnresolvedCall();
        CallConstructor<LiveOutUIController>(/* … */);
        UnresolvedCall();
        _ = CP.NativePlugin.CallTelephoneNotifier.Instance;
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 != 0) goto B19;
        UnresolvedCall();

    B18:

    B19:
        TailCall(CP.NativePlugin.CallTelephoneNotifier.set_OnReceiver);

    B20:
        UnresolvedCall();
    }

    protected virtual void OnBackKey()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        TailJumpIndirect(x2);

    B3:
        TailJumpIndirect(x2);

    B4:
        return;
    }

    protected override void OnDisable()
    {
        TailCall(Sekai.Core.BaseController.OnDisable);
    }

    protected override void OnEnable()
    {
        TailCall(Sekai.Core.BaseController.OnEnable);
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        NativeInput.Disable(/* … */);
        UnityEngine.Scripting.GarbageCollector.set_GCMode(/* … */);
        _ = CP.NativePlugin.CallTelephoneNotifier.Instance;
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x19 == 0) goto B18;
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B12;
        UnresolvedCall();

    B11:

    B12:
        CP.NativePlugin.CallTelephoneNotifier.set_OnReceiver(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.StopAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Movie.MovieManager.FreeAll(/* … */);
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Live.ScreenConfig.ResetResolution(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Scripting.GarbageCollector.set_GCMode);

    B18:
        UnresolvedCall();
    }

    protected virtual void OnFinished()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailJumpIndirect(x2);

    B5:
        // cmp x8, #0
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    protected virtual void OnMusicStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.ResumePreparedPlaybackIngame(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected virtual void OnPause()
    {
        return;
    }

    public virtual void OnPlayedInGameCutIn(MasterInGameCutInCharactersModel cutIn)
    {
        return;
    }

    protected virtual void OnReceiveTelephoneNorifier(CallTelephoneUseCaseType case)
    {
        // cmp w1, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    protected virtual void OnResume()
    {
        return;
    }

    protected virtual void OnRetire()
    {
        return;
    }

    protected virtual void OnRetry()
    {
        return;
    }

    protected virtual void OnRhythmGameStart()
    {
        return;
    }

    protected override void OnUpdate()
    {
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        Core.BaseController.OnUpdate(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B2;
        Core.Live.BaseLiveController.ApplyShaderPerformanceTime(/* … */);
        _ = UnityEngine.Time.unscaledDeltaTime;

    B2:
        return;
    }

    public void Pause()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void PreExit(float delay = 0, float waitTime = 4)
    {
        return;
    }

    public void Resume()
    {
        TailJumpIndirect(x2);
    }

    public void Retire()
    {
        TailJumpIndirect(x2);
    }

    public void Retry()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.FramerateUtility.SetFrameRate(/* … */);
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Live.LiveConfig.GetRenderTextureSize(/* … */);
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Live.ScreenConfig.DownResolution(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        if (x1 != 0) goto B11;
        ApplicationLocalSettings.SetupLiveVolume(/* … */);

    B11:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        SoundManager.SetupVolume(/* … */);
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        SekaiCharacterReflectionOffSettings.Clear(/* … */);
        CriWare.CriAtomAudioSession.GetPreferredIOBufferDuration(/* … */);
        CriWare.CriAtomAudioSession.GetCurrentIOBufferDuration(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AppLovinManager.IsChangeIOBufferDuration(/* … */);
        if (w0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AppLovinManager.ResetIOBufferDuration(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    protected virtual void Start()
    {
        return;
    }

    protected virtual void UpdateMusicTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        // cmp x0, #0
        if (ArmCondition.GT) goto B6;
        // cmp x8, #1
        if (ArmCondition.LT) goto B7;

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public RenderTexture get_BackgroundTexture()
    {
        return Result();
    }

    public Camera get_BaseCamera()
    {
        return Result();
    }

    public LiveBootDataBase get_BootData()
    {
        return Result();
    }

    public bool get_IsPlayableState()
    {
        // cmp w8, #1
        return Result();
    }

    public bool get_JustPlayingState()
    {
        // cmp w8, #1
        return Result();
    }

    public LiveSettingData get_Settings()
    {
        return Result();
    }

    public bool[] get_ValidCutInSettingsByCutInNo()
    {
        return Result();
    }

    protected float get_currentAudioLatencyMusicTimeMs()
    {
        return Result();
    }

    public LiveOutUIController get_liveOutUIController()
    {
        return Result();
    }

    protected void set_BackgroundTexture(RenderTexture value)
    {
        TailCall(Unresolved);
    }

    public void set_BaseCamera(Camera value)
    {
        TailCall(Unresolved);
    }

    protected void set_BootData(LiveBootDataBase value)
    {
        TailCall(Unresolved);
    }

    protected void set_Settings(LiveSettingData value)
    {
        TailCall(Unresolved);
    }

    public void set_ValidCutInSettingsByCutInNo(bool[] value)
    {
        TailCall(Unresolved);
    }

    private void set_liveOutUIController(LiveOutUIController value)
    {
        TailCall(Unresolved);
    }

}
