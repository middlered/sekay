// Sekai.ScreenLayerRankLiveLoading
namespace Sekai;

class ScreenLayerRankLiveLoading
{
    public ScreenLayerRankLiveLoading()
    {
        TailCall(Sekai.ScreenLayerLiveLoadingBase..ctor);
    }

    private void CompleteDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.UpdatePlayerStatusRequest>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B16;
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        RankLiveLoadingContent.UpdateProgress(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void FailedDownload()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B37;
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 != 0) goto B15;
        goto B18;

    B14:
        if (x9 == 0) goto B18;

    B15:

    B16:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x9 != 0) goto B31;
        goto B34;

    B30:
        if (x9 == 0) goto B34;

    B31:

    B32:
        // cmp x11, x21
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        TailJumpIndirect(x3);

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishTransition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SceneManager.RequestScene);

    B6:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B37;
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 != 0) goto B15;
        goto B18;

    B14:
        if (x9 == 0) goto B18;

    B15:

    B16:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 != 0) goto B31;
        goto B34;

    B30:
        if (x9 == 0) goto B34;

    B31:

    B32:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        TailCall(Sekai.ScreenLayerLiveLoadingBase.OnInitComponent);

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private void OnPreDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        if (x1 == 0) goto B5;
        // fcmp s0, s1
        // fcmp s0, #0.0
        TailCall(Sekai.ScreenLayerRankLiveLoading.SendMyDownloadProgress);

    B5:
        UnresolvedCall();
    }

    private void OnReceiveUpdateRoomStep(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B8;
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        // cmp w8, #5
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.ScreenLayerRankLiveLoading.OnSuccessAllPreparedProcess);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.IsInstantiatedScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.AddScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        ScreenLayerRankLiveCellPhone.ShowLoading(/* … */);
        TailCall(Sekai.ScreenLayerRankLiveLoading.StartDownload);

    B16:
        UnresolvedCall();
    }

    private void OnSuccessAllPreparedProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        RankLiveLoadingContent.UpdateProgress(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        RankLiveLoadingContent.UpdateProgress(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerLiveLoadingBase.StartTransition);

    B7:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void ReceiveOpponentDownloadProgress(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = RankLiveLoadingContent.Progress;
        // fcmp s1, s0
        if (ArmCondition.GE) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.RankLiveLoadingContent.UpdateProgress);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SendMyDownloadProgress(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        _ = RankLiveLoadingContent.Progress;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B49;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.AssetDownloadProgressRequest>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B46;

    B10:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (x22 == 0) goto B26;

    B13:
        if (x20 != 0) goto B27;
        goto B46;

    B49:
        return;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 != 0) goto B20;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.AssetDownloadProgressRequest>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B46;

    B20:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (x22 == 0) goto B33;

    B23:
        if (x20 != 0) goto B34;
        goto B46;

    B50:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B26:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.AssetDownloadProgressRequest>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B46;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B40;

    B32:
        UnresolvedCall();
        if (x22 != 0) goto B23;

    B33:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.AssetDownloadProgressRequest>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B46;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B42;

    B39:

    B40:
        CallIndirect(x8);
        goto B43;

    B41:

    B42:
        CallIndirect(x8);
        ScreenLayerRankLiveLoading.CompleteDownload(/* … */);

    B43:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        TailCall(Sekai.RankLiveLoadingContent.UpdateProgress);

    B46:
        UnresolvedCall();
    }

    private void StartDownload()
    {
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid StartDownloadAsync(CancellationToken ct)
    {
        // Async MoveNext: 2784 bytes, 145 blocks, 50 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x2
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x6
        // Async call: Sekai.AssetBundleNames.GetMusicVideoDataBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList x1
        // Async call: Sekai.BootAssetUtility.GetPrePreDownloadAssetBundleNameList x1
        // Async call: Sekai.CutInControlUtility.SetupCutInFlag x1
        // Async call: Sekai.ScreenLayerRankLiveLoading.StartMainDownload x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 8, 2932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void StartMainDownload()
    {
        // Generated implementations: 3, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<MusicVocalAssetCacheInfoUpdater>(/* … */);
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(/* … */);
        MusicVocalAssetCacheInfoUpdater.Save(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        BootAssetUtility.GetDownloadAssetBundleNameList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        MVSaveSettingUtility.AddMVCache(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x24 == 0) goto B13;
        TailCall(Sekai.AssetBundleManager.StartBundleListDownload);

    B12:
        TailCall(Sekai.ScreenLayerRankLiveLoading.SendMyDownloadProgress);

    B13:
        UnresolvedCall();
    }

    public void add_OnDownloadError(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private AssetDownloadProgressRequest get_AssetDownloadProgressRequest()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B4;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B4:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.AssetDownloadProgressRequest>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_SceneTransitioning()
    {
        return Result();
    }

    public void remove_OnDownloadError(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void set_SceneTransitioning(bool value)
    {
        return;
    }

}
