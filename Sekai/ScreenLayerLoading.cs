// Sekai.ScreenLayerLoading
namespace Sekai;

class ScreenLayerLoading
{
    public ScreenLayerLoading()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadInfo>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLoading.HideAllLoadingView);

    B5:
        UnresolvedCall();
    }

    private void CloseLoadingScreenPlayLoginStoryDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void CloseNewsDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private IEnumerator ExitScreenCoroutine()
    {
        // Generated implementations: 6, 732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ForceRelease()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void HideAllLoadingView()
    {
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void HideBlack()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Hold(Object holdObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B7:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        TailCall(Sekai.InvitationUtility.CancelNoticeView);

    B2:
        UnresolvedCall();
    }

    public void OnClickNews()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnClickScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        ScreenLayerLoading.SetupTips(/* … */);
        goto B6;

    B13:
        ScreenLayerLoading.SetupComic(/* … */);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w9
        if (ArmCondition.LE) goto B4;
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B7;
        // fcmp s0, s1
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B7:
        _ = TutorialManager.IsTutorial;
        if (w0 == 0) goto B13;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B20:
        UnresolvedCall();
    }

    private void OnDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        if (x1 == 0) goto B6;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B5;
        // fcmp s0, s1
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnDownloadProgressCategory(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B11;
        if (x0 == 0) goto B12;
        CharacterIntroduction.UpdateProgressGauge(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 6, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDownloadingProgress(AssetBundleManager.DownloadInfo info)
    {
        if (x1 == 0) goto B6;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B5;
        // fcmp s0, s1
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnDownloadingProgressCategory(AssetBundleManager.DownloadInfo info)
    {
        TailCall(Sekai.ScreenLayerLoading.OnDownloadProgressCategory);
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
        if (x0 == 0) goto B8;
        CharacterIntroduction.Unload(/* … */);
        if (x0 == 0) goto B8;
        LoadingView.Unload(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void OnFinishMusicSelectDialog()
    {
        TailCall(Unresolved);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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

    private void OpenNewsDialog()
    {
        // Async MoveNext: 884 bytes, 37 blocks, 12 conditional branches.
        // Async call: Sekai.NewsDialog.Setup x1
        // Async call: Sekai.NewsUtility.UpdateAsync x1
        // Async call: Sekai.NewsUtility.get_ValidateData x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Release(Object holdObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x8 == 0) goto B13;
        // cmp w8, #0
        if (ArmCondition.GT) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void ResetSystemSettings()
    {
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        TailCall(CP.FramerateUtility.SetFrameRate);
    }

    public void SetMultiLiveResultText(int current, int max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);

    B9:
        if (x0 == 0) goto B11;
        LoadingView.SetDescription(/* … */);
        return;

    B11:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogException(/* … */);
        return;

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupBackgroundView(ScreenLayerLoading.BackgroundViewType viewType)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;

    B1:
        return;

    B2:
        if (x0 == 0) goto B17;
        LoadingBackgroundViewBase.Hide(/* … */);
        if (x0 == 0) goto B17;
        LoadingBackgroundViewBase.Hide(/* … */);
        if (x0 == 0) goto B17;
        LoadingBackgroundViewBase.Hide(/* … */);
        // cmp w20, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.NE) goto B1;
        if (x0 == 0) goto B17;
        LoadingBackgroundViewBase.Setup(/* … */);
        if (x0 != 0) goto B16;
        goto B17;

    B11:
        if (x0 == 0) goto B17;
        LoadingBackgroundViewBase.Setup(/* … */);
        if (x0 != 0) goto B16;
        goto B17;

    B14:
        if (x0 == 0) goto B17;
        LoadingBackgroundViewBase.Setup(/* … */);
        if (x0 == 0) goto B17;

    B16:
        TailCall(Sekai.LoadingBackgroundViewBase.Show);

    B17:
        UnresolvedCall();
    }

    public void SetupCategoryDownload(List<string> categories, List<string> addBundleNameList, Action<AssetBundleManager.DownloadInfo> onFinished, Action<AssetBundleManager.DownloadInfo> onError)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerLoading.HideAllLoadingView(/* … */);
        if (x20 == 0) goto B6;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B5;
        // fcmp s0, s1
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupComic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMaterTips(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B15;
        if (x10 == 0) goto B10;
        if (x1 == 0) goto B14;
        // cmp w11, w10
        if (ArmCondition.NE) goto B10;
        // cmp w10, w8
        if (ArmCondition.HS) goto B15;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        LoadingView.Setup(/* … */);
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void SetupFileListDownload(List<string> addBundleNameList, Action<AssetBundleManager.DownloadInfo> onFinished, Action<AssetBundleManager.DownloadInfo> onError)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerLoading.HideAllLoadingView(/* … */);
        if (x20 == 0) goto B6;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B5;
        // fcmp s0, s1
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetupLiveBackground()
    {
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);
    }

    public void SetupLoading(ScreenLayerLoading.LoadingViewType viewType = (ScreenLayerLoading.LoadingViewType)-1)
    {
        UnresolvedCall();
        if (x21 == 0) goto B6;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B5;
        // fcmp s0, s1
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        LoadingIndicatorAnimation.PlayAnimation(/* … */);

    B5:
        TailCall(Sekai.ScreenLayerLoading.SetupLoadingView);

    B6:
        UnresolvedCall();
    }

    private void SetupLoadingView()
    {
        // cmn w1, #1
        if (ArmCondition.NE) goto B4;
        _ = TutorialManager.IsTutorial;
        if ((w0 & (1UL << 0)) != 0) goto B3;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.LE) goto B6;

    B3:

    B4:

    B5:
        ScreenLayerLoading.SetupLoadingView(/* … */);
        return;

    B6:
        goto B5;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogException);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupLoadingView(ScreenLayerLoading.LoadingViewType type)
    {
        ScreenLayerLoading.HideAllLoadingView(/* … */);
        _ = TutorialManager.IsTutorial;
        // cmp w0, #0
        // cmp w8, #1
        if (ArmCondition.GT) goto B15;
        if (w8 == 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.ScreenLayerLoading.SetupTips);

    B15:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);

    B6:
        return;

    B2:
        TailCall(Sekai.ScreenLayerLoading.SetupComic);

    B3:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);

    B11:
        UnresolvedCall();
    }

    public void SetupMultiLive()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);

    B3:
        UnresolvedCall();
    }

    public void SetupRankLive()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);

    B3:
        UnresolvedCall();
    }

    private void SetupTips()
    {
        // Generated implementations: 2, 100 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMaterTips(/* … */);
        if (w9 == 0) goto B42;
        if (x1 != 0) goto B46;
        goto B43;

    B42:
        UnresolvedCall();
        if (x1 != 0) goto B46;

    B43:
        if (w10 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B39;
        if (x10 == 0) goto B52;
        if (x20 == 0) goto B38;
        // cmp w11, w10
        if (ArmCondition.NE) goto B32;
        // cmp w10, w8
        if (ArmCondition.HS) goto B39;

    B52:
        UnresolvedCall();
        if (x20 == 0) goto B38;
        MasterTip.GetViewType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B33;
        goto B37;

    B32:
        UnresolvedCall();
        MasterTip.GetViewType(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B37;

    B33:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        LoadingView.Setup(/* … */);

    B37:
        TailCall(Sekai.ScreenLayerLoading.SetupBackgroundView);

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public void ShowBlack()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void ShowLoadingScreenPlayLoginStoryDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void StartDownload()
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
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B28;
        if (w8 != 0) goto B9;
        ScreenLayerLoading.HideAllLoadingView(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        CharacterIntroduction.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x25 == 0) goto B23;
        AssetBundleManager.StartCategoryDownload(/* … */);

    B9:
        _ = TutorialManager.IsTutorial;
        if (w0 == 0) goto B22;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B23;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        TailCall(AdjustManager.TrackEvent);

    B28:
        ScreenLayerLoading.SetupLoadingView(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x24 == 0) goto B23;
        AssetBundleManager.StartBundleListDownload(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = TutorialManager.IsTutorial;
        if (w0 != 0) goto B25;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private void SuccessFinish(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void UnloadBackgroundView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private IEnumerator WaitDefaultMusicDialog(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 6, 432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitForFinished()
    {
        // Generated implementations: 6, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ScreenLayerLoading.DownloadStatus get_CurrentDownloadStatus()
    {
        return Result();
    }

    public int get_CurrentHoldObjectCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public ScreenLayerLoading.LoadingViewType get_CurrentViewType()
    {
        return Result();
    }

    public ScreenLayerLoading.LoadingViewType get_InitViewType()
    {
        return Result();
    }

    public void set_InitViewType(ScreenLayerLoading.LoadingViewType value)
    {
        return;
    }

}
