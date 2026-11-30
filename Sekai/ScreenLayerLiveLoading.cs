// Sekai.ScreenLayerLiveLoading
namespace Sekai;

class ScreenLayerLiveLoading
{
    static ScreenLayerLiveLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ScreenLayerLiveLoading()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask Finish()
    {
        // Async MoveNext: 1276 bytes, 80 blocks, 34 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.LoadingIndicatorAnimation.PlayAnimation x1
        // Async call: Sekai.ScreenLayerLiveLoading.NextScene x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.UI.Image.set_fillAmount x1
        // Generated implementations: 3, 1328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void FinishDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetBundleManager.StopDownloadCoroutine(/* … */);
        _ = TutorialManager.IsTutorial;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.SceneManager.RequestScene);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.HI) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        VirtualLiveUtility.InterruptionLoading(/* … */);
        if (x8 == 0) goto B15;

    B13:
        TailJumpIndirect(x2);

    B14:
        ScreenLayerLiveLoadingBase.ReturnScreen(/* … */);
        if (x8 != 0) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void HandleAction(CrossFader.FinishedStatus obj)
    {
        return;
    }

    private void NextScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = TutorialManager.IsTutorial;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerLiveLoadingBase.StartTransition);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (w8 == 0) goto B10;
        // cmp w23, w8
        if (ArmCondition.LE) goto B11;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B10:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GT) goto B7;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B14:
        UnresolvedCall();
    }

    private IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 6, 372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B5:
        UnresolvedCall();
    }

    private void OnFinishTransitionFadeOut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SceneManager.RequestScene(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveLoadingBase.OnInitComponent(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #7
        if (ArmCondition.HI) goto B10;
        TailJumpIndirect(x10);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        goto B20;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x8 == 0) goto B23;
        CallIndirect(x9);

    B23:
        if (x0 == 0) goto B40;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B27;
        if (w8 != 0) goto B30;
        ScreenLayerLiveLoading.StartDownload(/* … */);
        goto B30;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        InvitationUtility.CancelNoticeView(/* … */);
        if (x0 == 0) goto B40;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;

    B36:
        return;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B38:
        if (x19 == 0) goto B40;
        UnityEngine.Canvas.set_renderMode(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    private void OnMainDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    private void OnMainDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        if (x1 == 0) goto B8;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B7;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x0 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (x0 == 0) goto B8;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnPreDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        TailCall(Sekai.ScreenLayerLiveLoading.StartMainDownload);
    }

    private void OnPreDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void SetupMode(ScreenLayerLiveLoading.Mode mode)
    {
        return;
    }

    private void SetupView()
    {
        if (x0 == 0) goto B5;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.LoadingIndicatorAnimation.PlayAnimation);

    B5:
        UnresolvedCall();
    }

    private void StartDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (x0 == 0) goto B10;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<MusicVocalAssetCacheInfoUpdater>(/* … */);
        if (x20 == 0) goto B10;
        MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(/* … */);
        MusicVocalAssetCacheInfoUpdater.Save(/* … */);
        MVSaveSettingUtility.AddMVCache(/* … */);
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private UniTaskVoid StartDownloadAsync(CancellationToken ct)
    {
        // Async MoveNext: 2744 bytes, 150 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x2
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x6
        // Async call: Sekai.AssetBundleNames.GetMusicVideoDataBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList x1
        // Async call: Sekai.BootAssetUtility.GetPrePreDownloadAssetBundleNameList x1
        // Async call: Sekai.CutInControlUtility.SetupCutInFlag x1
        // Async call: Sekai.ScreenLayerLiveLoading.StartMainDownload x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 6, 2796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void StartMainDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (x0 == 0) goto B14;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<MusicVocalAssetCacheInfoUpdater>(/* … */);
        if (x20 == 0) goto B14;
        MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(/* … */);
        MusicVocalAssetCacheInfoUpdater.Save(/* … */);
        BootAssetUtility.GetDownloadAssetBundleNameList(/* … */);
        MVSaveSettingUtility.AddMVCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Sekai.AssetBundleManager.StartBundleListDownload);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateProgress(float progress)
    {
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x0 == 0) goto B5;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.LoadingIndicatorAnimation.PlayAnimation);

    B5:
        UnresolvedCall();
    }

    private IEnumerator WaitTutorialTransition()
    {
        // Generated implementations: 6, 488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public Action get_OnFinishedDownloadError()
    {
        return Result();
    }

    public void set_OnFinishedDownloadError(Action value)
    {
        TailCall(Unresolved);
    }

}
