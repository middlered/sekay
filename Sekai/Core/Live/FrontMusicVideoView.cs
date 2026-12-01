// Sekai.Core.Live.FrontMusicVideoView
namespace Sekai.Core.Live;

class FrontMusicVideoView
{
    static FrontMusicVideoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public FrontMusicVideoView()
    {
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    private void BindClickCallback(Action callback)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.EventTrigger.Entry>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public override void Finish()
    {
        TailCall(DG.Tweening.ShortcutExtensions.DOColor);
    }

    public override void Finish(float duration)
    {
        TailCall(DG.Tweening.ShortcutExtensions.DOColor);
    }

    private void HideScreenShotButton()
    {
        TailCall(Sekai.Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton);
    }

    private void LateUpdate()
    {
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Scripts.Live.CutIn.CutInTransition.ApplyMaterialProperty);

    B2:
        UnresolvedCall();
    }

    public override void MusicStart(float time)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        Live.MusicInfoView.Play(/* … */);

    B7:
        TailCall(DG.Tweening.ShortcutExtensions.DOColor);

    B8:
        UnresolvedCall();
    }

    private void OnAskPermission()
    {
        if (x0 == 0) goto B7;
        Core.Live.BaseLiveController.Pause(/* … */);
        if (x0 == 0) goto B7;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.LiveOutUIController.InstantiateIfNeeded);

    B7:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B14;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Core.Live.BaseLiveController.Pause);

    B6:
        if (x0 == 0) goto B15;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.LiveOutUIController.ShowMusicVideoPauseDialog);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnCloseDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetActiveDialogs(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LE) goto B9;
        return;

    B9:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        LiveOutUIController.Destroy(/* … */);
        if (x0 == 0) goto B15;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton);

    B15:
        UnresolvedCall();
    }

    private void OnDeniedPermission()
    {
        if (x0 == 0) goto B7;
        Core.Live.BaseLiveController.Pause(/* … */);
        if (x0 == 0) goto B7;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.LiveOutUIController.InstantiateIfNeeded);

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B2:
        return;
    }

    public override void Pause(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B5;

    B5:
        return;

    B6:
        if (x0 == 0) goto B14;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton(/* … */);
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.LiveOutUIController.ShowMusicVideoPauseDialog);

    B14:
        UnresolvedCall();
    }

    public override void Resume(float time)
    {
        if (x0 == 0) goto B6;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.LiveOutUIController.Destroy);

    B6:
        UnresolvedCall();
    }

    private void SetEnableScreenShot(bool isEnable)
    {
        if (x0 == 0) goto B4;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetVisibleScreenShotButton(bool isVisible)
    {
        // Generated implementations: 1, 344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B26;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:

    B26:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w20 & (1UL << 0)) == 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B31;

    B14:

    B31:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B18:
        if (w20 == 0) goto B22;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.Append);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public override void Setup(BaseLiveController baseController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B24;
        if (x1 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B12;

    B10:
        if (x0 == 0) goto B24;
        Live.MusicInfoView.Setup(/* … */);

    B12:
        if (x0 == 0) goto B24;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x22 == 0) goto B24;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Material.set_color(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Core.Live.FrontMusicVideoView.BindClickCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B24;
        ScreenShotCameraController.SetupForMusicVideo(/* … */);
        if (x0 == 0) goto B24;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton);

    B24:
        UnresolvedCall();
    }

    private void ShowScreenShotButton()
    {
        TailCall(Sekai.Core.Live.FrontMusicVideoView.SetVisibleScreenShotButton);
    }

}
