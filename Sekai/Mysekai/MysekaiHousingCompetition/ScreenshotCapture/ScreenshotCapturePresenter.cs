// Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCapturePresenter
namespace Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture;

class ScreenshotCapturePresenter
{
    public ScreenshotCapturePresenter(MysekaiSiteType siteType, ScreenshotCaptureView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.SemaphoreSlim>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B4;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.SemaphoreSlim>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void Cancel(bool _)
    {
        if (x19 == 0) goto B2;
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureModel.ClearCapturedTexture(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private UniTask CaptureProcessAsync()
    {
        // Async MoveNext: 2108 bytes, 119 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureModel.Capture x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionScreenshotConfirmDialog.Show x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 != 0) goto B12;
        goto B23;

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B12:
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureView.Dispose(/* … */);
        if (x20 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B21:
        TailCall(System.Threading.SemaphoreSlim.Dispose);

    B22:
        CallIndirect(x8);
        if (x0 != 0) goto B21;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public UniTask<CaptureResult> ExecuteAsync(CancellationToken ct)
    {
        // Async MoveNext: 8264 bytes, 517 blocks, 212 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureModel.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HideHUD x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowHUD x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x3
        // Async call: Sekai.ScreenManager.get_Instance x10
        // Async call: System.Object..ctor x2
        // Generated implementations: 2, 8356 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask OnClickCaptureButton()
    {
        // Async MoveNext: 1632 bytes, 96 blocks, 41 conditional branches.
        // Async call: System.Threading.SemaphoreSlim.Release x1
        // Async call: System.Threading.SemaphoreSlim.WaitAsync x1
        // Generated implementations: 2, 1644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureView.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private UniTask WaitCompletedAsync(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 51 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1012 bytes total.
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
