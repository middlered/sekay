// Sekai.ConsecutiveScenarioPlayer
namespace Sekai;

class ConsecutiveScenarioPlayer
{
    public ConsecutiveScenarioPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private void ChangeState(ConsecutiveScenarioPlayer.State state)
    {
        return;
    }

    private bool CheckCanReadNextStory(ScenarioUtility.EpisodeInfo episodeInfo, UnitEpisodeCategoryType categoryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (w8 == 0) goto B6;
        goto B24;

    B5:
        return Result();

    B6:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x8 != 0) goto B17;
        goto B19;

    B9:
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        ReleaseConditionUtility.IsClear(/* … */);
        if (x8 == 0) goto B19;

    B17:
        // cmp w12, w11
        if (ArmCondition.HS) goto B22;

    B19:
        if (w19 == 0) goto B23;

    B20:
        if (x8 == 0) goto B25;
        // cmp w8, w19
        goto B24;

    B22:
        // cmp x10, x9
        if (w19 != 0) goto B20;

    B23:

    B24:
        // cmp w22, #0
        return Result();

    B25:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(System.GC.SuppressFinalize);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(System.GC.SuppressFinalize);
    }

    private UniTask<bool> ExecuteEpisodeAPI(StoryType storyType, int episodeId)
    {
        // Async MoveNext: 1364 bytes, 63 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserStoryAPI..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Play(StoryType storyType, IMasterStoryEpisode startEpisode, bool isPlayVoice, bool isConsecutive, bool isForceOpenEpisode, Action<int, StoryType> StorySkipCallBack, int bookmarkSeaquenceId = 0)
    {
        // Async MoveNext: 14156 bytes, 992 blocks, 383 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x6
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.ApiData.MasterPairStoryEpisode.get_IsArchive x1
        // Async call: Sekai.BookMarkService..ctor x5
        // Async call: Sekai.BookMarkService.ExecuteGetBookMarkAsync x2
        // Async call: Sekai.ConsecutiveScenarioPlayer.CheckCanReadNextStory x2
        // Async call: Sekai.ConsecutiveScenarioPlayer.ExecuteEpisodeAPI x1
        // Async call: Sekai.ConsecutiveScenarioPlayer.ShowFriendInvitationCampaignMissionReward x1
        // Async call: Sekai.ConsecutiveScenarioPlayer.ShowReadAllEpisodeRewardsDialog x1
        // Async call: Sekai.ConsecutiveScenarioPlayer.ShowWarningLeaveCharacterDialogIfNeeded x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.MasterDataManager.GetMasterEventStory x1
        // Async call: Sekai.MasterDataManager.GetMasterUnitStory x2
        // Async call: Sekai.MasterDataManager.GetMasterUnitStoryEpisodeGroup x2
        // Async call: Sekai.MasterUnitStoryEpisodeGroup.get_UnitEpisodeCategoryType x1
        // Async call: Sekai.MasterUnitStoryEpisodeGroup.get_UnitType x1
        // Async call: Sekai.ReleaseConditionUtility.IsClear x1
        // Async call: Sekai.ScenarioUtility.GetBookMarkEpisodeInfo x1
        // Async call: Sekai.ScenarioUtility.GetEpisodeInfo x3
        // Async call: Sekai.ScenarioUtility.PlayScenario x1
        // Async call: Sekai.ScreenLayerHeader.HideScreen x1
        // Async call: Sekai.ScreenLayerHeader.ShowScreen x1
        // Async call: Sekai.ScreenLayerScenario.EnableConsecutivePlayScenario x3
        // Async call: Sekai.ScreenLayerScenario.EnableContinuousPlayStart x1
        // Async call: Sekai.ScreenLayerScenario.EnabledBookMarkButton x1
        // Async call: Sekai.ScreenLayerScenario.GetConsecutivePlayScenarioEnabled x1
        // Async call: Sekai.ScreenLayerScenario.GetIsPlayVoice x1
        // Async call: Sekai.ScreenLayerScenario.SetListBookMarkServices x1
        // Async call: Sekai.ScreenLayerScenario.UseConsecutivePlayButton x2
        // Async call: Sekai.ScreenLayerScenario.get_IsAllSkip x1
        // Async call: Sekai.ScreenLayerScenario.get_UserStoryEpisodeBookmark x3
        // Async call: Sekai.ScreenLayerScenario.get_UserStoryEpisodeBookmarkStoryType x1
        // Async call: Sekai.ScreenLayerScenario.set_UserStoryEpisodeBookmark x1
        // Async call: Sekai.ScreenLayerStorySelect.UpdateUnitStoryAndSekaiEpisodeCategoryList x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.IsInstantiatedScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.StoryUtility.IsLimitedTimeReleaseEpisode x1
        // Async call: Sekai.StoryViewUtility.HasPairStory x1
        // Async call: Sekai.TutorialManager.get_IsTutorial x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: System.Action..ctor x5
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x6
        // Async call: System.Object..ctor x4
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 17, 15728 bytes total.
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

    private UniTask RefreshActionSetIfNeeded(int episodeId)
    {
        // Async MoveNext: 1780 bytes, 105 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AreaController.RefreshActionSet x1
        // Async call: Sekai.EventStoryEpisode.get_StoryType x2
        // Async call: Sekai.MasterDataManager.GetMasterEvent x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStory x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStoryEpisode x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WorldBloomChapterUtility.IsFinalChapterEvent x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 6, 2572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleaseUnmanagedResources()
    {
        return;
    }

    private void ShowFriendInvitationCampaignMissionReward()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B8:
        UnresolvedCall();
    }

    private void ShowReadAllEpisodeRewardsDialog()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.ShowRewardDialog);
    }

    private UniTask<bool> ShowWarningLeaveCharacterDialogIfNeeded(ScenarioUtility.EpisodeInfo episodeInfo)
    {
        // Async MoveNext: 2648 bytes, 152 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ClientConfig.Scenario.get_LeaveCharacterEpisodeId x1
        // Async call: Sekai.EventUtility.GetMasterEventInSession x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStory x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.StopBGM x1
        // Async call: Sekai.UserDataManager.GetUserEventEpisodeStatus x1
        // Async call: Sekai.UserEventEpisodeStatus.get_Status x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 5, 2796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual void StoryEndLogCallBack(UserStoryLogSetting setting, StoryType storyType, int episodeId, Action<APICore<UserStoryLogRequest, UserStoryLogResponse>> onFinish)
    {
        if (x1 == 0) goto B3;
        UserStoryLogSettingExtensions.RegisterPlayedEpisodeBackgroundMusicMasters(/* … */);
        if (x0 == 0) goto B3;
        Service.StoryDataService.SendLog(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        UnresolvedCall();
    }

}
