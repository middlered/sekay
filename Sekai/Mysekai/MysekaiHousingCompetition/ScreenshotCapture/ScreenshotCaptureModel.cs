// Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture;

class ScreenshotCaptureModel
{
    public ScreenshotCaptureModel(MysekaiSiteType siteType)
    {
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B2;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public void Cancel()
    {
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureModel.ClearCapturedTexture(/* … */);
        return;
    }

    public void Capture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiScreenShotCreator>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.MysekaiMultiplayPlayerController.HideAllOtherPlayers(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.Multi.MysekaiMultiplayRoomController.DestroySpawnedNpcImmediately(/* … */);
        if (x21 == 0) goto B29;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B14;
        goto B29;

    B13:
        CallIndirect(x8);
        if (x22 == 0) goto B29;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B21;
        goto B29;

    B20:
        CallIndirect(x8);
        if (x20 == 0) goto B29;

    B21:
        Mysekai.MysekaiScreenShotCreator.CaptureScreenShot(/* … */);
        if (x23 == 0) goto B29;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        Mysekai.MysekaiScreenShotCreator.CropTexture(/* … */);
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    public void ClearCapturedTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    private IScreenshotCaptureSiteModel CreateScreenshotCaptureSiteModel(ISiteController siteController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B12;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B16;
        // cmp x8, x10
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        CallConstructor<Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B11;
        goto B10;

    B16:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NotSupportedException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public UniTask RestoreAsync()
    {
        // Async MoveNext: 2576 bytes, 163 blocks, 68 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Mysekai.EffectManager.RemoveIgnoreEmit x1
        // Async call: Sekai.Mysekai.GameStateManager.RemoveContext x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.SetSyncPlayerEnabled x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeCurrentSiteOnlyData x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 2588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RestoreEnvironmentAsync()
    {
        // Async MoveNext: 1612 bytes, 109 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.EnvironmentCrossFieldParam..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.SiteEnvironmentManager.CrossFade x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x2
        // Generated implementations: 2, 1624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RestoreNpcAsync()
    {
        // Async MoveNext: 2040 bytes, 120 blocks, 46 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.TimeoutController..ctor x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Dispose x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Timeout x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog x1
        // Async call: Sekai.Mysekai.SceneMysekai.RestoreNpcAsync x1
        // Async call: Sekai.SceneManager.GetActiveSceneComponent<object> x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetCaptureState(CaptureState state)
    {
        return;
    }

    public UniTask<bool> SetupAsync()
    {
        // Async MoveNext: 2816 bytes, 170 blocks, 64 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Sekai.Mysekai.EffectManager.AddIgnoreEmit x1
        // Async call: Sekai.Mysekai.GameStateManager.AddContext x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.DestroySpawnedNpcImmediately x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.SetSyncPlayerEnabled x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureModel.CreateScreenshotCaptureSiteModel x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.HidePlayerInfo x1
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeCurrentSiteOnlyData x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 2908 bytes total.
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

    private UniTask SetupEnvironmentAsync()
    {
        // Async MoveNext: 1612 bytes, 109 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.EnvironmentCrossFieldParam..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.SiteEnvironmentManager.CrossFade x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x2
        // Generated implementations: 2, 1624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public CaptureState get_CaptureState()
    {
        return Result();
    }

    public Texture2D get_CapturedTexture()
    {
        return Result();
    }

    private void set_CaptureState(CaptureState value)
    {
        return;
    }

    private void set_CapturedTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

}
