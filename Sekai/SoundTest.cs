// Sekai.SoundTest
namespace Sekai;

class SoundTest
{
    public SoundTest()
    {
        TailCall(Sekai.SceneEntryPoint..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        SceneEntryPoint.Awake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetBundleManager.Initialize);

    B4:
        UnresolvedCall();
    }

    private void CreateScreen()
    {
        return;
    }

    private IEnumerator LoadSoundAssetBundle()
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

    public void OnClickBGM1()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlayBGM);

    B4:
        UnresolvedCall();
    }

    public void OnClickBGM2()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlayBGM);

    B4:
        UnresolvedCall();
    }

    public void OnClickBGM3()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlayBGM);

    B4:
        UnresolvedCall();
    }

    public void OnClickFadeSEPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlayEnvironmentSE(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void OnClickFadeSEStop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.StopEnvironmentSE(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnClickLoadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void OnClickPop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PopBGM);

    B4:
        UnresolvedCall();
    }

    public void OnClickPushPop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PushBGM);

    B4:
        UnresolvedCall();
    }

    public void OnClickRemoveAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetScenarioBgmName(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B6:
        UnresolvedCall();
    }

    public void OnClickSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void OnErrorDownload(AssetBundleManager.DownloadInfo info)
    {
        return;
    }

    private void OnFinishDownload(AssetBundleManager.DownloadInfo info)
    {
        TailCall(Sekai.SoundTest.ProcessAfterDownload);
    }

    private void OnFinishDownloadResourceList(HttpResult httpResult)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Debug.Log(/* … */);
        if (x20 != 0) goto B6;
        goto B14;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Debug.Log(/* … */);
        if (x20 == 0) goto B14;

    B6:
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        ScreenLayerLoading.SetupCategoryDownload(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenLayerLoading.StartDownload);

    B13:
        TailCall(Sekai.SoundTest.ProcessAfterDownload);

    B14:
        UnresolvedCall();
    }

    private void OnFinishLoadSound(bool isSucccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlayBGM);

    B4:
        UnresolvedCall();
    }

    private void OnReadyOutgame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.FadeOut(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.FadeIn);

    B8:
        UnresolvedCall();
    }

    private void ProcessAfterDownload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ReleaseLoadingScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.FadeOut(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.FadeIn);

    B9:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ShowLoadingScreen(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadResourceResultHandler>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Sekai.AssetBundleManager.DownloadResourceList);

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        return;
    }

}
