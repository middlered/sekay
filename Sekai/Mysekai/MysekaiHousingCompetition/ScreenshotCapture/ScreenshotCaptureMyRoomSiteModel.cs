// Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureMyRoomSiteModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture;

class ScreenshotCaptureMyRoomSiteModel
{
    public ScreenshotCaptureMyRoomSiteModel(MyRoomSiteController siteController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>..ctor);
    }

    private UniTask CullingWallFixtureAsync()
    {
        // Async MoveNext: 716 bytes, 44 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.CullingWallFixture x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Generated implementations: 2, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>.Dispose);
    }

    protected override UniTask<bool> SetupCoreAsync()
    {
        // Async MoveNext: 1424 bytes, 95 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ForceSetPosition x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.set_Rotation x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetupRoom x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1516 bytes total.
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
