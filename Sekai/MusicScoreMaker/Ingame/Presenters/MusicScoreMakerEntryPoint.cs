// Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerEntryPoint
namespace Sekai.MusicScoreMaker.Ingame.Presenters;

class MusicScoreMakerEntryPoint
{
    public MusicScoreMakerEntryPoint()
    {
        TailCall(Sekai.SceneEntryPoint..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.WriteLog(/* … */);
        SceneEntryPoint.Awake(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        UnityEngine.Scripting.GarbageCollector.set_GCMode(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (x8 == 0) goto B17;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B20;
        goto B24;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;

    B20:
        AssetBundleMetaManager.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        AssetBundleManager.Initialize(/* … */);
        if (w8 == 0) goto B23;
        TailCall(Sekai.SoundUtility.SetupGlobalSeSettings);

    B23:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.SetupGlobalSeSettings);

    B24:
        UnresolvedCall();
    }

    protected override void ExitScene()
    {
        TailCall(Sekai.SceneEntryPoint.ExitScene);
    }

    public void OnApplicationPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.Pause);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.Resume);

    B7:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B47;
        if (x8 != 0) goto B5;
        ApplicationLocalSettings.SetupLiveVolume(/* … */);
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        SoundManager.SetupVolume(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        SoundManager.LoadSoundBundle(/* … */);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.CreateEmptyBaseCamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        // cmp w9, #3
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.SetScreenCoverDirect(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.FadeIn(/* … */);
        if (w8 != 0) goto B28;
        goto B27;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.FadeIn(/* … */);
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.AddScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x9 == 0) goto B39;
        if (x9 == 0) goto B39;
        if (x9 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B37:
        if (x8 != 0) goto B41;
        goto B45;

    B39:
        LiveTransitioner.SafeForceFinish(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B40:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B41:
        if (x19 == 0) goto B45;
        if (w8 == 0) goto B46;

    B43:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;

    B44:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B45:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B44;

    B47:
        UnresolvedCall();
    }

    public static MusicScoreMakerEntryPoint.MusicScoreMakerBootData get_BootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ApplicationLocalSettings get_LocalSettings()
    {
        return Result();
    }

    public static void set_BootData(MusicScoreMakerEntryPoint.MusicScoreMakerBootData value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public void set_LocalSettings(ApplicationLocalSettings value)
    {
        TailCall(Unresolved);
    }

}
