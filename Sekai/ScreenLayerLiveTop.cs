// Sekai.ScreenLayerLiveTop
namespace Sekai;

class ScreenLayerLiveTop
{
    public ScreenLayerLiveTop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void GoToMusicScoreMakerTop()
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

    private void GoToRankLiveTopWithPenaltyCheck()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        RankMatchUtility.GetCurrentPenaltyType(/* … */);
        // cmp w0, #1
        if (ArmCondition.LE) goto B28;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B32;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B32;
        // cmp w0, #4
        if (ArmCondition.NE) goto B23;
        TailCall(Sekai.RankMatchUtility.ShowBannedPlayDialog);

    B28:
        if (w0 == 0) goto B33;
        // cmp w0, #1
        if (ArmCondition.NE) goto B23;
        RankMatchUtility.GetLiveTopDialogReportType(/* … */);
        RankMatchUtility.NeedToShowWarnPopup(/* … */);
        if (w0 == 0) goto B15;
        if (w19 == 0) goto B15;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x20 != 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B13:
        RankMatchUtility.ShowWarnPenaltyDialog(/* … */);
        TailCall(Sekai.RankMatchUtility.UpdateLiveTopDialogReportType);

    B32:
        RankMatchUtility.NeedToShowWarnPopup(/* … */);
        if (w0 == 0) goto B15;
        TailCall(Sekai.RankMatchUtility.ShowPlayLimitedByTimeDialog);

