// Sekai.Mysekai.HomeSitePerformExecutor
namespace Sekai.Mysekai;

class HomeSitePerformExecutor
{
    public static bool IsExecuting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static UniTask PlayHomeSitePerformAsync(CancellationToken cancellationTokenOnDestroy)
    {
        // Async MoveNext: 2692 bytes, 155 blocks, 64 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ExpansionToMissionScreen x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowPlayerRankUpDialogIfNeededAsync x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.PlaySiteExpansionCutSceneIfNeeded x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSiteId x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 2704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayMysekaiHousingCompetitionReviewedIfNeeded()
    {
        // Async MoveNext: 1068 bytes, 60 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.DefaultNotice x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.PopOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.get_Instance x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask ReadMysekaiHousingCompetitionBanInfoIfNeeded()
    {
        // Async MoveNext: 1300 bytes, 73 blocks, 26 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.HomeSitePerformExecutor.TryReadBanInfoAsync x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.PopOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.get_Instance x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<bool> TryReadBanInfoAsync(UserMysekaiHousingCompetitionBanInfo banInfo)
    {
        // Async MoveNext: 1644 bytes, 83 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ReadBanInfoService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ReadBanInfoService.ExecuteAsync x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1756 bytes total.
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

}
