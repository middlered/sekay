// Sekai.Mysekai.RoomSitePerformExecutor
namespace Sekai.Mysekai;

class RoomSitePerformExecutor
{
    public static UniTask PlayRoomSiteExpansionPerformAsync(CancellationToken token)
    {
        // Async MoveNext: 3152 bytes, 195 blocks, 82 conditional branches.
        // Async call: Sekai.Mysekai.MyRoomSiteController.AddCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.PlayOtherSiteExpansionAnimationIfNeed x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.PlaySiteExpansionAnimationIfNeed x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.RemoveCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.FadeInMyRoomAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetupRoom x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x3
        // Async call: Sekai.ScreenManager.SetLayerCanvasGroup x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 3164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsExecuting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_IsExecuting(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
