// Sekai.ScreenLayerEventStorySelect
namespace Sekai;

class ScreenLayerEventStorySelect
{
    public ScreenLayerEventStorySelect()
    {
        TailCall(Sekai.ScreenLayerStorySelectBase..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.ScreenLayerStorySelectBase.Awake);
    }

    protected override bool CheckNextStory(StorySelectCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerStorySelectBase.CheckNextStory(/* … */);
        if (w0 == 0) goto B10;
        if (x20 == 0) goto B23;
        if (x21 == 0) goto B23;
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
        CallIndirect(x8);
        ScenarioUtility.GetEpisodeInfo(/* … */);
        if (w8 == 0) goto B14;
        return Result();

    B14:
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B23;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        TailCall(Sekai.ReleaseConditionUtility.IsClear);

    B23:
        UnresolvedCall();
    }

    protected override void CreateStoryList()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B18;
        UI.ListView.SetContentPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B18;
        SideStoryListView.CreateStoryList(/* … */);

    B26:
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B18;
        PairStoryListView.CreateStoryList(/* … */);

    B24:
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ChapterStoryListView.CreateStoryList);

    B21:
        UnresolvedCall();
        CallConstructor<GetSuiteUserAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected override UniTask<bool> ExecuteEpisodeAPI(StorySelectCell cell)
    {
        // Async MoveNext: 1724 bytes, 104 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserStoryAPI..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1856 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int GetDisplayableStoryTypeCount()
    {
        // cmp w8, #0
        return Result();
    }

    private ScreenLayerEventStorySelect.EventListType GetEventListType()
    {
        if (x0 == 0) goto B4;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B3;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public ScreenLayerEventStorySelect.Mode GetScreenMode()
    {
        return Result();
    }

    private UniTask GoToVirtualLiveScene(MasterVirtualLive virtualLiveMaster)
    {
        // Async MoveNext: 1196 bytes, 73 blocks, 29 conditional branches.
        // Async call: Sekai.ScreenLayerEventStorySelect.SetVirtualLiveReturnMenuData x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.VirtualLive.ArchiveVirtualLiveRunner..ctor x1
        // Async call: Sekai.VirtualLive.ArchiveVirtualLiveRunner.Setup x1
        // Async call: Sekai.VirtualLive.ArchiveVirtualLiveRunner.TransitionToSoloLive x1
        // Generated implementations: 2, 1208 bytes total.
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

    private Texture LoadBannerTexture(MasterVirtualLive masterVirtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    protected override void LoadBgAfterScenario()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowBackgroundSync);

    B8:
        UnresolvedCall();
    }

    private void LoadEventStoryBackground()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowBackgroundSync);

    B8:
        UnresolvedCall();
    }

    private void LoadScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x20 == 0) goto B10;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        ScreenLayerEventStorySelect.LoadEventStoryBackground(/* … */);
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 1084 bytes, 56 blocks, 18 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.MasterDataManager.GetMasterEvent x1
        // Async call: Sekai.ReleaseConditionUtility.NeedsUpdateUserDateReleaseConditions x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.Service.StoryDataService..ctor x1
        // Async call: Sekai.Service.StoryDataService.GetReleaseConditionsAndEpisodeStatusAsync x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: Sekai.UserDataManager.UpdateEvenEpisodeStatus x1
        // Async call: Sekai.UserDataManager.UpdateReleaseConditions x1
        // Generated implementations: 2, 1096 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickBookMarkList()
    {
        // Generated implementations: 2, 756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.BookMarkService.ExecuteGetBookMark);

    B4:
        UnresolvedCall();
    }

    private void OnClickRelatedMusicInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetEventRelatedMusics(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B11;
        UI.Dialog.MusicDetailInformationDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UI.Dialog.MusicDetailInformationDialog.add_PlayFreeLive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.UI.Dialog.MusicDetailInformationDialog.add_PlayMusicVideo);

    B10:
        TailCall(Sekai.ScreenLayerEventStorySelect.ShowRelatedMusicsSelectionDialog);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void OnClickVirtualLive()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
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

    B43:
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        if (x20 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B42;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B42;
        Common1ButtonDialog.SetMessageBodyText(/* … */);

    B15:
        return;

    B47:
        if (x20 == 0) goto B42;
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B28;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B32;

    B28:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B29:
        if (x8 == 0) goto B42;
        if (w9 == 0) goto B50;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B39;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B42;
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.SetWaitAnimation);

    B50:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B32;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B42:
        UnresolvedCall();
    }

    public void OnClickVirtualLiveInfo()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ArchiveVirtualLiveInfoDialog.Setup);

    B8:
        UnresolvedCall();
    }

    protected override void OnCreateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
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

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        TailCall(Sekai.ScreenLayerEventStorySelect.LoadScreen);

    B8:
        return;

    B9:
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x64
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x6c
        if (ArmCondition.EQ) goto B12;
        if (w8 == 0) goto B32;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x6c
        if (ArmCondition.EQ) goto B21;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B21:
        if (w8 != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x62
        if (ArmCondition.NE) goto B26;
        return;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        TailCall(Sekai.UserDataManager.SetMusicVideoWatchedDataFromMemorial);

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B29:
        if (x19 == 0) goto B35;
        ScreenLayerArchiveEventSelect.ResetFilteringParameters(/* … */);
        if (w8 != 0) goto B23;
        goto B22;

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        AssetManager.Dispose(/* … */);
        if (w8 != 0) goto B14;
        goto B13;

    B35:
        UnresolvedCall();
    }

    protected override void OnFinishScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        ScreenLayerEventStorySelect.LoadEventStoryBackground(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterEventStory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        UserDataManager.GetUserEventArchiveCompleteReadRewardByEventStoryId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterConfigToBoolean(/* … */);
        if (w0 == 0) goto B11;
        if (x21 == 0) goto B11;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Sekai.AllReadRewardInfoView.Setup);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B17;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B17:
        CP.SystemUtility.DelayCall(/* … */);

    B18:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.VirtualLiveUtility.ShowLatestLiveRewardDialog);

    B19:
        UnresolvedCall();
    }

    private void OnFinishedSideStory()
    {
        CallIndirect(x9);
        ScreenLayerEventStorySelect.LoadEventStoryBackground(/* … */);
        TailCall(Sekai.HeaderUtility.ShowHeader);
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B127;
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

    B127:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B16;
        EventUtility.ConvertEventSoundBundleName(/* … */);
        if (x8 == 0) goto B17;
        EventUtility.ConvertEventSoundName(/* … */);
        if (x20 == 0) goto B18;
        OutGameController.PlayMenuBGM(/* … */);
        UnresolvedCall();
        CallConstructor<StorySelectableEventStory>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B19;
        SideStoryListView.Setup(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        ChapterStoryListView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B157;
        PairStoryListView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B158;
        UnresolvedCall();
        if (x8 == 0) goto B37;

    B11:
        // cmp w12, w10
        if (ArmCondition.HS) goto B14;
        // cmp w12, w10
        if (ArmCondition.LO) goto B15;

    B13:
        // cmp x10, x9
        goto B140;

    B14:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B13;

    B15:
        goto B140;

    B16:
        UnresolvedCall();
        goto B125;

    B17:
        UnresolvedCall();
        goto B125;

    B18:
        UnresolvedCall();
        goto B125;

    B19:
        UnresolvedCall();
        goto B125;

    B20:
        UnresolvedCall();
        goto B125;

    B21:
        UnresolvedCall();
        goto B125;

    B157:
        UnresolvedCall();
        goto B125;

    B158:
        UnresolvedCall();
        goto B125;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B126;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StorySelectableEventStory>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B123;
        SideStoryListView.Setup(/* … */);
        if (x8 != 0) goto B11;

    B37:

    B140:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B123;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B123;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B123;
        ScreenLayerHeader.set_EnableButton(/* … */);
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B123;
        if (x0 == 0) goto B123;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B123;
        UnresolvedCall();
        CallConstructor<BookMarkService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<BookMarkService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x8 == 0) goto B123;
        EventUtility.ConvertEventSoundBundleName(/* … */);
        if (x8 == 0) goto B123;
        EventUtility.ConvertEventSoundName(/* … */);
        if (x21 == 0) goto B123;
        OutGameController.PlayMenuBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B123;
        if (w8 != 0) goto B142;
        UnresolvedCall();

    B142:
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        if (x21 == 0) goto B123;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B123;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B123;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B123;
        if ((w8 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B71;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B123;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        ScreenLayerEventStorySelect.SetupVirtualLiveBanner(/* … */);
        goto B145;

    B71:
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);

    B145:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicVideoWatchedDataFromMemorial>(/* … */);
        if (x22 == 0) goto B123;
        UserDataManager.SetMusicVideoWatchedDataFromMemorial(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B123;
        UserDataManager.GetUserEventArchiveCompleteReadRewardByEventStoryId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B123;
        MasterDataManager.GetMasterConfigToBoolean(/* … */);
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B80;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B81;

    B80:

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B85;
        goto B86;

    B134:
        if ((w9 & (1UL << 0)) != 0) goto B86;

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B146;
        UnresolvedCall();

    B146:
        UnresolvedCall();
        // cmp x20, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B90;
        // cmp w27, w23
        goto B148;

    B90:

    B148:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B123;
        AllReadRewardInfoView.Setup(/* … */);
        ScreenLayerStorySelectBase.OnInitComponent(/* … */);
        if (x8 == 0) goto B123;
        // cmp w8, #1
        if (ArmCondition.NE) goto B154;
        StoryViewUtility.HasSideStory(/* … */);
        StoryViewUtility.HasPairStory(/* … */);
        // cmp w0, #0
        // cmp w8, #1
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B123;
        UnresolvedCall();
        if (x8 == 0) goto B123;
        if (x8 == 0) goto B123;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B173;
        if (x0 == 0) goto B123;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        if (x8 == 0) goto B123;
        if (x8 == 0) goto B123;
        // cmp w9, #2
        if (ArmCondition.LS) goto B173;
        if (x0 == 0) goto B123;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        if (x0 == 0) goto B123;
        UI.UIPartsTabGroup.Setup(/* … */);
        if (x20 == 0) goto B123;
        _ = UnityEngine.RectTransform.offsetMax;
        // cmp w8, #0
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        ScreenLayerEventStorySelect.SetViewType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B123;
        StorySelectableEventStory.GetAssetBundles(/* … */);
        if (w8 != 0) goto B98;
        EventUtility.GetEventIconAssetPath(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B123;
        UnresolvedCall();

    B98:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B123;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B110;
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B123;
        ScreenManager.ShowLoadingScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B123;
        ScreenLayerLoading.SetupFileListDownload(/* … */);
        ScreenLayerLoading.StartDownload(/* … */);
        EventUtility.IsVisibleEventRelatedMusicInfo(/* … */);
        if (w8 == 0) goto B111;

    B105:
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B123;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B123;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        goto B154;

    B110:
        ScreenLayerEventStorySelect.LoadScreen(/* … */);
        EventUtility.IsVisibleEventRelatedMusicInfo(/* … */);
        if (w8 != 0) goto B105;

    B111:
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B123;
        UnityEngine.GameObject.SetActive(/* … */);

    B154:
        return;

    B123:
        UnresolvedCall();

    B173:
        UnresolvedCall();

    B124:
        UnresolvedCall();
        UnresolvedCall();

    B125:
        UnresolvedCall();

    B126:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B7;
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void OnPlayBookMarkFromList(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService selectedBookMarkService)
    {
        if (x2 == 0) goto B4;
        // cmp w8, #6
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.ScreenLayerEventStorySelect.ShowPairStoryPlayConfirmDialog);

    B3:
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x6c
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        CallConstructor<ScreenLayerArchiveEventSelect.BootData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B12;
        if (x20 != 0) goto B13;
        goto B20;

    B12:
        if (x20 == 0) goto B20;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B20:
        UnresolvedCall();
    }

    private void PushFreeLiveMusicSelectScreen(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        UnresolvedCall();
    }

    private void PushMusicVideoConfirmScreen(int musicId, int vocalId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        ScreenLayerEventStorySelect.SetVirtualLiveReturnMenuData(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerEventStorySelect.SetVirtualLiveReturnMenuData(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        UnresolvedCall();
        CallConstructor<MusicItemData>(/* … */);
        if (x22 == 0) goto B14;
        MusicItemData.ChangeMusicVocal(/* … */);
        MusicItemData.UpdateVocalName(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void RefreshStoryList()
    {
        ScreenLayerStorySelectBase.RefreshStoryList(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp w9, #1
        ChapterStoryListView.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B11;
        PairStoryListView.CreateStoryList(/* … */);

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B12;
        ScreenLayerEventStorySelect.SetupVirtualLiveBanner(/* … */);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B11;
        EventUtility.ConvertEventSoundBundleName(/* … */);
        if (x8 == 0) goto B11;
        EventUtility.ConvertEventSoundName(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.OutGameController.PlayMenuBGM);

    B11:
        UnresolvedCall();
    }

    private void SetActiveEventStoryListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        ChapterStoryListView.Hide(/* … */);
        if (x0 == 0) goto B14;
        SideStoryListView.Hide(/* … */);
        if (x0 == 0) goto B14;
        PairStoryListView.Hide(/* … */);
        if (x0 == 0) goto B14;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B9;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B9:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.ChapterStoryListView.Show);

    B14:
        UnresolvedCall();
    }

    private void SetViewType(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        SideStoryListView.Hide(/* … */);
        if (x0 == 0) goto B23;
        ChapterStoryListView.Hide(/* … */);
        if (x0 == 0) goto B23;
        PairStoryListView.Hide(/* … */);
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B29;
        if (w20 != 0) goto B11;
        TailCall(Sekai.ScreenLayerEventStorySelect.SetActiveEventStoryListView);

    B29:
        if (x0 == 0) goto B23;
        TailCall(Sekai.PairStoryListView.Show);

    B9:
        if (x0 == 0) goto B23;
        TailCall(Sekai.SideStoryListView.Show);

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private void SetVirtualLiveReturnMenuData()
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B84;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x62
        if (ArmCondition.EQ) goto B82;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B84;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x6b
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B84;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x53
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B84;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B84;
        CallIndirect(x9);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B30;
        if (x20 == 0) goto B33;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B83;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;

    B22:
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B26;
        // cmp w12, w11
        if (ArmCondition.LO) goto B26;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B85;

    B26:

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B30:
        // cmp w21, #0x6b
        if (ArmCondition.EQ) goto B79;
        if (x20 == 0) goto B34;
        goto B79;

    B33:
        // cmp w21, #0x6b
        if (ArmCondition.EQ) goto B74;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B84;
        if (x20 == 0) goto B84;
        _ = CP.LimitedStack<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #2
        if (ArmCondition.NE) goto B48;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        // cmp w8, #2
        if (ArmCondition.NE) goto B48;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        // cmp w8, #0x6b
        if (ArmCondition.NE) goto B48;
        goto B79;

    B48:
        _ = CP.LimitedStack<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #2
        if (ArmCondition.NE) goto B59;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        // cmp w8, #2
        if (ArmCondition.NE) goto B59;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        // cmp w8, #0x53
        if (ArmCondition.NE) goto B59;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        goto B79;

    B59:
        goto B79;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B66;
        goto B67;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        // cmp x24, x22
        if (ArmCondition.NE) goto B73;
        // cmp w25, w8
        if (ArmCondition.EQ) goto B82;

    B73:
        // cmp w21, #0x6b
        if (ArmCondition.NE) goto B78;

    B74:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        goto B79;

    B78:

    B79:
        UnresolvedCall();
        CallConstructor<VirtualLiveReturnMenuData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        UnresolvedCall();

    B82:
        return;

    B83:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B22;

    B84:
        UnresolvedCall();

    B85:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B27;
    }

    private void SetupVirtualLiveBanner(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B35;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        ScreenLayerEventStorySelect.LoadBannerTexture(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B35;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        ScreenLayerEventStorySelect.LoadBannerTexture(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B35;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        goto B43;

    B42:

    B43:
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B35;

    B33:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B34:
        if (x0 != 0) goto B33;

    B35:
        UnresolvedCall();
    }

    private void ShowPairStoryPlayConfirmDialog(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        // Async MoveNext: 2068 bytes, 131 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AssetBundleNames.GetEventStoryEpisodeImageName x1
        // Async call: Sekai.AssetBundleNames.GetEventStoryScenarioName x1
        // Async call: Sekai.AssetBundleNames.GetUnitStoryVoiceBundleName x1
        // Async call: Sekai.BookMarkService.PostBookMarkLinkClickLogAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStory x1
        // Async call: Sekai.MasterDataManager.GetMasterPairStoryEpisode x1
        // Async call: Sekai.ScreenLayerStorySelectBase.PlayScenario x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Async call: Sekai.StorySelectCell.ViewData..ctor x1
        // Async call: Sekai.UserDataManager.GetUserPairEpisodeStatus x1
        // Generated implementations: 2, 2080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void ShowPlayConfirmDialog(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        // Async MoveNext: 2136 bytes, 140 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AssetBundleNames.GetEventStoryEpisodeImageName x1
        // Async call: Sekai.AssetBundleNames.GetEventStoryScenarioName x1
        // Async call: Sekai.AssetBundleNames.GetUnitStoryVoiceBundleName x1
        // Async call: Sekai.BookMarkService.PostBookMarkLinkClickLogAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStory x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStoryEpisode x1
        // Async call: Sekai.ScreenLayerStorySelectBase.PlayScenario x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Async call: Sekai.StorySelectCell.ViewData..ctor x1
        // Async call: Sekai.UserDataManager.GetUserEventEpisodeStatus x1
        // Generated implementations: 2, 2148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ShowRelatedMusicsSelectionDialog()
    {
        // Generated implementations: 1, 444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetEventRelatedMusics(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        UI.Dialog.SelectEventRelatedMusicDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.UI.Dialog.SelectEventRelatedMusicDialog.add_SelectMusic);

    B7:
        UnresolvedCall();
    }

    private void ShowsAllReadRewardInfoDialog()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void StoryEndLogCallBack(UserStoryLogSetting setting, StoryType storyType, int episodeId)
    {
        // cmp w8, #1
        TailCall(Sekai.ScreenLayerStorySelectBase.StoryEndLogCallBack);
    }

    public override bool get_ForceOpenEpisode()
    {
        // cmp w8, #1
        return Result();
    }

}
