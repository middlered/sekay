// Sekai.ScreenLayerScenario
namespace Sekai;

class ScreenLayerScenario
{
    public ScreenLayerScenario()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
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

    B2:
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScenarioAssetInfo>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B14;
        SubScreenStudio.Disable(/* … */);

    B10:
        if (x0 == 0) goto B14;
        ScenarioLive2dResourceManager.Initialize(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    public void ClearStoryEndLogCallback()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x8 == 0) goto B8;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private IEnumerator CollectBackgroundMovieBundleNames(ScenarioSceneData scenario, List<string> movieBundleNames)
    {
        // Generated implementations: 9, 2876 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator DownloadFileListWithLoadingScreen(List<string> downloadFiles)
    {
        // Generated implementations: 6, 1776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void EnableConsecutivePlayScenario(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.set_IsConsecutiveScenarioPlay);

    B5:
        UnresolvedCall();
    }

    public void EnableContinuousPlayStart(bool enable)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void EnabledBookMarkButton(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.EnabledBookMarkButton);

    B5:
        UnresolvedCall();
    }

    private UniTask FinishScreen()
    {
        // Async MoveNext: 2580 bytes, 164 blocks, 66 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ScenarioStudioCamera.BlurFadeOut x1
        // Async call: Sekai.ScreenManager.RemoveScreen x3
        // Async call: Sekai.ScreenManager.WhiteOut x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.TutorialManager.get_IsTutorial x1
        // Async call: Sekai.UIUtility.PlayLiveTransition x4
        // Async call: System.Action..ctor x4
        // Generated implementations: 6, 3180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ForceFinishAsync()
    {
        // Async MoveNext: 704 bytes, 44 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ScenarioPlayer.ExecuteAllSkip x1
        // Async call: Sekai.ScenarioPlayer.get_IsPlaying x1
        // Generated implementations: 2, 716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public int GetBookmarkSequenceId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool GetConsecutivePlayScenarioEnabled()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool GetIsPlayVoice()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private IEnumerator LoadScenarioSceneDataAsync()
    {
        // Generated implementations: 10, 8360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void OnBackButtonClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.DisableTapScreen(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        if (x20 == 0) goto B25;
        ScreenLayerHeader.HideScreen(/* … */);

    B22:
        if (x0 == 0) goto B25;
        ScenarioPlayer.UseConsecutivePlayButton(/* … */);
        if (x0 == 0) goto B25;
        ScenarioPlayer.EnabledBookMarkButton(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B25:
        UnresolvedCall();
    }

    public void OnClickAfternoon()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.SetAmbientColor);

    B5:
        UnresolvedCall();
    }

    public void OnClickEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScenarioPlayer.DetachModelEffect);

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScenarioPlayer.AttachModelEffect);

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScenarioPlayer.AttachModelEffect);

    B13:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScenarioPlayer.AttachModelEffect);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void OnClickEvening()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.SetAmbientColor);

    B5:
        UnresolvedCall();
    }

    public void OnClickNight()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.SetAmbientColor);

    B5:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        TailCall(Sekai.ScreenLayerScenario.ShowDownloadErrorDialogRetry);
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SubScreenStudio.Destroy);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        ScenarioPlayer.CloseWithoutAnimation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B27;
        SubScreenStudio.FadeOut(/* … */);
        goto B8;

    B6:
        if (x0 == 0) goto B27;
        SubScreenStudio.Disable(/* … */);

    B8:
        CP.SystemUtility.SafeCallback(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<ScreenLayerScenario.<UnloadSoundBundle>d__118>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        _ = TutorialManager.IsTutorial;
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B26;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B23:
        if (x19 == 0) goto B27;
        TailCall(Sekai.ScreenLayerHeader.ShowScreen);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        // Generated implementations: 1, 184 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B77;
        SubScreenStudio.Disable(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x0 == 0) goto B77;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B104:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B6;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B113;
        if ((w9 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B76;
        AssetManager.DisposeImmediate(/* … */);
        goto B17;

    B113:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B114:
        if (w8 == 0) goto B119;
        if ((w8 & (1UL << 0)) == 0) goto B120;

    B116:
        if (w8 == 0) goto B121;

    B117:
        if (x0 != 0) goto B30;
        goto B77;

    B119:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B116;

    B120:
        UnresolvedCall();
        if (w8 != 0) goto B117;

    B121:
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B30:
        Live2D.Live2DManager.DestroyLoaderAll(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B108:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        AssetManager.Dispose(/* … */);
        goto B34;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;

    B48:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterEpisodeMusicVideoCostume(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B77;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x20 == 0) goto B77;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B77;
        if (x22 != 0) goto B56;
        ApplicationLocalSettings.SetupMVCacheSettingData(/* … */);
        if (x0 == 0) goto B77;

    B56:
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B64:
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B65:
        if (x0 == 0) goto B77;
        ScenarioPlayer.Unload(/* … */);
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B77;
        ScreenManager.EnableTapScreen(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        if (w8 != 0) goto B73;
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        System.GC.Collect(/* … */);

    B73:
        if (x8 == 0) goto B77;
        return;

    B75:
        UnresolvedCall();
        goto B79;

    B76:
        UnresolvedCall();
        goto B79;

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B43;
        goto B101;

    B87:
        UnresolvedCall();
        goto B103;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B99;

    B122:
        // cmp w1, #1
        if (ArmCondition.NE) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B114;
        goto B101;

    B111:
        UnresolvedCall();
        goto B103;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishLoadScenario(AssetManager.BundleElement element)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, #8
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.HS) goto B12;

    B10:
        goto B13;

    B11:
        return;

    B12:
        // cmp x10, x9

    B13:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFinishPlayScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Camera.set_clearFlags(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.RemoveEffectOverlayLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B13:
        if (w8 == 0) goto B18;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B16:
        if (x20 == 0) goto B21;
        ScreenLayerTouchEffect.SetDefaultLayer(/* … */);
        if (w8 != 0) goto B14;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        SubScreenStudio.Enable(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.GetCurrentBGMName(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B14;
        // cmp x9, x1
        if (ArmCondition.NE) goto B13;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B15;

    B13:
        UnresolvedCall();

    B14:

    B15:
        UnresolvedCall();
        TailCall(Sekai.InvitationUtility.CancelNoticeView);

    B16:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerInsertNoti.CancelFriendNotice(/* … */);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.SubScreenStudio.FadeIn);

    B10:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerScenario.SetupClearFlags(/* … */);
        ScreenLayerScenario.SetupUICamera(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScenarioPlayer.Play(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void PlayNext()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        CallIndirect(x9);
        if (w8 == 0) goto B10;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B5:
        TailCall(Sekai.ScreenManager.FadeIn);

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B6:
        UnresolvedCall();
    }

    private void PlayUntil()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerScenario.SetupClearFlags(/* … */);
        ScreenLayerScenario.SetupUICamera(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        ScenarioPlayer.PlayUntil(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ResetScene()
    {
        CallIndirect(x9);
        TailJumpIndirect(x3);
    }

    public void SetFirstCoverColor(Color color)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetListBookMarkServices(BookMarkService[] listBookMarkServices)
    {
        if (x8 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetMovieSkipEnable(bool movieSkipEnableFlag)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetStudioParent(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B20;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(UnityEngine.Transform.set_localScale);

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B20:
        UnresolvedCall();
    }

    public void SetupArchiveAreaScenario(ActionSetData actionSetData, int actionSetId, string scenarioId, string backgroundABName, string backgroundFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        ScenarioPlayer.set_PlayScenarioType(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ActionSetPlayer>(/* … */);
        if (x23 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        ScenarioPlayer.set_ActionSetPlayer(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterActionSet(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetActionSetScenarioVoiceName(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetActionSetScenarioName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B37;
        if (x0 == 0) goto B38;
        ScenarioPlayer.AttachBgCover(/* … */);
        if (x0 == 0) goto B39;
        ScenarioPlayer.HideBackground(/* … */);
        if (x0 == 0) goto B40;
        ScenarioPlayer.SetupOutSideFill(/* … */);
        ScreenLayerScenario.SetupCommonParamators(/* … */);
        return;

    B26:
        UnresolvedCall();
        goto B73;

    B27:
        UnresolvedCall();
        goto B73;

    B28:
        UnresolvedCall();
        goto B73;

    B29:
        UnresolvedCall();
        goto B73;

    B30:
        UnresolvedCall();
        goto B73;

    B31:
        UnresolvedCall();
        goto B73;

    B32:
        UnresolvedCall();
        goto B73;

    B33:
        UnresolvedCall();
        goto B73;

    B34:
        UnresolvedCall();
        goto B73;

    B35:
        UnresolvedCall();
        goto B73;

    B36:
        UnresolvedCall();
        goto B73;

    B37:
        UnresolvedCall();
        goto B73;

    B38:
        UnresolvedCall();
        goto B73;

    B39:
        UnresolvedCall();
        goto B73;

    B40:
        UnresolvedCall();
        goto B73;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        TailCall(CP.LogUtility.LogException);

    B72:
        UnresolvedCall();
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupAreaScenario(ActionSetPlayer actionSetPlayer, int actionSetId, string scenarioId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        ScenarioPlayer.set_PlayScenarioType(/* … */);
        if (x0 == 0) goto B26;
        ScenarioPlayer.set_ActionSetPlayer(/* … */);
        if (x25 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterActionSet(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetActionSetScenarioVoiceName(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetActionSetScenarioName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B34;
        ScenarioPlayer.AttachBgCover(/* … */);
        if (x0 == 0) goto B35;
        ScenarioPlayer.HideBackground(/* … */);
        if (x0 == 0) goto B36;
        ScenarioPlayer.SetupOutSideFill(/* … */);
        ScreenLayerScenario.SetupCommonParamators(/* … */);
        return;

    B24:
        UnresolvedCall();
        goto B67;

    B25:
        UnresolvedCall();
        goto B67;

    B26:
        UnresolvedCall();
        goto B67;

    B27:
        UnresolvedCall();
        goto B67;

    B28:
        UnresolvedCall();
        goto B67;

    B29:
        UnresolvedCall();
        goto B67;

    B30:
        UnresolvedCall();
        goto B67;

    B31:
        UnresolvedCall();
        goto B67;

    B32:
        UnresolvedCall();
        goto B67;

    B33:
        UnresolvedCall();
        goto B67;

    B34:
        UnresolvedCall();
        goto B67;

    B35:
        UnresolvedCall();
        goto B67;

    B36:
        UnresolvedCall();
        goto B67;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        TailCall(CP.LogUtility.LogException);

    B66:
        UnresolvedCall();
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupClearFlags()
    {
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Camera.set_clearFlags);

    B5:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Camera.set_clearFlags);

    B9:
        UnresolvedCall();
    }

    private void SetupCommonParamators()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 == 0) goto B6;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetupLiveTalkScenario(string scenarioId, string bundleName, string voiceBundleName, string overwriteBackgroundName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        ScenarioPlayer.set_PlayScenarioType(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (x22 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B13;
        ScenarioPlayer.AttachBgCover(/* … */);
        if (x0 == 0) goto B13;
        ScenarioPlayer.HideBackground(/* … */);
        if (x0 == 0) goto B13;
        ScenarioPlayer.SetupOutSideFill(/* … */);
        TailCall(Sekai.ScreenLayerScenario.SetupCommonParamators);

    B13:
        UnresolvedCall();
    }

    public void SetupScenario(MasterSpecialStoryEpisode masterSpecialStoryEpisode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetSpecialStoryScenarioBundleName(/* … */);
        if (x8 == 0) goto B10;
        AssetBundleNames.GetSpecialStoryVoiceBundleName(/* … */);
        ScreenLayerScenario.SetupScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupScenario(string scenarioId, string bundleName, string voiceBundleName, int bookmarkSeaquenceId = 0, int episodeId = 0, BookMarkService bookMarkService)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        ScenarioPlayer.set_PlayScenarioType(/* … */);
        if (x27 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (x24 == 0) goto B17;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B17;
        ScenarioPlayer.AttachBgCover(/* … */);
        if (x0 == 0) goto B17;
        ScenarioPlayer.HideBackground(/* … */);
        if (x0 == 0) goto B17;
        ScenarioPlayer.SetupOutSideFill(/* … */);
        if (x0 == 0) goto B17;
        ScenarioPlayer.SetBookMarkService(/* … */);
        if (x8 == 0) goto B17;
        TailCall(Sekai.ScreenLayerScenario.SetupCommonParamators);

    B17:
        UnresolvedCall();
    }

    public void SetupScenarioDemo(List<ScreenLayerScenario.ScenarioFileSimpleElement> scenarioElementList, int startIndex)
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

    B2:
        if (x0 == 0) goto B38;
        ScenarioPlayer.set_PlayScenarioType(/* … */);
        if (x24 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        ScenarioPlayer.DebugRefreshScenarioData(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B34;
        if (x20 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x8 == 0) goto B36;

    B24:
        if (x0 == 0) goto B33;
        UnresolvedCall();
        goto B13;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x20 == 0) goto B38;
        ScenarioPlayer.AttachBgCover(/* … */);
        if (x0 == 0) goto B38;
        ScenarioPlayer.HideBackground(/* … */);
        if (x0 == 0) goto B38;
        ScenarioPlayer.SetupOutSideFill(/* … */);
        ScreenLayerScenario.SetupCommonParamators(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupUICamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (x19 == 0) goto B15;
        ScreenLayerTouchEffect.SetEffectLayer(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.AddEffectOverlayLayer);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void ShowDownloadErrorDialogRetry(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 320 bytes total.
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
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B14:
        UnresolvedCall();
    }

    private void ShowDownloadFailedDialog(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowResourceErrorDialog()
    {
        // Generated implementations: 1, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        return;

    B6:
        UnresolvedCall();
    }

    private void StopAsyncMethods()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        TailCall(CP.SystemUtility.StopCoroutine);
    }

    private IEnumerator UnloadSoundBundle()
    {
        // Generated implementations: 6, 1652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenLayerScenario.<UnloadSoundBundle>d__118>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        return;
    }

    public void UseConsecutivePlayButton(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.UseConsecutivePlayButton);

    B5:
        UnresolvedCall();
    }

    public ScreenLayerScenario.ExitSoundPlayMode get_ExitSoundPlay()
    {
        return Result();
    }

    public ScreenLayerScenario.ExitTransitionMode get_ExitTransition()
    {
        return Result();
    }

    public bool get_IsAllSkip()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioPlayer.IsAllSkip);

    B5:
        UnresolvedCall();
    }

    public bool get_IsDeleteVoicePack()
    {
        return Result();
    }

    public Action get_OnDownloadErrorEvent()
    {
        return Result();
    }

    public Action get_OnFinishScenario()
    {
        return Result();
    }

    public Action get_OnScenarioLayerExited()
    {
        return Result();
    }

    public Action get_OnScenarioLayerExitingStart()
    {
        return Result();
    }

    public Action get_OnScenarioLayerUnloadAll()
    {
        return Result();
    }

    public Action get_OnStartScenario()
    {
        return Result();
    }

    public ScreenLayerScenario.PlayerMode get_PlayMode()
    {
        return Result();
    }

    public UserStoryEpisodeBookmark get_UserStoryEpisodeBookmark()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public StoryType get_UserStoryEpisodeBookmarkStoryType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_ExitSoundPlay(ScreenLayerScenario.ExitSoundPlayMode value)
    {
        return;
    }

    public void set_ExitTransition(ScreenLayerScenario.ExitTransitionMode value)
    {
        return;
    }

    public void set_IsDeleteVoicePack(bool value)
    {
        return;
    }

    public void set_OnDownloadErrorEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFinishScenario(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnScenarioLayerExited(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnScenarioLayerExitingStart(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnScenarioLayerUnloadAll(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStartScenario(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_UserStoryEpisodeBookmark(UserStoryEpisodeBookmark value)
    {
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
