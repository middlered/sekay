// Sekai.Mysekai.SiteEnvironmentViewController
namespace Sekai.Mysekai;

class SiteEnvironmentViewController
{
    public SiteEnvironmentViewController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CancelClossFade()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B2:
        return;
    }

    public void ChangePlainBgTexture(Texture2D texture)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlainBackground.ChangeTexture);

    B2:
        UnresolvedCall();
    }

    public UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
    {
        // Async MoveNext: 1652 bytes, 75 blocks, 25 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FieldCameraManager.SetRenderer x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.LoadData x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.PushAndRotateAssetBundles x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshEffectVisible x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshGlobalEffect x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshGridColor x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshPostProcess x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshRampTexture x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshShaderConfig x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshTimeline x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshUniqueEffect x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateSkyEffect(EnvironmentCrossFieldParam parameter, EnvironmentLoadData nextData)
    {
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B5;

    B4:
        Mysekai.SiteEnvironmentViewController.RefreshGlobalEffect(/* … */);

    B5:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.RefreshEffectVisible);

    B7:
        UnresolvedCall();
    }

    public UniTask CrossFade(EnvironmentCrossFieldParam environmentCrossFieldParam)
    {
        // Async MoveNext: 1392 bytes, 81 blocks, 33 conditional branches.
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CrossFadeCore(EnvironmentCrossFieldParam environmentCrossFieldParam, CancellationToken ct)
    {
        // Async MoveNext: 3720 bytes, 179 blocks, 68 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.EnvironmentShaderView.PrepareCrossFade x1
        // Async call: Sekai.Mysekai.EnvironmentSkyView.PrepareCrossFade x1
        // Async call: Sekai.Mysekai.EnvironmentSkyView.Setup x1
        // Async call: Sekai.Mysekai.SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.CreateSkyEffect x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.EmitCrossFadeUniqueEffect x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.PushAndRotateAssetBundles x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshPostProcess x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshShaderView x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshTimeline x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.StopSkyEffect x1
        // Async call: System.OperationCanceledException..ctor x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 3732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask DoCrossFadeAsync(float fadeTime, float startProgress, float endProgress, CancellationToken ct)
    {
        // Async MoveNext: 1300 bytes, 75 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.EnvironmentSkyView.set_FadeProgress x1
        // Async call: System.OperationCanceledException..ctor x1
        // Async call: UnityEngine.MaterialPropertyBlock.SetFloat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Renderer.SetPropertyBlock x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask EmitCrossFadeUniqueEffect(EnvironmentCrossFieldParam environmentCrossFieldParam, EnvironmentLoadData data, CancellationToken ct)
    {
        // Async MoveNext: 1920 bytes, 131 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.GetSiteUniqueEffectController x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshEffectVisible x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewController.RefreshUniqueEffect x1
        // Async call: Sekai.Mysekai.SiteUniqueEffectController.StopSiteEnvironmentEffect x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public SiteEnvironmentEffector GetGlobalEffector()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public SiteUniqueEffectController GetSiteUniqueEffectController(MysekaiSiteView siteView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool IsRequirePlainBackground(MysekaiSiteType siteType)
    {
        // cmp w8, #3
        return Result();
    }

    private static bool IsUseAssetBundle()
    {
        return Result();
    }

    private UniTask<EnvironmentLoadData> LoadData(string siteName, int phenomenaId)
    {
        // Async MoveNext: 1012 bytes, 31 blocks, 9 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnUpdate(float deltaTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 != 0) goto B7;
        goto B13;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B13;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 != 0) goto B14;
        goto B16;

    B13:
        if (x8 == 0) goto B16;

    B14:
        if (x22 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B18;
        Mysekai.EnvironmentShaderView.OnUpdate(/* … */);

    B18:
        if (x0 == 0) goto B20;
        Mysekai.EnvironmentSkyView.OnUpdate(/* … */);

    B20:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x22 == 0) goto B31;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B29;
        goto B30;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B28:
        if (x0 == 0) goto B30;

    B29:
        Mysekai.PostProcess.SiteEnvironmentPostProcessController.OnUpdate(/* … */);

    B30:
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.UpdateDither);

    B31:
        UnresolvedCall();
    }

    private void PushAndRotateAssetBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        // cmp w8, #5
        if (ArmCondition.LT) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.Dispose(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void PushAndRotateAssetBundles(List<string> bundleNames)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.SiteEnvironmentViewController.PushAndRotateAssetBundle(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        return;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshEffectVisible(ISiteController siteController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B8:
        _ = Mysekai.MysekaiSiteModel.IsIndoor;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B17;

    B13:
        return;

    B14:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B15:
        UnresolvedCall();

    B16:

    B17:
        CallIndirect(x8);
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.RefreshEffectVisible);
    }

    private void RefreshEffectVisible(bool isIndoor, MysekaiSiteView siteView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        Mysekai.SiteEnvironmentViewController.GetSiteUniqueEffectController(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B7:
        if (x21 == 0) goto B9;

    B8:
        Mysekai.SiteUniqueEffectController.SetShow(/* … */);

    B9:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B11:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B15:
        if (x22 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 != 0) goto B8;
        goto B9;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void RefreshEffectVisible(int siteId)
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B2;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.RefreshEffectVisible);

    B2:
        UnresolvedCall();
    }

    private void RefreshEffectVisible(string siteName, MysekaiSiteView siteView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        goto B6;

    B5:
        System.String.op_Equality(/* … */);

    B6:
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.RefreshEffectVisible);
    }

    private void RefreshGlobalEffect(EnvironmentLoadData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B30;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B27;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        if (x8 == 0) goto B30;
        Mysekai.SiteEnvironmentUtility.StopEffect(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B12:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B27;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B16:
        if (x0 == 0) goto B30;
        if (x21 == 0) goto B21;
        if (w8 == 0) goto B22;

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B27;

    B21:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B19;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B23:
        if (x20 == 0) goto B30;
        if (x1 != 0) goto B26;
        _ = UnityEngine.Component.transform;

    B26:
        Mysekai.SiteEnvironmentUtility.EmitEffect(/* … */);
        UnresolvedCall();

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x0 == 0) goto B30;
        TailCall(Sekai.Mysekai.FieldCameraEffectController.ChangeSiteEnvironmentEffect);

    B30:
        UnresolvedCall();
    }

    public void RefreshGridColor(SiteEnvironmentConfig environmentConfig)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.HUD.GridColorProfileLoader.LoadColorProfile(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B4:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B6:
        if (w8 == 0) goto B18;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B22:
        if (x0 != 0) goto B26;
        goto B19;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B26:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridManager.UpdateGridColor);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B18:
        UnresolvedCall();
        goto B7;

    B19:
        UnresolvedCall();
    }

    private void RefreshPostProcess(VolumeProfile profile)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x0 == 0) goto B19;
        TailCall(Sekai.Mysekai.EnvironmentPostProcessingView.SetProfile);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B19:
        UnresolvedCall();
    }

    private void RefreshRampTexture(Texture2D rampTexture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B13;
        Mysekai.EnvironmentSkyView.Setup(/* … */);
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.Mysekai.EnvironmentSkyView.SetMaterialTexture);

    B13:
        UnresolvedCall();
    }

    private void RefreshShaderConfig()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x0 == 0) goto B19;
        Mysekai.EnvironmentShaderView.SetEnvironmentData(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B19:
        UnresolvedCall();
    }

    private void RefreshShaderView(EnvironmentLoadData nextData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x0 == 0) goto B19;
        Mysekai.EnvironmentShaderView.SetEnvironmentData(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B19:
        UnresolvedCall();
    }

    private void RefreshTimeline(PlayableAsset playableAsset)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Playables.PlayableDirector.Play);

    B9:
        UnresolvedCall();
    }

    private void RefreshUniqueEffect(MysekaiSiteView siteView, EnvironmentLoadData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.SiteEnvironmentViewController.GetSiteUniqueEffectController(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SiteUniqueEffectController.ChangeSiteEnvironmentEffect);

    B5:
        UnresolvedCall();
    }

    public void SetSiteExtension(EnvironmentSiteExtensionData data)
    {
        TailCall(Unresolved);
    }

    public void SetTreasureShadowIntensity(int treasureIndex, float intensity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B24;
        // cmp w19, #2
        if (ArmCondition.GE) goto B10;
        if (x8 == 0) goto B24;
        // cmp w9, w19
        if (ArmCondition.LS) goto B25;
        if (x8 == 0) goto B24;

    B9:
        return;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public void SetTreasureShadowPosition(int treasureIndex, Vector3 treasurePosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B24;
        // cmp w19, #2
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B24;
        // cmp w9, w19
        if (ArmCondition.LS) goto B25;
        if (x8 == 0) goto B24;
        goto B19;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B13:
        if (w8 == 0) goto B22;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public void Setup(Camera camera)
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
        UnresolvedCall();
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Rendering.Mysekai.MysekaiLightManager.ClearCache(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B14;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B12:
        if (x0 == 0) goto B26;
        Mysekai.EnvironmentSkyView.Setup(/* … */);

    B14:
        Mysekai.SiteEnvironmentViewController.SetupLight(/* … */);
        if (x21 == 0) goto B26;
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.PostProcess.SiteEnvironmentPostProcessController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        Mysekai.PostProcess.SiteEnvironmentPostProcessController.Setup(/* … */);
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = UnityEngine.MeshFilter.mesh;
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.PlainBackground.SetupVertices(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.Playables.PlayableDirector.set_playableAsset);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void SetupComponents()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.SetupLight);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        Mysekai.EnvironmentSkyView.Setup(/* … */);
        TailCall(Sekai.Mysekai.SiteEnvironmentViewController.SetupLight);

    B8:
        UnresolvedCall();
    }

    private void SetupLight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B20;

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
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B9:
        if (w8 == 0) goto B16;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        goto B20;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B23;
        UnityEngine.Light.set_type(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Light.set_shadows(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public void SetupPlainBackgroundCamera(Camera camera)
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = UnityEngine.MeshFilter.mesh;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PlainBackground.SetupVertices);

    B3:
        UnresolvedCall();
    }

    private void SetupSky()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.EnvironmentSkyView.Setup);

    B8:
        UnresolvedCall();
    }

    public void ShowPlainBackground(bool isShow)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void StopSkyEffect(EnvironmentCrossFieldParam parameter, EnvironmentLoadData nextData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B21;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B10:
        // cmp w8, w9
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B21;

    B14:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (x8 == 0) goto B22;
        Mysekai.SiteEnvironmentUtility.StopEffect(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void UpdateDither(PlayerAvatarView avatarView, FieldCamera fieldCamera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B26;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B26;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B14:
        if (x21 == 0) goto B32;
        if (x20 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B32;
        if (x21 == 0) goto B32;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B27;
        if (w8 == 0) goto B28;

    B22:
        if (w8 == 0) goto B29;

    B23:
        if (w8 == 0) goto B30;

    B24:
        if (w8 == 0) goto B31;

    B25:

    B26:
        return;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B31:
        UnresolvedCall();
        goto B25;

    B32:
        UnresolvedCall();
    }

    public SiteEnvironmentPostProcessController get_PostProcessController()
    {
        return Result();
    }

}
