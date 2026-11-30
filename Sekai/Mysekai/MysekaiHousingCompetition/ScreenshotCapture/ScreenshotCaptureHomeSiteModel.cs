// Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureHomeSiteModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture;

class ScreenshotCaptureHomeSiteModel
{
    public ScreenshotCaptureHomeSiteModel(HomeSiteController siteController)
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

    protected override UniTask<bool> SetupCoreAsync()
    {
        // Async MoveNext: 1404 bytes, 93 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ForceSetPosition x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.set_Rotation x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1496 bytes total.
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
