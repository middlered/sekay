// Sekai.ScreenLayerStorySelect
namespace Sekai;

class ScreenLayerStorySelect
{
    public ScreenLayerStorySelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerStorySelectBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        TailCall(Unresolved);
    }

    protected override bool CheckNextStory(StorySelectCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerStorySelectBase.CheckNextStory(/* … */);
        if (w0 == 0) goto B30;
        if (x19 == 0) goto B31;
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        ScenarioUtility.GetEpisodeInfo(/* … */);
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B14;
        // cmp w12, w11
        if (ArmCondition.HS) goto B16;

    B14:
        if (x10 != 0) goto B17;
        goto B18;

    B16:
        // cmp x10, x9
        if (x10 == 0) goto B18;

    B17:
        // cmp w13, w12
        if (ArmCondition.HS) goto B20;

    B18:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B19:
        goto B24;

    B20:
        // cmp x11, x9
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B21:
        if (x20 == 0) goto B31;
        ReleaseConditionUtility.IsClear(/* … */);
        if (w0 == 0) goto B24;
        ReleaseConditionUtility.IsClear(/* … */);

    B24:
        if (x22 == 0) goto B31;
        if (w8 == 0) goto B28;
        if (x20 == 0) goto B31;
        // cmp w9, w8
        goto B29;

    B28:

    B29:
        // cmp w21, #0

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

    protected override void CreateStoryListData()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        TailCall(Unresolved);

    B3:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    protected override void LoadBgAfterScenario()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B11;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B11:
        CallIndirect(x9);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetStoryBackgroundName(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B10:
        UnresolvedCall();
    }

    private void OnBackUIScreenOverride(bool isWaitExitAnimation)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        if (x20 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        _ = MasterUnitStoryEpisodeGroup.UnitEpisodeCategoryType;
        if (x0 == 0) goto B13;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        ScreenLayerStorySelect.SetupUnitStory(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B13:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerStorySelectBase.OnExitStart);
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 320 bytes total.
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
        ScreenLayerStorySelectBase.OnInitComponent(/* … */);
        if (x0 == 0) goto B26;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        AssetBundleNames.GetStoryTitleImageName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B26;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B26;
        AssetBundleNames.GetUnitStoryScreenImageName(/* … */);
        if (x20 == 0) goto B26;
        UI.UITextureLoader.Load(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B26;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetStoryBackgroundName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B26;
        ScreenManager.ShowBackground(/* … */);

    B33:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetUnitStoryBGMAssetBundleName(/* … */);
        AssetBundleNames.GetUnitStoryBGMName(/* … */);
        if (x20 == 0) goto B26;
        TailCall(Sekai.OutGameController.PlayMenuBGM);

    B26:
        UnresolvedCall();
    }

    private void OnLoadTitleImage(AssetManager.BundleElement element)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnLoadedBG(CrossFader.FinishedStatus finishedStatus)
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    protected override void OnPlay()
    {
        ScreenLayerStorySelectBase.OnPlay(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();

    B12:
        ScreenLayer.ScreenWillExitDone(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    protected override void PostProcessScenario()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetupUnitStory()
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
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<BookMarkService>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B15;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        UnresolvedCall();
        CallConstructor<StorySelectableUnitStory>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B15;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetStoryBackgroundName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B15:
        UnresolvedCall();
    }

    protected override void ShowPlayConfirmDialog(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        // Async MoveNext: 2192 bytes, 151 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.AssetBundleNames.GetUnitStoryScenarioBundleName x1
        // Async call: Sekai.AssetBundleNames.GetUnitStoryVoiceBundleName x1
        // Async call: Sekai.BookMarkService.PostBookMarkLinkClickLogAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterUnitStoryEpisode x1
        // Async call: Sekai.ScreenLayerStorySelectBase.PlayScenario x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Async call: Sekai.StorySelectCell.ViewData..ctor x1
        // Async call: Sekai.UserDataManager.GetUnitEpisodeStatus x1
        // Generated implementations: 2, 2204 bytes total.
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

    public void UpdateUnitStoryAndSekaiEpisodeCategoryList(UnitEpisodeCategoryType type, MasterUnitStoryChapter masterUnitStoryChapter, bool showsSekaiEffect)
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
        // cmp w8, w21
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x22 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<BookMarkService>(/* … */);
        UnresolvedCall();
        MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B16;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StorySelectableUnitStory>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetStoryBackgroundName(/* … */);
        if (x23 == 0) goto B16;
        ScreenManager.ShowBackground(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

}
