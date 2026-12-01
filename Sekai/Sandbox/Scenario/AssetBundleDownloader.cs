// Sekai.Sandbox.Scenario.AssetBundleDownloader
namespace Sekai.Sandbox.Scenario;

class AssetBundleDownloader
{
    public AssetBundleDownloader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask<bool> DownloadAssetBundleAsync()
    {
        // Async MoveNext: 1276 bytes, 66 blocks, 23 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleManager.DownloadResourceList x1
        // Async call: Sekai.AssetBundleManager.Initialize x1
        // Async call: Sekai.AssetBundleManager.DownloadResourceResultHandler..ctor x1
        // Async call: Sekai.Sandbox.Scenario.AssetBundleDownloader.OverwriteEnvironmentSettings x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> DownloadAsync()
    {
        // Async MoveNext: 1268 bytes, 65 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Sandbox.Scenario.AssetBundleDownloader.DownloadAssetBundleAsync x1
        // Async call: Sekai.Sandbox.Scenario.AssetBundleDownloader.LoginAsync x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> LoginAsync()
    {
        // Async MoveNext: 1092 bytes, 57 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnErrorDownload(AssetBundleManager.DownloadInfo info)
    {
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishDownload(AssetBundleManager.DownloadInfo info)
    {
        TailCall(Sekai.Sandbox.Scenario.AssetBundleDownloader.ProcessAfterDownload);
    }

    private void OnFinishDownloadResourceList(HttpResult httpResult)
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
        if (x20 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        ScreenLayerLoading.SetupCategoryDownload(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenLayerLoading.StartDownload);

    B10:
        Sandbox.Scenario.AssetBundleDownloader.ProcessAfterDownload(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishedLogin(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x21 == 0) goto B7;

    B3:
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B8;
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x21 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OverwriteEnvironmentSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (x0 == 0) goto B33;
        System.String.Split(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B36;
        if (w8 == 0) goto B39;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B43;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B45;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LT) goto B26;
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B49;
        if (x0 == 0) goto B50;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        AssetBundleManager.OverwriteDataVersion(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B72;

    B36:
        UnresolvedCall();
        goto B72;

    B39:
        UnresolvedCall();
        goto B72;

    B42:
        UnresolvedCall();
        goto B72;

    B43:
        UnresolvedCall();
        goto B72;

    B44:
        UnresolvedCall();
        goto B72;

    B45:
        UnresolvedCall();
        goto B72;

    B46:
        UnresolvedCall();
        goto B72;

    B47:
        UnresolvedCall();
        goto B72;

    B48:
        UnresolvedCall();
        goto B72;

    B49:
        UnresolvedCall();
        goto B72;

    B50:
        UnresolvedCall();
        goto B72;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        TailCall(CP.LogUtility.LogError);

    B71:
        UnresolvedCall();
        UnresolvedCall();

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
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
        ScreenManager.FadeIn(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
