// Sekai.OutGameController
namespace Sekai;

class OutGameController
{
    public OutGameController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicViewDataCache>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SceneEntryPoint..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.WriteLog(/* … */);
        SceneEntryPoint.Awake(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        UnityEngine.Scripting.GarbageCollector.set_GCMode(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<OutGameBGMController>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (x8 == 0) goto B34;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B20;
        goto B32;

    B12:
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
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B34:
        UnresolvedCall();
        CallConstructor<OutGameBootData>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;

    B20:
        AssetBundleMetaManager.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        AssetBundleManager.Initialize(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;
        goto B27;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B27;

    B25:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B32;
        Live2D.Live2DManager.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B32;
        UserDataManager.add_OnUpdateUserMusic(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        SoundUtility.SetupGlobalSeSettings(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    private void CreateScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x9 == 0) goto B9;
        if (w10 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B5:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        if (x9 == 0) goto B9;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B13;

    B9:
        UnresolvedCall();
    }

    private UniTask CreateScreenCore()
    {
        // Async MoveNext: 9372 bytes, 632 blocks, 255 conditional branches.
        // Async call: CP.API.APIUtility.ExecuteGetModuleMaintenance x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter..ctor x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.DeleteExtraMusicVocalAssetBundle x1
        // Async call: Sekai.ClientConfigMusicCacheNumModel..ctor x1
        // Async call: Sekai.CommunityReportUtility.UpdateReportedUserIdCache x1
        // Async call: Sekai.MVSaveSettingUtility.UpdateMVCache x3
        // Async call: Sekai.Multiplay.MultiLiveUtility.CheckStatusAndReportOwn x1
        // Async call: Sekai.MusicCacheSettingData.SaveToStorage x1
        // Async call: Sekai.MusicCacheSettingDataModel..ctor x1
        // Async call: Sekai.MusicCacheSettingDataModel.get_CacheNumType x2
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsMusicScoreInfoReturnScreen x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.TryNavigateToMusicScoreInfo x1
        // Async call: Sekai.MusicUtility.ExcuteMusicVideoAPI x1
        // Async call: Sekai.OutGameController.PlayBgm x2
        // Async call: Sekai.OutGameController.StackForMusicScoreMakerTop x3
        // Async call: Sekai.OutGameController.SuperVirtualLiveComeBackProcess x1
        // Async call: Sekai.ScreenLayerEventStorySelect.BootData..ctor x1
        // Async call: Sekai.ScreenLayerInventory.BootArg..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x2
        // Async call: Sekai.ScreenManager.ChangeUIScreen x4
        // Async call: Sekai.ScreenManager.ClearScreenStack x4
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.FadeOut x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushScreenStack x9
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x23
        // Async call: Sekai.SuperVirtualLive.ConnectionStorageCache.Delete x1
        // Async call: Sekai.SuperVirtualLive.ConnectionStorageCache.get_Exists x1
        // Async call: Sekai.TutorialManager.CreateBootScreen x1
        // Async call: Sekai.TutorialManager.get_IsTutorial x1
        // Async call: Sekai.UserDataManager.GetEventStorySelectReturnData x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 5, 9628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask DeleteMusicVocalAssets(Action onFinish)
    {
        // Async MoveNext: 2540 bytes, 154 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter..ctor x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.DeleteExtraMusicVocalAssetBundle x1
        // Async call: Sekai.ClientConfigMusicCacheNumModel..ctor x1
        // Async call: Sekai.MusicCacheSettingData.SaveToStorage x1
        // Async call: Sekai.MusicCacheSettingDataModel..ctor x1
        // Async call: Sekai.MusicCacheSettingDataModel.get_CacheNumType x1
        // Async call: Sekai.MusicCacheSettingDataModel.get_Exists x1
        // Async call: Sekai.OutGameController.<>c__DisplayClass47_0..ctor x1
        // Async call: Sekai.ScreenLayerAssetRemoving.ResetGauge x1
        // Async call: Sekai.ScreenLayerAssetRemoving.Setup x1
        // Async call: Sekai.ScreenManager.ReleaseAssetRemovingScreen x1
        // Async call: Sekai.ScreenManager.ShowAssetRemovingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 2708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask DownloadStartApp()
    {
        // Async MoveNext: 4520 bytes, 274 blocks, 96 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AdditionalDownloadConfirmDialog.Setup x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.AssetBundleManager.InitCategoryDownloadInfo x1
        // Async call: Sekai.AssetBundleManager.get_TotalDownloadFileSize x1
        // Async call: Sekai.AssetBundleNames.GetLimitedTitleName x3
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.LimitedTitleLocalCacheData.DeleteCache x1
        // Async call: Sekai.LimitedTitleLocalCacheData.LoadFromStorage x1
        // Async call: Sekai.LimitedTitleLocalCacheData.SaveToStorage x1
        // Async call: Sekai.OutGameController.IsTutorialDL x2
        // Async call: Sekai.OutGameController.ProcessAfterDownload x1
        // Async call: Sekai.OutGameController.<>c__DisplayClass42_0..ctor x1
        // Async call: Sekai.OutGameController.<>c__DisplayClass42_1..ctor x1
        // Async call: Sekai.PersistentDataUtility.Delete<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerLoading.SetupCategoryDownload x1
        // Async call: Sekai.ScreenLayerLoading.StartDownload x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlayBGM x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: Sekai.TitleUtility.GetDownloadRequireLimitedTitles x1
        // Async call: Sekai.TutorialManager.ShowDownloadDialog x1
        // Async call: Sekai.TutorialManager.get_IsRequireDownloadSelect x1
        // Async call: Sekai.TutorialManager.get_IsTutorial x2
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Double.ToString x1
        // Async call: System.Enum.ToString x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Math.Round x1
        // Generated implementations: 7, 5152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteSystemAPI(APICore<A, B>.OnAPIEventHandler onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<GetSystemAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void ExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SceneEntryPoint.ExitScene(/* … */);
        if (x0 == 0) goto B18;
        Live2D.Live2DManager.Destroy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        // cmp w8, #5
        // ccmp w8, #9, #4, ne
        if (ArmCondition.EQ) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.StopBGM(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B18;
        if (x8 != 0) goto B9;
        ApplicationLocalSettings.SetupSystemVolume(/* … */);
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        SoundManager.SetupVolume(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        // cmp w8, #5
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.OutGameBGMController.UnloadAll);

    B18:
        UnresolvedCall();
    }

    private bool IsTutorialDL()
    {
        _ = TutorialManager.IsTutorial;
        if (w0 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #0xa

    B4:
        return Result();
    }

    public void OnApplicationPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.Pause);

    B5:
        if (x0 == 0) goto B7;
        SoundManager.Resume(/* … */);
        TailCall(Sekai.OutGameController.ExecuteSystemAPI);

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B5;
        UserDataManager.remove_OnUpdateUserMusic(/* … */);
        if (x0 == 0) goto B5;
        MusicViewDataCache.Dispose(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnErrorDownload(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B6:
        UnresolvedCall();
    }

    private void OnFinishDownload(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B4;
        TailCall(Sekai.OutGameController.ProcessAfterDownload);

    B4:
        UnresolvedCall();
    }

    private void OnFinishDownloadResourceList(HttpResult httpResult)
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (x20 == 0) goto B18;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B17;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B18;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnFinishOutGameStartSystemAPI(APICore<EmptyRequest, SystemResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B12:
        if (x8 != 0) goto B15;
        goto B10;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadResourceResultHandler>(/* … */);
        if (x21 == 0) goto B10;
        TailCall(Sekai.AssetBundleManager.DownloadResourceList);

    B9:
        TailCall(Sekai.OutGameController.ProcessAfterDownload);

    B10:
        UnresolvedCall();
    }

    private void OnFishModuleMaintenanceAPI(APICore<EmptyRequest, ModuleMaintenanceResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnReadyOutGame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        _ = LiveTransitioner.Exists;
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B11;
        LiveTransitioner.Finish(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserAccountManager.SendParam(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        TailCall(CP.DelayCall.Reserve);

    B11:
        UnresolvedCall();
    }

    private void OnStartedOutGame()
    {
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
    }

    private void OnUpdateUserMusic()
    {
        if (x0 == 0) goto B2;
        MusicViewDataCache.CreateCacheAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public void PlayAreaBGM(int areaId, MasterAreaPlaylist playlist)
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B7;

    B2:
        SpecialSeasonUtility.ExistsSpecialSeasonArea(/* … */);
        if (w0 == 0) goto B22;

    B3:
        if (w8 == 0) goto B12;
        SpecialSeasonUtility.GetSpecialSeasonArea(/* … */);
        if (x0 != 0) goto B26;
        goto B19;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        SpecialSeasonUtility.ExistsSpecialSeasonArea(/* … */);
        if (w0 != 0) goto B3;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AreaUtility.GetAreaBgmInfo(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B30;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetAreaBGMName(/* … */);
        goto B33;

    B12:
        UnresolvedCall();
        SpecialSeasonUtility.GetSpecialSeasonArea(/* … */);
        if (x0 == 0) goto B19;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetAreaBGMName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        goto B34;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetAreaBGMName(/* … */);

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B34:
        OutGameBGMController.LoadAndPlay(/* … */);

    B19:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    public void PlayBgm(OutGameController.OutGameBgmType type)
    {
        // Generated implementations: 2, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B148;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B148:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        SoundManager.GetCurrentBGMName(/* … */);
        // cmp w22, #5
        if (ArmCondition.GT) goto B133;
        // cmp w22, #2
        if (ArmCondition.GT) goto B97;
        if (w22 == 0) goto B11;
        // cmp w22, #1
        if (ArmCondition.EQ) goto B25;
        // cmp w22, #2
        if (ArmCondition.NE) goto B120;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B133:
        // cmp w22, #8
        if (ArmCondition.GT) goto B104;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B144;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B29;
        // cmp w22, #8
        if (ArmCondition.NE) goto B120;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B97:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B33;
        // cmp w22, #5
        if (ArmCondition.NE) goto B120;
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B104:
        // cmp w22, #9
        if (ArmCondition.EQ) goto B21;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B37;
        // cmp w22, #0xb
        if (ArmCondition.NE) goto B120;
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B86;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterAreaPlaylistByAreaId(/* … */);
        if (x8 == 0) goto B86;
        goto B85;

    B144:
        if (w8 != 0) goto B146;
        UnresolvedCall();

    B146:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;
        goto B57;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        AssetBundleNames.GetMenuBGMName(/* … */);
        if (x0 == 0) goto B86;

    B57:
        OutGameBGMController.LoadAndPlay(/* … */);
        UnresolvedCall();

    B58:
        if (x20 == 0) goto B86;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B118;
        UnresolvedCall();

    B118:
        if (x0 == 0) goto B86;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B65;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B74;

    B65:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B69;
        if (w8 == 0) goto B70;
        if (x21 != 0) goto B74;
        goto B71;

    B69:
        return;

    B120:
        if (w8 != 0) goto B122;
        UnresolvedCall();

    B122:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B86;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;
        if (x22 == 0) goto B86;
        if (x8 == 0) goto B86;

    B85:
        OutGameController.PlayAreaBGM(/* … */);
        goto B58;

    B70:
        UnresolvedCall();
        if (x21 != 0) goto B74;

    B71:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B74:
        TailCall(CP.SystemUtility.DelayCall);

    B86:
        UnresolvedCall();
    }

    private void PlayBgmBeforeLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w8, #0xbbc
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.OutGameController.PlayBgm);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void PlayMenuBGM(string bundleName, string bgmName)
    {
        if (x0 == 0) goto B2;
        OutGameBGMController.LoadAndPlay(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void ProcessAfterDownload()
    {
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
        if (x0 == 0) goto B17;
        FontAssetManager.SetupOnDemandFontAsset(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.LoadAssetBundle(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        SoundManager.LoadSoundBundle(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);
        TailCall(Sekai.OutGameController.CreateScreen);

    B17:
        UnresolvedCall();
    }

    public void SetupBeatSync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.GetCurrentBGMName(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.StartBPMHandling);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void StackForMusicScoreMakerCreate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        OutGameController.StackForMusicScoreMakerTop(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushScreenStack);

    B4:
        UnresolvedCall();
        OutGameController.StackForMusicScoreMakerTop(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void StackForMusicScoreMakerCreated()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        OutGameController.StackForMusicScoreMakerTop(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushScreenStack);

    B4:
        UnresolvedCall();
        OutGameController.StackForMusicScoreMakerTop(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void StackForMusicScoreMakerTop()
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
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.PushScreenStack);

    B9:
        UnresolvedCall();
    }

    protected override void Start()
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
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B52;
        if (x8 != 0) goto B5;
        ApplicationLocalSettings.SetupSystemVolume(/* … */);
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        SoundManager.SetupVolume(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<OutGameBgmPlayer>(/* … */);
        if (x21 == 0) goto B52;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<OutGameBackgroundPlayer>(/* … */);
        if (x21 == 0) goto B52;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x8 == 0) goto B52;
        // cmp w8, #0xbbc
        if (ArmCondition.NE) goto B71;
        OutGameController.PlayBgm(/* … */);

    B71:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.CreateEmptyBaseCamera(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.FadeIn(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.ShowLoadingScreen(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x9 == 0) goto B52;
        // cmp w10, #1
        if (ArmCondition.NE) goto B58;
        if (x0 == 0) goto B52;
        goto B60;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if (x9 == 0) goto B52;

    B35:
        // cmp w8, #0x34
        if (ArmCondition.LE) goto B41;
        // cmp w8, #0x4b
        if (ArmCondition.EQ) goto B46;
        // cmp w8, #0xfb
        if (ArmCondition.EQ) goto B49;
        // cmp w8, #0x7a
        if (ArmCondition.EQ) goto B43;

    B39:
        if (x0 == 0) goto B52;

    B60:
        ScreenLayerLoading.SetupLoading(/* … */);
        goto B24;

    B41:
        // cmp w8, #0x1c
        if (ArmCondition.EQ) goto B46;
        // cmp w8, #0x34
        if (ArmCondition.NE) goto B39;

    B43:
        if (x0 == 0) goto B52;
        ScreenLayerLoading.SetupLoading(/* … */);
        if (x0 != 0) goto B61;
        goto B52;

    B46:
        if (x0 == 0) goto B52;
        ScreenLayerLoading.SetupLoading(/* … */);
        if (x0 == 0) goto B52;
        ScreenLayerLoading.SetupLiveBackground(/* … */);
        goto B24;

    B49:
        if (x0 == 0) goto B52;
        ScreenLayerLoading.SetupLoading(/* … */);
        if (x0 == 0) goto B52;

    B61:
        ScreenLayerLoading.SetMultiLiveResultText(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B52;
        UnresolvedCall();
        _ = TutorialManager.IsTutorial;
        if (w0 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        // cmp w8, #2
        if (ArmCondition.NE) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B52;
        ScreenLayerLoading.ShowBlack(/* … */);

    B33:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        OutGameController.ExecuteSystemAPI(/* … */);
        if (x0 == 0) goto B52;
        MusicViewDataCache.CreateCacheAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B52:
        UnresolvedCall();
    }

    private void SuperVirtualLiveComeBackForceComplete()
    {
        TailCall(Sekai.SuperVirtualLive.ConnectionStorageCache.Delete);
    }

    private UniTask<bool> SuperVirtualLiveComeBackProcess()
    {
        // Async MoveNext: 5376 bytes, 294 blocks, 110 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x3
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.OutGameController.<>c__DisplayClass49_0..ctor x1
        // Async call: Sekai.OutGameController.<>c__DisplayClass49_1..ctor x1
        // Async call: Sekai.ReconnectSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.SuperVirtualLive.ConnectionStorageCache.Delete x2
        // Async call: Sekai.SuperVirtualLive.ConnectionStorageCache.LoadFromStorage x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: Sekai.TimeUtility.TimestampToMinute x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer..ctor x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer.Destroy x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer.Disconnect x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer.StartComeback x1
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: Sekai.VirtualLiveUtility.CheckFinishedPaidVirtualLiveReward x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Generated implementations: 8, 5864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateAllClientMeta()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetBundleManager.GetClientBundleNameList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.AssetBundleMetaManager.StartUpdateAllClientMeta);

    B5:
        UnresolvedCall();
    }

    private void VirtualLiveComeBackForceComplete()
    {
        TailCall(Sekai.Multiplay.VirtualLiveStorageCache.Delete);
    }

    public string get_AreaBgmName()
    {
        return Result();
    }

    public OutGameBGMController get_BGMController()
    {
        return Result();
    }

    public static OutGameBootData get_BootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static OutGameController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ApplicationLocalSettings get_LocalSettings()
    {
        return Result();
    }

    public MusicViewDataCache get_MusicViewData()
    {
        return Result();
    }

    public Action get_OnReadyOutGameEvent()
    {
        return Result();
    }

    public Action get_OnStartedOutGameEvent()
    {
        return Result();
    }

    public string get_lastBgmBundleName()
    {
        return Result();
    }

    public void set_AreaBgmName(string value)
    {
        TailCall(Unresolved);
    }

    public static void set_BootData(OutGameBootData value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public void set_LocalSettings(ApplicationLocalSettings value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReadyOutGameEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStartedOutGameEvent(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_lastBgmBundleName(string value)
    {
        TailCall(Unresolved);
    }

}
