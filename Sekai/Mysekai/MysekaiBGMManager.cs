// Sekai.Mysekai.MysekaiBGMManager
namespace Sekai.Mysekai;

class MysekaiBGMManager
{
    public MysekaiBGMManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        OutGameBGMController.UnloadAll(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private UniTask FadeBGM(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1808 bytes, 124 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.SoundManager.SetBGMVolume x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: UnityEngine.Time.get_time x1
        // Generated implementations: 2, 1820 bytes total.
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

    private UserMysekaiMusicPlayFixtureSetting GetUserMysekaiMusicPlayFixtureSetting(int mysekaiSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B12;

    B10:
        return Result();

    B11:

    B12:
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    public bool IsPlayingBGM(string assetBundleName, string bgmName)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.OutGameBGMController.IsPlayingBGM);

    B2:
        UnresolvedCall();
    }

    public UniTask<bool> LoadAndPlayAsync(MysekaiMusicRecordModel musicRecordModel, bool isFadeLoop = false, CancellationToken ct)
    {
        // Async MoveNext: 676 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBGMManager.LoadAndPlayAsync x1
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
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> LoadAndPlayAsync(string assetBundleName, string bgmName, bool isFadeLoop = false, float startTime = 0, CancellationToken ct)
    {
        // Async MoveNext: 712 bytes, 33 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBGMManager.LoadBgmIfNeeded x1
        // Async call: Sekai.OutGameBGMController.LoadAndPlayAsync x1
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> LoadBgmIfNeeded(string assetBundleName, CancellationToken ct)
    {
        // Async MoveNext: 844 bytes, 35 blocks, 10 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.SuppressCancellationThrow x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownload x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Generated implementations: 2, 936 bytes total.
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

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B4;
        OutGameBGMController.UnloadAll(/* … */);

    B4:
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>.OnDestroy);
    }

    public override void OnFinalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B4;
        OutGameBGMController.UnloadAll(/* … */);

    B4:
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>.OnFinalize);
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiSingletonMonoBehaviour<object>.OnInitialize(/* … */);
        TailCall(Sekai.Mysekai.MysekaiBGMManager.Setup);
    }

    public void PauseBGM()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.OutGameBGMController.PauseBGM);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayBGMAsync(int mysekaiSiteId, CancellationToken ct)
    {
        // Async MoveNext: 1308 bytes, 70 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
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

    public UniTask PlayBGMAsync(int mysekaiSiteId, MysekaiMusicRecordModel musicRecordModel, CancellationToken ct)
    {
        // Async MoveNext: 872 bytes, 43 blocks, 16 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.LoadAndPlayAsync x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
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

    public UniTask PlayBGMAsync(int mysekaiSiteId, int phenomenaId, CancellationToken ct)
    {
        // Async MoveNext: 920 bytes, 44 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.TryPlayUserSettingBGM x1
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

    private UniTask PlayDefaultBGMAsync(string assetBundleName, string bgmName, CancellationToken ct)
    {
        // Async MoveNext: 744 bytes, 35 blocks, 13 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBGMManager.LoadAndPlayAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayDefaultBGMAsync(int mysekaiSiteId, int phenomenaId, CancellationToken ct)
    {
        // Async MoveNext: 2264 bytes, 158 blocks, 65 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetBundleNames.GetBgmName x3
        // Async call: Sekai.ClientConfig.Mysekai.get_DeliveryPhenomenaId x1
        // Async call: Sekai.MasterDataManager.GetMysekaiPhenomena x1
        // Async call: Sekai.MasterDataManager.GetMysekaiPhenomenaBgm x1
        // Async call: Sekai.MasterDataManager.GetMysekaiSiteBgm x2
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayDefaultBGMAsync x3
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

    public void ResumeBGM()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.OutGameBGMController.ResumeBGM);

    B2:
        UnresolvedCall();
    }

    public void SetFadeTime(float fadeTime)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<OutGameBGMController>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.GetCurrentBGMVolume(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask StartFade(float targetVolume)
    {
        // Async MoveNext: 1876 bytes, 102 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.SoundManager.GetCurrentBGMVolume x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Time.get_time x1
        // Generated implementations: 3, 1904 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TryPlayUserSettingBGM(int mysekaiSiteId, CancellationToken ct)
    {
        // Async MoveNext: 1268 bytes, 77 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.GetUserMysekaiMusicPlayFixtureSetting x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiMusicRecordModel..ctor x1
        // Async call: System.String.op_Equality x2
        // Generated implementations: 2, 1360 bytes total.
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

    public float get_InitialVolume()
    {
        return Result();
    }

    public bool get_IsPaused()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.OutGameBGMController.get_IsPaused);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSiteBGMPlaying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #0
        return Result();
    }

    public Nullable<MysekaiSiteType> get_PlayingMusicPlaySettingSiteType()
    {
        return Result();
    }

    private void set_InitialVolume(float value)
    {
        return;
    }

    private void set_PlayingMusicPlaySettingSiteType(Nullable<MysekaiSiteType> value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 14.
}
