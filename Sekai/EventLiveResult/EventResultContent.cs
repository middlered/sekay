// Sekai.EventLiveResult.EventResultContent
namespace Sekai.EventLiveResult;

class EventResultContent
{
    static EventResultContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public EventResultContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DownloadEventAssets()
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

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B11;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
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
        if (x24 == 0) goto B12;
        AssetBundleManager.StartBundleListDownload(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Finish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        EventLiveResult.EventResultBackground.Release(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        EventUtility.GetEventIconAssetPath(/* … */);
        if (x8 == 0) goto B13;
        EventUtility.GetEventIconAssetPath(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        if (x20 == 0) goto B13;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.AssetManager.Dispose);

    B13:
        UnresolvedCall();
    }

    public void Initialize(EventResultContent.ViewData data)
    {
        TailCall(Unresolved);
    }

    public void OnClickMusicSelectButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerHeader.set_EnableButton(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B13:
        UnresolvedCall();
    }

    public void OnClickProgressButton()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        TailCall(CP.SystemUtility.SafeCallback);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void OnClickRetryLiveButton()
    {
        if (x8 == 0) goto B5;
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        UnresolvedCall();
    }

    private IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 6, 372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<OnDownloadRetry>d__35>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnFinishAutoLiveEndDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<ShowPostProcessDialogs>d__41>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private void OnFinishRewardDialog()
    {
        if (x0 == 0) goto B4;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B4:
        UnresolvedCall();
    }

    private void OnLoadBackground(AssetManager.BundleElement element)
    {
        return;
    }

    private void OnLoadCharacter(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        // cmp w8, #8
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B15;
        if (x20 == 0) goto B16;

    B6:
        // cmp x9, x8
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B9:
        if (w8 == 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B25;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B25;
        CallIndirect(x9);

    B20:
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B25:
        UnresolvedCall();
    }

    private void OnLoadLogo(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        // cmp w8, #8
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B15;
        if (x20 == 0) goto B16;

    B6:
        // cmp x9, x8
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B9:
        if (w8 == 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B25;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B25;
        CallIndirect(x9);

    B20:
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B25:
        UnresolvedCall();
    }

    private void OnPreDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        // cmp w22, w8
        if (ArmCondition.GE) goto B8;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<OnDownloadRetry>d__35>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B8:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnPreDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        return;
    }

    private void OnPreDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        return;
    }

    private void OnProgress()
    {
        if (x8 == 0) goto B5;
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        UnresolvedCall();
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<PlayCore>d__40>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    private IEnumerator PlayCore()
    {
        // Generated implementations: 8, 1420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<PlayCore>d__40>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B66;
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
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultScore.ViewData>(/* … */);
        if (x8 == 0) goto B63;
        if (x20 == 0) goto B63;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultStory.ViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x21 == 0) goto B63;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        // cmp w22, w0, lsl #1
        if (ArmCondition.LT) goto B16;
        if (x0 == 0) goto B63;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B16:
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B63;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B63;
        UI.UITextureLoader.Load(/* … */);
        EventLiveResult.EventResultContent.DownloadEventAssets(/* … */);
        if (x8 == 0) goto B63;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B63;
        EventLiveResult.EventResultBackground.Setup(/* … */);
        if (x0 == 0) goto B63;
        EventLiveResult.EventResultScore.Setup(/* … */);
        if (x0 == 0) goto B63;
        EventLiveResult.EventResultStory.Setup(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B35;
        if (x0 == 0) goto B63;
        LiveResultBoost.Setup(/* … */);

    B35:
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B63;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B63;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B63;
        UI.CustomText.SetWordingText(/* … */);
        if (x8 == 0) goto B63;
        if (x20 == 0) goto B63;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B49;
        goto B63;

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B63;

    B49:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        UI.CustomText.SetWordingText(/* … */);
        if (x0 == 0) goto B63;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B63:
        UnresolvedCall();
    }

    private IEnumerator ShowInheritLimitWarningDialog()
    {
        // Generated implementations: 8, 588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<ShowInheritLimitWarningDialog>d__43>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private IEnumerator ShowPostProcessDialogs()
    {
        // Generated implementations: 6, 548 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.<ShowPostProcessDialogs>d__41>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool get_IsBoost()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
