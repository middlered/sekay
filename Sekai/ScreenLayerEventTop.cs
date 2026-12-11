// Sekai.ScreenLayerEventTop
namespace Sekai;

class ScreenLayerEventTop
{
    public ScreenLayerEventTop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeEventBackGround(Nullable<int> chapterNo)
    {
        // Generated implementations: 2, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        EventUtility.GetEventBackgroundName(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ShowBackground(/* … */);
        if (x0 == 0) goto B18;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B18;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UI.UITextureLoader.LoadSync(/* … */);
        return;

    B15:
        if (x0 == 0) goto B18;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 1668 bytes, 87 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.EventUtility.GetMasterEventStandbyScreenDisplayInSession x1
        // Async call: Sekai.MasterEvent.IsWorldBloomEvent x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x2
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.EventRankingDataService..ctor x1
        // Async call: Sekai.Service.EventRankingDataService.Connect x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: Sekai.WorldBloomChapterUtility.GetGameCharacterId x1
        // Async call: Sekai.WorldBloomChapterUtility.GetOpenMasterWorldBloom x1
        // Async call: System.Action..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 3, 1768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnChangeWorldBloomChapterNo(int chapterNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        ScreenLayerEventTop.ChangeEventBackGround(/* … */);

    B7:
        WorldBloomChapterUtility.GetGameCharacterId(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B11:
        if (x0 == 0) goto B13;
        ScreenLayerHeader.InitializeExtension(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickBonusMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickEventStory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<ScreenLayerEventStorySelect.BootData>(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        UnresolvedCall();
    }

    private void OnClickExchange()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B9;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void OnClickInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.EventUtility.ShowTutorialSlide);
    }

    private void OnClickLive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnClickPairHonorReward()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B12;
        WorldBloomPairHonorRewardDialog.Setup(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnClickRanking()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void OnClickVLBanner()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 168 bytes total.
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
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B8;
        TailCall(Cysharp.Threading.Tasks.UniTask.Void);

    B7:
        return;

    B8:
        UnresolvedCall();
        TailCall(Cysharp.Threading.Tasks.UniTask.Void);

    B9:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        EventUtility.CheckNeedsToRevertMenuBgm(/* … */);
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.OutGameController.PlayBgm);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsWorldBloomEventTopGroup.Dispose);

