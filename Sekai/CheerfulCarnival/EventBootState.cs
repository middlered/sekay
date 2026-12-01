// Sekai.CheerfulCarnival.EventBootState
namespace Sekai.CheerfulCarnival;

class EventBootState
{
    public EventBootState(ScreenLayerCheerfulCarnivalTop owner)
    {
        TailCall(Sekai.CheerfulCarnival.EventTopBase..ctor);
    }

    private UniTask<bool> OnDownloadAssetBundleAsync(List<string> downloadTargets)
    {
        // Async MoveNext: 2864 bytes, 168 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x3
        // Async call: Sekai.AssetBundleManager.get_TotalDownloadFileSize x1
        // Async call: Sekai.ScreenLayerLoading.SetupFileListDownload x1
        // Async call: Sekai.ScreenLayerLoading.StartDownload x1
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UIUtility.ShowDownloadConfirmDialog x1
        // Async call: Sekai.UIUtility.ShowDownloadErrorDialog x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x3
        // Generated implementations: 9, 3072 bytes total.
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

    public override void OnEnter()
    {
        CheerfulCarnival.EventTopBase.OnEnter(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public override void OnExit()
    {
        TailCall(Sekai.CheerfulCarnival.EventTopBase.OnExit);
    }

    private UniTask OnProcessAsync()
    {
        // Async MoveNext: 9188 bytes, 689 blocks, 237 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetBundleNames.GetEventScreenBundleName x1
        // Async call: Sekai.CheerfulCarnival.EventBootState.OnDownloadAssetBundleAsync x1
        // Async call: Sekai.CheerfulCarnival.MasterCheerfulCarnivalResultReward.get_TermType x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.BackScreen x4
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.ChangeStateTo x3
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.GetTeamTex x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.PlayOpeningScenario x1
        // Async call: Sekai.CheerfulCarnival.TeamResultController.get_NewestResultRewardData x2
        // Async call: Sekai.CheerfulCarnival.TeamResultController.set_ResultRewardDatas x1
        // Async call: Sekai.CheerfulCarnival.TopController.DisableResultSchedule x1
        // Async call: Sekai.CheerfulCarnival.TopController.EnableResultSchedule x1
        // Async call: Sekai.CheerfulCarnival.TopController.HideResult x1
        // Async call: Sekai.CheerfulCarnival.TopController.RefreshAsync x1
        // Async call: Sekai.CheerfulCarnival.TopController.RefreshScheduleAsync x1
        // Async call: Sekai.CheerfulCarnival.TopController.SetActiveStoryButton x1
        // Async call: Sekai.CheerfulCarnival.TopController.SetEnabledGroupAreaButton x1
        // Async call: Sekai.CheerfulCarnival.TopController.SetLiveButtonEnable x1
        // Async call: Sekai.EventUtility.ConvertEventSoundBundleName x1
        // Async call: Sekai.EventUtility.ConvertEventSoundName x1
        // Async call: Sekai.EventUtility.GetCheerfulEventRequireAssetBundleNamesFrom x1
        // Async call: Sekai.EventUtility.GetRankingStatusText x1
        // Async call: Sekai.EventUtility.GetUserTeamPointsRequestAsync x1
        // Async call: Sekai.EventUtility.IsReadedCheerfulCarnivalTutorialStroy x1
        // Async call: Sekai.EventUtility.PlayCheerfulCarnivalTutorialStoryIfUnread x1
        // Async call: Sekai.EventUtility.PostUserCheerfulCarnivalResultRewardAsync x1
        // Async call: Sekai.EventUtility.TryGetCheerfulCarnivalSummaryFrom x1
        // Async call: Sekai.EventUtility.TryGetCheerfulCarnivalTeams x1
        // Async call: Sekai.EventUtility.TryGetReadCheerfulCarnivalTutorialEventId x1
        // Async call: Sekai.EventUtility.get_CheckExistInSession x1
        // Async call: Sekai.MasterDataManager.GetMasterCheerfulCarnivalResultReward x2
        // Async call: Sekai.MasterDataManager.GetMasterEventStoryFromEventId x1
        // Async call: Sekai.MasterEvent.HasVirtualLive x1
        // Async call: Sekai.OutGameController.PlayMenuBGM x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.Service.EventRankingDataService..ctor x1
        // Async call: Sekai.Service.EventRankingDataService.Connect x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x4
        // Async call: Sekai.TimeUtility.IsPassedCurrentTime x1
        // Async call: Sekai.TimeUtility.IsWithinTime x3
        // Async call: Sekai.UserDataManager.GetUserEventEpisodeStatus x1
        // Async call: Sekai.UserEventEpisodeStatus.get_Status x1
        // Async call: Sekai.UserEventRankingResponse.get_RankingStatus x1
        // Async call: System.Action..ctor x3
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.GameObject.SetActive x5
        // Generated implementations: 6, 10000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
