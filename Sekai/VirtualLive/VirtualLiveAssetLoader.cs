// Sekai.VirtualLive.VirtualLiveAssetLoader
namespace Sekai.VirtualLive;

class VirtualLiveAssetLoader
{
    public VirtualLiveAssetLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void AddMusicVocalCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicVocalAssetCacheInfoUpdater>(/* … */);
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x20 == 0) goto B41;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        if (x19 == 0) goto B40;
        MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(/* … */);
        goto B10;

    B28:
        if (x21 == 0) goto B36;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);

    B36:
        if (x20 != 0) goto B45;
        if (x19 == 0) goto B44;
        MusicVocalAssetCacheInfoUpdater.Save(/* … */);
        return;

    B39:
        UnresolvedCall();
        goto B43;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B29;
        goto B36;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ConfirmDownload(DisplayLayerType downloadDialoglayerType = (DisplayLayerType)4, Action onDownloadCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = AssetBundleManager.TotalDownloadFileSize;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowDownloadConfirmDialog);

    B6:
        UnresolvedCall();
    }

    public UniTask Download(Action onFinished, Action onError, Object commandObj, MasterVirtualLive master, bool isCheck = true, DisplayLayerType downloadDialoglayerType = (DisplayLayerType)4, Action onDownloadCancel)
    {
        // Async MoveNext: 1824 bytes, 119 blocks, 40 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.UserDataManager.AddTemporaryCache x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.ConfirmDownload x1
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Generated implementations: 2, 1836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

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
        return Result();
    }

    public bool IsNeedDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        VirtualLive.VirtualLiveAssetLoader.AddMusicVocalCache(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        if (x8 == 0) goto B16;
        TailJumpIndirect(x2);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public UniTask SetupBootData(VirtualLvePlayMode playMode, MasterVirtualLive[] loadLives)
    {
        // Async MoveNext: 1876 bytes, 103 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameList x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x2
        // Generated implementations: 2, 1888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StartDownload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowLoadingScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        ScreenLayerLoading.SetupFileListDownload(/* … */);
        TailCall(Sekai.ScreenLayerLoading.StartDownload);

    B8:
        UnresolvedCall();
    }

    public bool get_IsSetupSucceed()
    {
        return Result();
    }

    private void set_IsSetupSucceed(bool value)
    {
        return;
    }

}
