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
        // Async MoveNext: 2784 bytes, 159 blocks, 67 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ExpansionToMissionScreen x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowPlayerRankUpDialogIfNeededAsync x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.PlaySiteExpansionCutSceneIfNeeded x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSiteId x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 2796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayMysekaiHousingCompetitionReviewedIfNeeded()
    {
        // Async MoveNext: 1104 bytes, 63 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.DefaultNotice x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.PopOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.get_Instance x1
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask ReadMysekaiHousingCompetitionBanInfoIfNeeded()
    {
        // Async MoveNext: 1512 bytes, 77 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.PopOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.get_Instance x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<bool> TryReadBanInfoAsync(UserMysekaiHousingCompetitionBanInfo banInfo)
    {
        // Async MoveNext: 1680 bytes, 86 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ReadBanInfoService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ReadBanInfoService.ExecuteAsync x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1792 bytes total.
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
        return Result();
    }

}
