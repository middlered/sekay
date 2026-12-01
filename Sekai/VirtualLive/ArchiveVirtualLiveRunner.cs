// Sekai.VirtualLive.ArchiveVirtualLiveRunner
namespace Sekai.VirtualLive;

class ArchiveVirtualLiveRunner
{
    public ArchiveVirtualLiveRunner()
    {
        TailCall(System.Object..ctor);
    }

    private void OnDownloadError()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadInfo>(/* … */);
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B8;

    B5:
        if (w8 == 0) goto B11;

    B6:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        UnresolvedCall();
    }

    private void OnFinishedDownload()
    {
        // Generated implementations: 1, 384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.VirtualLiveUtility.ShowTutorialStory);
    }

    public UniTask Setup(MasterVirtualLive master, VirtualLvePlayMode playMode, Object commandObj)
    {
        // Async MoveNext: 1624 bytes, 94 blocks, 37 conditional branches.
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1636 bytes total.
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

    private void TransitionToCoreScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        VirtualLiveBootData.SetUpColorfulPassItemMaster(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SceneManager.RequestScene);

    B8:
        UnresolvedCall();
    }

    public void TransitionToSoloLive()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B6;
        if (x24 == 0) goto B7;

    B4:
        if (x19 == 0) goto B10;

    B12:
        VirtualLive.VirtualLiveAssetLoader.Download(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
        if (x24 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B10:
        UnresolvedCall();
    }

}
