// Sekai.ScreenLayerStorySelectBase
namespace Sekai;

class ScreenLayerStorySelectBase
{
    public ScreenLayerStorySelectBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        TailCall(Unresolved);
    }

    protected virtual bool CheckNextStory(StorySelectCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x20 == 0) goto B11;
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
        ScenarioUtility.GetEpisodeInfo(/* … */);
        // cmp x0, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    protected virtual void CreateStoryList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
        UnresolvedCall();
    }

    protected virtual void CreateStoryListData()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected virtual UniTask<bool> ExecuteEpisodeAPI(StorySelectCell cell)
    {
        // Async MoveNext: 1704 bytes, 101 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserStoryAPI..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2008 bytes total.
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

    protected virtual void FadeInScreen(bool isAnimation = true)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B16:
        if (x0 == 0) goto B12;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    protected virtual void FadeOutScreen(bool isAnimation = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B14:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B10:
        UnresolvedCall();
    }

    protected virtual void LoadBgAfterScenario()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetStoryBackgroundName(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B10:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected virtual void OnClickCell(StorySelectCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B55;
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B11;
        goto B55;

    B10:
        CallIndirect(x8);
        if (x22 == 0) goto B55;

    B11:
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
        ReleaseConditionUtility.IsClear(/* … */);
        if (x0 == 0) goto B55;
        _ = StorySelectCell.ViewData.StoryExtension.IsMultipleConditions;
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B55;
        _ = StorySelectCell.ViewData.StoryExtension.MasterReleaseConditionData;
        ReleaseConditionUtility.IsClear(/* … */);

    B21:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (w23 != 0) goto B25;
        CallIndirect(x9);
        if (w0 != 0) goto B42;
        goto B50;

    B25:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B41;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B41;

    B40:
        if (w21 == 0) goto B53;

    B41:
        CallIndirect(x9);
        if (w0 == 0) goto B50;

    B42:
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        // cmp w8, #2
        if (ArmCondition.HI) goto B52;
        CallIndirect(x9);

    B52:
        return;

    B53:
        CallIndirect(x9);
        if (w0 != 0) goto B42;
        goto B50;

    B55:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int index)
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

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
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
        ScreenManager.ShowBackground(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    protected virtual IEnumerator OnExitStartScenarioCore()
    {
        // Generated implementations: 6, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    protected virtual void OnFinishAllScenario()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x20 == 0) goto B13;
        ScreenLayerHeader.ShowScreen(/* … */);

    B12:
        CallIndirect(x9);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    protected virtual void OnFinishScenario()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected void OnFinishedRewardDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = TutorialManager.IsTutorial;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B9:
        UnresolvedCall();
    }

    protected virtual void OnFinishingScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        ScreenManager.FadeInLayer(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    protected virtual void OnInstantiateCell(ListViewItem item)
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

    protected virtual void OnPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenLayerHeader.HideScreen);

    B7:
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

    protected virtual void OnStartScenario()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    protected void PlayScenario(StorySelectCell.ViewData data, bool isPlayVoice, bool isConsecutive, int bookmarkSeaquenceId = 0)
    {
        // Async MoveNext: 1116 bytes, 45 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ConsecutiveScenarioPlayer..ctor x1
        // Async call: Sekai.ConsecutiveScenarioPlayer.Play x1
        // Async call: System.Action..ctor x6
        // Generated implementations: 2, 1128 bytes total.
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

    protected virtual void PostProcessScenario()
    {
        return;
    }

    protected virtual void RefreshStoryList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    private StoryType SelectTypeToStoryType(ScreenLayerStorySelect.StorySelectType storySelectType)
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B3;
        return Result();

    B3:
        return Result();
    }

    protected virtual void ShowPlayConfirmDialog(StorySelectCell.ViewData viewData)
    {
        // Async MoveNext: 1444 bytes, 87 blocks, 30 conditional branches.
        // Async call: Sekai.ScreenLayerStorySelectBase.PlayScenario x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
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

    protected virtual void ShowPlayConfirmDialog(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        // Async MoveNext: 16 bytes, 1 blocks, 0 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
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

    public virtual bool get_ForceOpenEpisode()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
