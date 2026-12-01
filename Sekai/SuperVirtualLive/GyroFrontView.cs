// Sekai.SuperVirtualLive.GyroFrontView
namespace Sekai.SuperVirtualLive;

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
        TailCall(Sekai.SuperVirtualLive.GyroFrontView.OnClickBackButon);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void Fade(Color color, float duration, float offset = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.SuperVirtualLive.GyroFrontView.FadeCore);
    }

    public void FadeCore(Color color, float duration, float offset = 0, Action onFinished)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.GyroFrontView.<>c__DisplayClass51_0>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B7;
        goto B9;

    B7:
        if (x0 == 0) goto B11;
        CallIndirect(x9);

    B9:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // fcmp s0, #0.0
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void OnClickBackButon()
    {
        // Generated implementations: 4, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B66;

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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;

    B6:
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.LE) goto B10;

    B9:
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.GT) goto B9;
        if (x0 == 0) goto B66;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.ResumeAllBalloonTween(/* … */);
        if (x0 == 0) goto B66;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        if (x9 == 0) goto B69;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B23;

    B69:
        UnresolvedCall();
        goto B70;

    B26:
        goto B29;

    B27:

    B70:
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w20, #3
        if (ArmCondition.NE) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        if (x8 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.NE) goto B52;
        if (x0 == 0) goto B66;
        CallIndirect(x9);
        if (w9 != 0) goto B78;
        UnresolvedCall();

    B78:
        // cmp x0, x10
        if (ArmCondition.MI) goto B82;
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B66;
        goto B65;

    B52:
        if (x0 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x9 == 0) goto B66;
        // cmp w9, #6
        if (ArmCondition.NE) goto B60;
        // cmp w8, #0x49
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B66;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B60:
        Core.BaseController.Exit(/* … */);
        return;

    B82:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B66;

    B65:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B66:
        UnresolvedCall();
    }

    private void OnClickReset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.ResumeAllBalloonTween(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x19 == 0) goto B13;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B12:
        TailJumpIndirect(x2);

    B13:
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
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.ResumeAllBalloonTween(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x21 == 0) goto B10;
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.SuperVirtualLiveSettingsDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OnClickUIDisable()
    {
        // cmp w8, #0
        TailCall(Sekai.SuperVirtualLive.GyroFrontView.SetUIEnabled);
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

    public override void SetActiveCountDown(IState state, bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B5:
        if (x21 != 0) goto B14;
        goto B32;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B32;

    B14:
        // cmp w9, w11
        if (ArmCondition.LO) goto B16;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B22;

    B16:
        // cmp w9, w11
        if (ArmCondition.LO) goto B32;
        // cmp x8, x10
        if (ArmCondition.NE) goto B32;
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B20:
        if (w19 != 0) goto B31;
        goto B32;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B32;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B26:
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.GameObject.SetActive);

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B29:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B32;

    B31:
        TailCall(Sekai.SuperVirtualLive.GyroFrontView.SetUIEnabled);

    B32:
        return;

    B33:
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

    public void SetBackgroundImage(Texture bgTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B12:
        UnresolvedCall();
    }

    public void SetFinishCover(Color color)
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void SetTargetCamera(Camera camera)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Canvas.set_worldCamera);

    B5:
        UnresolvedCall();
    }

    private void SetUIEnabled(bool enabled)
    {
        // Generated implementations: 5, 1156 bytes total.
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
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.ResumeAllBalloonTween(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        if (x8 == 0) goto B41;
        // cmp w20, #0
        if (x0 == 0) goto B41;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B11:
        if ((w20 & (1UL << 0)) != 0) goto B13;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        // cmp x9, x8
        if ((w20 & (1UL << 0)) == 0) goto B21;

    B18:
        if (x0 != 0) goto B22;
        goto B41;

    B20:
        if ((w20 & (1UL << 0)) != 0) goto B18;

    B21:
        if (x0 == 0) goto B41;

    B22:
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        // cmp x9, x8
        if ((w20 & (1UL << 0)) == 0) goto B29;

    B26:
        if (x0 != 0) goto B30;
        goto B41;

    B28:
        if ((w20 & (1UL << 0)) != 0) goto B26;

    B29:
        if (x0 == 0) goto B41;

    B30:
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B41;
        Core.VirtualLive.GestureManager.SetHideJoyStick(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B36;
        if (x0 == 0) goto B34;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B34:
        if (x0 == 0) goto B41;
        goto B45;

    B36:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B41;

    B45:
        TailCall(Unresolved);

    B41:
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

    B2:
        Core.VirtualLive.BaseFrontView.Setup(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        if (w8 == 0) goto B9;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B10;
        goto B26;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B10:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        Core.VirtualLive.GestureManager.Setup(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B26;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B26;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        Core.VirtualLive.ResetButton.Setup(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B26;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void SetupScreenShotCamera(Transform screenShotCamTr, Camera orbitCamera, ScreenShotUxGenerator screenShotUx)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenShotCameraController.SetupVirtualLive);

    B5:
        UnresolvedCall();
    }

    public override void UpdateCountDown(long timeMs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        return;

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

}
