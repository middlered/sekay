// Sekai.ScreenShotCameraController
namespace Sekai;

class ScreenShotCameraController
{
    public ScreenShotCameraController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ScreenConfig.ScreenSize GetMusicVideoScreenShotRenderSize(MVQualityType mvQualityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Live.LiveConfig.GetRenderTextureSize);
    }

    private ScreenConfig.ScreenSize GetStreamingLiveScreenShotRenderSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private ScreenConfig.ScreenSize GetVirtualLiveScreenShotRenderSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        // cmp w19, #0
        TailCall(Sekai.Live.LiveConfig.GetRenderTextureSize);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    private void OnClickScreenShotButton()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenShotUtility.CheckPermission(/* … */);
        if (w0 == 0) goto B8;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B27;
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B27:
        if (x8 == 0) goto B13;
        CallIndirect(x9);

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenShotUtility.ShowPermissionAskDialog);

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialog);

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    private void OnCloseDialog()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnDestroy()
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
        if (w0 == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B14;
        UnityEngine.RenderTexture.Release(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
    }

    private void OnEndFrameRendering(ScriptableRenderContext context, Camera[] cameras)
    {
        return;
    }

    private void OnFinishedScreenShot(RenderTexture rt)
    {
        if (x1 == 0) goto B6;
        UnityEngine.RenderTexture.Release(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishedScreenShotMusicVideo()
    {
        if (x0 == 0) goto B6;
        UnityEngine.RenderTexture.Release(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask SaveProcess(byte[] encodeBytes, Action onFinished, CancellationToken ct)
    {
        // Async MoveNext: 2168 bytes, 117 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.ScreenShotCameraController.UpdateBGMVolume x1
        // Async call: Sekai.ScreenShotUtility.SaveToNativeGallery x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.UI.Selectable.set_interactable x1
        // Generated implementations: 6, 2232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveScreenShotButton(bool isActive)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w20 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B15:
        UnresolvedCall();
    }

    public void SetPosition(Vector2 vector)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(ScreenShotCameraController.Type type, Camera screenShotCamera, ScreenShotUxGenerator screenShotUx)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B9:
        UnresolvedCall();
    }

    public void Setup(ScreenShotCameraController.Type type, ScreenShotUxGenerator screenShotUx, bool isReduceBGMVolume = false, Action onStartScreenShot, Action onEndScreenShot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B17;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;
        goto B14;

    B10:

    B11:
        UnresolvedCall();
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B15;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B16;

    B14:
        UnresolvedCall();

    B15:

    B16:
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public void SetupForMusicVideo(Camera orbitCamera, ScreenShotUxGenerator screenShotUx, Action onAskPermission, Action onDeniedPermission, Action onCloseDialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Device.Screen.width;
        _ = UnityEngine.Device.Screen.height;
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.RenderTexture.set_antiAliasing(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        VirtualLive.Graphics.VirtualLivePostEffect.Setup(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B11:
        UnresolvedCall();
    }

    public void SetupStreamingLive(Transform orbitCamTr, Camera orbitCamera, ScreenShotUxGenerator screenShotUx)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.RenderTexture.set_antiAliasing(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B16;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B16:
        UnresolvedCall();
    }

    public void SetupVirtualLive(Transform orbitCamTr, Camera orbitCamera, ScreenShotUxGenerator screenShotUx)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w20, #0
        Live.LiveConfig.GetRenderTextureSize(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnityEngine.RenderTexture.set_antiAliasing(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B20;
        VirtualLive.Graphics.VirtualLivePostEffect.Setup(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B20:
        UnresolvedCall();
    }

    private void TakeScreenShot()
    {
        // Async MoveNext: 1780 bytes, 90 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x4
        // Async call: Sekai.ScreenShotCameraController.TakeScreenShotOutGame x1
        // Async call: Sekai.ScreenShotCameraController.UpdateBGMVolume x1
        // Async call: Sekai.ScreenShotUxGenerator.PlayUx x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Action..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.UI.Selectable.set_interactable x1
        // Generated implementations: 3, 1800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTaskVoid TakeScreenShotAsyncLobby()
    {
        // Async MoveNext: 2224 bytes, 123 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ScreenShotCameraController.SaveProcess x1
        // Async call: Sekai.ScreenShotCameraController.WaitEndFrameRendering x1
        // Async call: Sekai.ScreenShotUtility.EncodeToPNGAsync x1
        // Async call: Sekai.ScreenShotUtility.ReadbackFromRenderTextureAsync x1
        // Async call: Sekai.UI.CustomButton.SetActive x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Camera.Render x1
        // Async call: UnityEngine.Camera.get_targetTexture x1
        // Async call: UnityEngine.Camera.set_targetTexture x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Graphics.Blit x1
        // Async call: UnityEngine.RenderTexture.GetTemporary x1
        // Async call: UnityEngine.RenderTexture.ReleaseTemporary x1
        // Async call: UnityEngine.Screen.get_height x1
        // Async call: UnityEngine.Screen.get_width x1
        // Generated implementations: 3, 2348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTaskVoid TakeScreenShotAsyncMusicVideo()
    {
        // Async MoveNext: 2312 bytes, 137 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ScreenShotCameraController.OnFinishedScreenShotMusicVideo x2
        // Async call: Sekai.ScreenShotCameraController.SaveProcess x1
        // Async call: Sekai.ScreenShotCameraController.WaitEndFrameRendering x1
        // Async call: Sekai.ScreenShotUtility.EncodeToPNGAsync x1
        // Async call: Sekai.ScreenShotUtility.ReadbackFromRenderTextureAsync x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Camera.get_fieldOfView x1
        // Async call: UnityEngine.Camera.get_orthographicSize x1
        // Async call: UnityEngine.Camera.set_fieldOfView x1
        // Async call: UnityEngine.Camera.set_orthographicSize x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.RenderTexture.Release x1
        // Async call: UnityEngine.Transform.get_localScale x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.Transform.set_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 2324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTaskVoid TakeScreenShotAsyncStreamingLive()
    {
        // Async MoveNext: 2728 bytes, 154 blocks, 54 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ScreenShotCameraController.<TakeScreenShotAsyncStreamingLive>g__OnFinished|50_0 x3
        // Async call: Sekai.ScreenShotCameraController.SaveProcess x1
        // Async call: Sekai.ScreenShotCameraController.WaitEndFrameRendering x1
        // Async call: Sekai.ScreenShotUtility.EncodeToPNGAsync x1
        // Async call: Sekai.ScreenShotUtility.ReadbackFromRenderTextureNativeAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.String.Format x1
        // Async call: Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.CopyTo x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.RenderTexture.Release x1
        // Generated implementations: 3, 2860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTaskVoid TakeScreenShotAsyncVirtualLive()
    {
        // Async MoveNext: 2124 bytes, 125 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ScreenShotCameraController.SaveProcess x1
        // Async call: Sekai.ScreenShotCameraController.WaitEndFrameRendering x1
        // Async call: Sekai.ScreenShotUtility.EncodeToPNGAsync x1
        // Async call: Sekai.ScreenShotUtility.ReadbackFromRenderTextureAsync x1
        // Async call: Sekai.UI.CustomButton.SetActive x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Camera.get_fieldOfView x1
        // Async call: UnityEngine.Camera.set_fieldOfView x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Graphics.Blit x1
        // Async call: UnityEngine.RenderTexture.Release x2
        // Async call: UnityEngine.Transform.get_localScale x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.Transform.set_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 3, 2236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void TakeScreenShotOutGame()
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(/* … */);
        UnresolvedCall();
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenShotCameraController.SaveProcess);

    B4:
        UnresolvedCall();
    }

    private void UpdateBGMVolume(float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        TailCall(CriWare.CriAtomExCategory.SetAisacControl);

    B13:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask<bool> WaitEndFrameRendering(CancellationToken ct)
    {
        // Async MoveNext: 1376 bytes, 73 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Rendering.RenderPipelineManager.add_endFrameRendering x1
        // Async call: UnityEngine.Rendering.RenderPipelineManager.remove_endFrameRendering x2
        // Generated implementations: 2, 1468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_EnableScreenShot()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public CustomButton get_ScreenShotButton()
    {
        return Result();
    }

    private bool get__isExistCanvasGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public void set_EnableScreenShot(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