    B33:
        RankMatchUtility.ResetLocalCachePenaltyCount(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsDisplyedCellPhoneScreen(MenuScreenType menuScreenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private bool IsSlideAnimationScreen(MenuScreenType target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveTop.SetupLive2D(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnCheckShowTutorial()
    {
        // Generated implementations: 2, 288 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.GetUnreadRuleSlideTopics(/* … */);
        if (x0 == 0) goto B7;
        if (w9 == 0) goto B25;
        if (x20 != 0) goto B29;
        goto B26;

    B7:
        goto B13;

    B25:
        UnresolvedCall();
        if (x20 != 0) goto B29;

    B26:
        if (w10 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TutorialUtility.ShowTutorialGuideByNavigationType(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void OnClickChallengeLive()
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

    public void OnClickCheerfulCarnivalLive()
    {
        // Async MoveNext: 1524 bytes, 94 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.EventUtility.GetMasterEventInSession x1
        // Async call: Sekai.EventUtility.IsCheerfulCarnival x1
        // Async call: Sekai.EventUtility.IsPlayableEvent x1
        // Async call: Sekai.EventUtility.PlayCheerfulCarnivalTutorialStoryIfUnread x1
        // Async call: Sekai.EventUtility.SafeDownloadCheerfulCarnivalMinimumRequiredBundles x1
        // Async call: Sekai.EventUtility.ShowNotPlayableEventDialog x1
        // Async call: Sekai.MasterDataManager.ExistsMasterEventStoryFromEventId x1
        // Async call: Sekai.ScreenLayerLiveTop.OnFinishCheerfulCarnivalTutorialStory x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1712 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickEvent()
    {
        TailCall(Sekai.EventUtility.TryPushTopScreenForEventInSession);
    }

    public void OnClickFreeLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveMusicSelect.BootArg>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        UnresolvedCall();
    }

    public void OnClickLiveBoostSetting()
    {
        TailCall(Sekai.UI.BoostRecoveryDialog.OpenBoostRecoveryDialog);
    }

    public void OnClickLockedChallengeLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FacilityUtility.GetReleaseConditionsText(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B4:
        UnresolvedCall();
    }

    public void OnClickLockedRankLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FacilityUtility.GetReleaseConditionsText(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B4:
        UnresolvedCall();
    }

    public void OnClickMV()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicVideoSelect.BootArg>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        UnresolvedCall();
    }

    public void OnClickMultiLive()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B8;
        if (w8 == 0) goto B20;
        if (x20 == 0) goto B21;

    B7:
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B8:
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B21:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B18:
        UnresolvedCall();
    }

    public void OnClickRankLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = RankMatchUtility.AlreadyReleased;
        if (w0 == 0) goto B6;
        RankMatchUtility.TryGetLatestResultIfInvalidLive(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B8;
        RankMatchUtility.GetLatestLocalCachePenaltyJudgeStartAt(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        RankMatchUtility.ExecuteReportPenaltyApiForLive(/* … */);
        return;

    B6:
        TailCall(Sekai.RankMatchUtility.ShowNotStartSeasonDialog);

    B7:
        ScreenLayerLiveTop.GoToRankLiveTopWithPenaltyCheck(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickVirtualLive()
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

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFinishCheerfulCarnivalTutorialStory(MasterEvent eventInSession)
    {
        // Generated implementations: 4, 900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ShowBackground(/* … */);
        EventUtility.IsParticipatedCheerfulCarnival(/* … */);
        if (w0 == 0) goto B9;
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowTutorialSlide);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B14:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnlockEffect.PlayAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        TailCall(Sekai.TopicUtility.ReadTopicAPI);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.EnableTapScreen(/* … */);
        if (x0 == 0) goto B17;
        TailJumpIndirect(x3);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnFinishedTutorialDialog()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B5;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B10;
        EventUtility.IsCheerfulCarnival(/* … */);
        goto B11;

    B5:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        goto B16;

    B10:

    B11:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;

    B16:
        UnityEngine.GameObject.SetActive(/* … */);
        FacilityUtility.CheckReleased(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B22;
        ChallengeLiveUtility.GetRemainingCount(/* … */);
        if (x20 == 0) goto B47;
        // cmp w0, #0
        UnityEngine.Behaviour.set_enabled(/* … */);

    B22:
        _ = EventUtility.CheckPlayableInSession;
        if ((w0 & (1UL << 0)) != 0) goto B26;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B47;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B26;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerLiveTop.SetupRankMatchButton(/* … */);
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.DisableTapScreen(/* … */);
        EventUtility.GetMasterEventStandbyScreenDisplayInSession(/* … */);
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        if (x0 == 0) goto B47;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B45;
        goto B47;

    B41:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;

    B45:
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B47;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B47:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B17:
        ScreenManager.GetPrevUIScreenType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B20:
        return;

    B15:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayEnterAnimation(string stateName, bool reverse = false)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        UnityEngine.Animator.StringToHash(/* … */);
        if (x22 == 0) goto B7;
        // cmp w21, #0
        UnityEngine.Animator.SetFloat(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Animator.Update(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void PlayExitAnimation(string stateName, bool reverse = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        UnityEngine.Animator.StringToHash(/* … */);
        if (x22 == 0) goto B7;
        // cmp w21, #0
        UnityEngine.Animator.SetFloat(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Animator.Update(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    protected override void PlayExitAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B17:
        ScreenManager.GetNextUIScreenType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B22;

    B21:
        ScreenLayerLiveTop.PlayExitAnimation(/* … */);
        return;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;

    B10:
        UnresolvedCall();

    B22:
        // cmp w20, #0xf
        if (ArmCondition.EQ) goto B25;
        // cmp w20, #0x102
        if (ArmCondition.EQ) goto B25;
        // cmp w20, #0x61
        if (ArmCondition.NE) goto B26;

    B25:
        ScreenLayer.ExitAnimationDone(/* … */);
        return;

    B26:
        goto B21;
    }

    protected override void PlayStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B8:
        ScreenManager.GetPrevUIScreenType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        ScreenLayerLiveTop.PlayEnterAnimation(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    private void SetupLive2D()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.AddScreen);

    B12:
        UnresolvedCall();
    }

    private void SetupRankMatchButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FacilityUtility.CheckReleased(/* … */);
        TopicUtility.IsUnreadTopic(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B8;
        goto B7;

    B5:
        if (x0 == 0) goto B8;

    B7:
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask SetupVirtualLiveIntroduction()
    {
        // Async MoveNext: 4384 bytes, 245 blocks, 94 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x2
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.LoadScheduleStatus x1
        // Async call: Sekai.UIPartsBalloon.SetTextPosition x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x2
        // Async call: Sekai.UIPartsBalloon.set_MessageText x1
        // Async call: Sekai.VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.IsValid x1
        // Async call: Sekai.VirtualLiveUtility.GetAdmissibleLiveMap x1
        // Async call: Sekai.VirtualLiveUtility.GetTopAppealText x1
        // Async call: Sekai.VirtualLiveUtility.GetVirtualLiveScheduleInfo x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.TimeSpan..ctor x1
        // Async call: System.TimeSpan.op_LessThanOrEqual x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 5, 4652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
