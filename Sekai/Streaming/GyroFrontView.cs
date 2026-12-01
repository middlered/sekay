// Sekai.Streaming.GyroFrontView
namespace Sekai.Streaming;

class GyroFrontView
{
    static GyroFrontView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public GyroFrontView()
    {
        TailCall(Sekai.Core.VirtualLive.BaseFrontView..ctor);
    }

    public override void Back()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B3;
        TailCall(Sekai.Streaming.GyroFrontView.OnClickBackButton);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void EnabledBufferGauge(bool enabled)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnClickBackButton()
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;

    B6:
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveArchivePlaySeconds(/* … */);
        UnresolvedCall();
        CallConstructor<PaidLiveSuspendedData>(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveChapterFromSeconds(/* … */);
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        PaidLiveSuspendedCacheData.SetData(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.Core.BaseController.Exit);

    B23:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B28;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void OnClickLockOnCancel()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.LockOnModule.ClearTarget);

    B3:
        UnresolvedCall();
    }

    private void OnClickResetButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private void OnClickSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.SuperVirtualLiveSettingsDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickUIDisable()
    {
        // cmp w8, #0
        TailCall(Sekai.Streaming.GyroFrontView.SetUIEnabled);
    }

    public void ResetParentGestureManager()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B5:
        UnresolvedCall();
    }

    public void SetActiveScreenShot(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenShotCameraController.set_EnableScreenShot);

    B5:
        UnresolvedCall();
    }

    public override void SetAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B11;
        // fcmp s8, s0
        // fcmp s8, #0.0
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetTargetCamera(Camera camera)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Canvas.set_worldCamera);

    B5:
        UnresolvedCall();
    }

    public void SetUIEnabled(bool enabled)
    {
        // Generated implementations: 5, 1160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x8 == 0) goto B39;
        // cmp w20, #0
        if (x0 == 0) goto B39;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        if ((w20 & (1UL << 0)) != 0) goto B11;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if ((w20 & (1UL << 0)) == 0) goto B19;

    B16:
        if (x0 != 0) goto B20;
        goto B39;

    B18:
        if ((w20 & (1UL << 0)) != 0) goto B16;

    B19:
        if (x0 == 0) goto B39;

    B20:
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        // cmp x9, x8
        if ((w20 & (1UL << 0)) == 0) goto B27;

    B24:
        if (x0 != 0) goto B28;
        goto B39;

    B26:
        if ((w20 & (1UL << 0)) != 0) goto B24;

    B27:
        if (x0 == 0) goto B39;

    B28:
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B39;
        Core.VirtualLive.GestureManager.SetHideJoyStick(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B32;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B32:
        if (x0 == 0) goto B39;
        goto B43;

    B34:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B39;

    B43:
        TailCall(Unresolved);

    B39:
        UnresolvedCall();
    }

    public override void Setup(VirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.BaseFrontView.Setup(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        if (w8 == 0) goto B9;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B10;
        goto B33;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B10:
        Core.VirtualLive.GestureManager.Setup(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x20 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;

    B16:
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B23;

    B19:
        // cmp x9, x8
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        if (x21 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B33;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B33;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B33;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        Core.VirtualLive.ResetButton.Setup(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    public void SetupScreenShotCamera(Transform screenShotCamTr, Camera orbitCamera, ScreenShotUxGenerator screenShotUx)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenShotCameraController.SetupStreamingLive);

    B5:
        UnresolvedCall();
    }

    public void UpdateBufferGauge(float bufferTime)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Streaming.StreamingBufferView.UpdateGauge);

    B5:
        UnresolvedCall();
    }

    public void UpdateLoadingView(bool isLoading, bool activeLoadingImage = true)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Streaming.StreamingLoadingView.UpdateLoading);

    B5:
        UnresolvedCall();
    }

    public bool get_EnableTap()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    public GestureManager get_GestureManager()
    {
        return Result();
    }

    public bool get_IsEnableUI()
    {
        return Result();
    }

    public VirtualLiveJoystick get_Joystick()
    {
        return Result();
    }

    public void set_EnableTap(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

}
