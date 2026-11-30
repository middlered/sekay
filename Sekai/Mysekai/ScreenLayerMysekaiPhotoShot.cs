// Sekai.Mysekai.ScreenLayerMysekaiPhotoShot
namespace Sekai.Mysekai;

class ScreenLayerMysekaiPhotoShot
{
    public ScreenLayerMysekaiPhotoShot()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeView(ScreenLayerMysekaiPhotoShotPresenter.ViewType viewType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ChangeView);

    B2:
        UnresolvedCall();
    }

    private UniTask HideAsync(CancellationToken ct)
    {
        // Async MoveNext: 908 bytes, 47 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnAdjustDof(float value)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnBootAsync(ScreenLayer.BootArgBase bootArgBase)
    {
        // Async MoveNext: 1644 bytes, 90 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.InitializeAsync x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnCallCharacter()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B5;
        Mysekai.ScreenLayerMysekaiPhotoShotPresenter.Dispose(/* … */);
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        Mysekai.MysekaiPhotoShotUtility.NeedsResetGameState(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if (x0 == 0) goto B13;
        Mysekai.ScreenLayerMysekaiPhotoShotPresenter.Dispose(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiUtility.ShowHUDAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.NeedsResetGameState(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ShowCallCharacterTutorialGuideIfNeeded);

    B2:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.Setup);

    B4:
        UnresolvedCall();
    }

    private void OnSavePhoto(int photoFilmId, string encodePhotoTexture)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiUtility.HideHUDAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private void OnSelectAvatarMotion(int motionId)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    private void OnShowSelectPhotoEffectDialog()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public UniTask PlayPhotoSaveAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 5024 bytes, 328 blocks, 167 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.HidePhotoSaveAnimationAsync x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.PlayPhotoSaveAnimationAsync x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ShowPhotoShotSaveCompleteDialogAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Generated implementations: 2, 5036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowAsync(CancellationToken ct)
    {
        // Async MoveNext: 924 bytes, 50 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 936 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