    B5:
        UnresolvedCall();
    }

    private void OnFinishOpeningStory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B5;

    B4:

    B5:
        EventUtility.GetEventBackgroundName(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ShowBackground(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 2, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = AssetBundleManager.TotalDownloadFileSize;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B6:
        if (w8 == 0) goto B13;

    B7:
        TailCall(Sekai.UIUtility.ShowDownloadConfirmDialog);

    B8:
        return;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        goto B7;

    B14:
        UnresolvedCall();
    }

    protected void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        EventUtility.HasUnreadEpisode(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerEventTop.SetupBonusMissionButton);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishedRewardDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.EventUtility.ShowTutorialSlide);
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 156 bytes total.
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

    B2:
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetUserEvent(/* … */);
        UnresolvedCall();
        EventUtility.GetRequireAssetBundleNamesFrom(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ShowBackground(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B23;

    B22:
        TailCall(Sekai.ScreenLayerEventTop.ShowNotEventInSessionDialog);

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Cysharp.Threading.Tasks.UniTask.Void(/* … */);

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B18;
        WorldBloomPairUtility.IsPairEvent(/* … */);
        if (w0 == 0) goto B27;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        goto B28;

    B27:

    B28:
        if (x20 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        EventUtility.HasUnreadEpisode(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerEventTop.SetupBonusMissionButton);

    B18:
        UnresolvedCall();
    }

    private void OnInitializeExchangeHeader(HeaderExtensionBase extension, bool isWorldBloom, bool isFinalChapter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (w22 == 0) goto B8;
        if (w21 == 0) goto B10;

    B8:
        if (x8 == 0) goto B13;
        goto B12;

    B10:
        if (x8 == 0) goto B13;

    B12:
        TailCall(Sekai.EventItemHeaderExtension.Setup);

    B13:
        UnresolvedCall();
    }

    private void OnScenarioLayerExited()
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

    B2:
        if (x0 == 0) goto B31;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        if (x20 == 0) goto B31;
        ScreenManager.ShowBackground(/* … */);

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B31;
        EventUtility.ConvertEventSoundBundleName(/* … */);
        if (x8 == 0) goto B31;
        EventUtility.ConvertEventSoundName(/* … */);
        if (x20 == 0) goto B31;
        OutGameController.PlayMenuBGM(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B31;
        if (x20 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B23:
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B23;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(Sekai.EventUtility.ShowTutorialSlide);

    B31:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void OnWorldBloomSupportButton(int chapterNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerDeckEdit.BootData>(/* … */);
        if (x19 == 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void PlayScenario(EventStoryEpisode episode)
    {
        // Generated implementations: 1, 104 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        if (x8 == 0) goto B13;
        AssetBundleNames.GetEventStoryVoiceBundleName(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScenarioUtility.PlayScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = EventStoryEpisode.StoryType;
        System.Enum.ToString(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<PostUserStoryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void PostProcessDownload()
    {
        return;
    }

    private void SetupBonusMissionButton()
    {
        // Generated implementations: 4, 392 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterEventMissionsByEventId(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.GetMissionStatusMap(/* … */);
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B14;
        if (x20 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w9, w8
        if (ArmCondition.NE) goto B16;
        if (w8 == 0) goto B34;
        if (x1 != 0) goto B36;
        goto B19;

    B14:
        if (w8 != 0) goto B37;
        goto B23;

    B16:
        if (w8 != 0) goto B37;
        goto B23;

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B36;

    B19:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B37;

    B23:
        UnresolvedCall();

    B37:
        if (x1 == 0) goto B25;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B29;
        goto B32;

    B25:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;

    B29:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        TailCall(UnityEngine.GameObject.SetActive);

    B32:
        UnresolvedCall();
    }

    private void SetupNewStoryBadge()
    {
        EventUtility.HasUnreadEpisode(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetupNextStoryText(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B14;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        EventUtility.GetNextEpisodeTextFrom(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask SetupScreenAsync(CancellationToken ct)
    {
        // Async MoveNext: 3576 bytes, 252 blocks, 83 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleNames.GetEventLogoBundleName x1
        // Async call: Sekai.AssetBundleNames.GetEventScreenBundleName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x2
        // Async call: Sekai.EventBreakTimeController.Initialize x1
        // Async call: Sekai.EventUtility.ConvertEventSoundBundleName x1
        // Async call: Sekai.EventUtility.ConvertEventSoundName x1
        // Async call: Sekai.EventUtility.GetClosedAtText x1
        // Async call: Sekai.EventUtility.GetRankingStatusText x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStoryFromEventId x1
        // Async call: Sekai.MasterEvent.IsWorldBloomEvent x1
        // Async call: Sekai.OutGameController.PlayMenuBGM x1
        // Async call: Sekai.ScreenLayerEventTop.ChangeEventBackGround x2
        // Async call: Sekai.ScreenLayerEventTop.PlayScenario x1
        // Async call: Sekai.ScreenLayerEventTop.SetupNextStoryText x1
        // Async call: Sekai.ScreenLayerEventTop.ShowExtensionHeader x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UIPartsWorldBloomEventTopGroup.Hide x2
        // Async call: Sekai.UIUtility.GetHoldedAspectScaleSize x1
        // Async call: Sekai.UserDataManager.GetUserEventEpisodeStatus x1
        // Async call: Sekai.UserEventEpisodeStatus.get_Status x1
        // Async call: Sekai.UserEventRankingResponse.get_RankingStatus x1
        // Async call: Sekai.WorldBloomChapterUtility.GetOpenMasterWorldBloom x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.RectTransform.get_rect x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 3, 3620 bytes total.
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

    private UniTask SetupUIByWorldBloomAsync(int eventId, CancellationToken ct)
    {
        // Async MoveNext: 1180 bytes, 56 blocks, 21 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIPartsWorldBloomEventTopGroup.Hide x1
        // Async call: Sekai.UIPartsWorldBloomEventTopGroup.Setup x1
        // Async call: Sekai.UIPartsWorldBloomEventTopGroup.Show x1
        // Async call: Sekai.UIPartsWorldBloomEventTopGroupViewModel..ctor x1
        // Async call: Sekai.UserEventRankingResponse.get_RankingStatus x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1192 bytes total.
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

    private void ShowExtensionHeader()
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        MasterEvent.IsWorldBloomEvent(/* … */);
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        ScreenLayerHeader.UpdateExtensionHeader(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerHeader.InitializeExtension(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.EventItemHeaderExtension.Setup);

    B19:
        UnresolvedCall();
    }

    private Common1ButtonDialog ShowNotEventInSessionDialog()
    {
        // Generated implementations: 1, 144 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    protected virtual void StoryEndLogCallBack(UserStoryLogSetting setting, StoryType storyType, int episodeId)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Service.StoryDataService.SendLog(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
