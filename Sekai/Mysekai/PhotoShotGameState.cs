// Sekai.Mysekai.PhotoShotGameState
namespace Sekai.Mysekai;

class PhotoShotGameState
{
    public PhotoShotGameState()
    {
        TailCall(System.Object..ctor);
    }

    private void ChangeFieldCameraState(CameraStateType state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void ChangeMultiPlayUIState(bool show)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void ChangePlayerState(PlayerActionState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnAdjustDof(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureDof);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureDof);
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.PlayerAvatarPresenter.SetEnableObstacleAvoidance(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B11;
        if (x21 == 0) goto B12;

    B9:
        if (x20 != 0) goto B15;
        goto B39;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B39;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        Mysekai.MysekaiMultiplayController.SetIdleEmote(/* … */);

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B24;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);

    B24:
        Mysekai.PhotoShotGameState.ChangeFieldCameraState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        _ = MasterDataManager.MasterMysekaiPhotoEffectAll;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiPhotoShot.BootArg>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiUtility.DisableJoyStick(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B39;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.PushUIScreen(/* … */);
        Mysekai.PhotoShotGameState.ChangeMultiPlayUIState(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiPhotoShotUtility.ResetCameraCapture(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Register(/* … */);
        return;

    B39:
        UnresolvedCall();
    }

    public void OnExit()
    {
        // Generated implementations: 1, 32 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.PlayerAvatarPresenter.SetEnableObstacleAvoidance(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B8:
        if (x20 != 0) goto B14;
        goto B32;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        Mysekai.MysekaiMultiplayController.SetIdleEmote(/* … */);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B25;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);

    B25:
        Mysekai.PhotoShotGameState.ChangeFieldCameraState(/* … */);
        Mysekai.PhotoShotGameState.ChangeMultiPlayUIState(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.MysekaiPhotoShotUtility.ResetCameraCapture(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B32:
        UnresolvedCall();
    }

    private void OnExitScene()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiPhotoShotUtility.ResetCameraCapture(/* … */);
        if (w8 == 0) goto B6;

    B3:
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.ResetCameraCapture(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive);
    }

    private void OnExitedScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 == 0) goto B7;

    B3:
        ScreenManager.EnableTapScreen(/* … */);
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.ResetGameStateIfNeeded);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.ResetGameStateIfNeeded);
    }

    private void OnReadyScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnSavePhoto(int photoFilmId, string encodePhotoTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnSelectAvatarMotion(int motionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.SetEmote);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnSelectedPhotoEffect(int photoEffectId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureFilter);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureFilter);
    }

    public void OnUpdate()
    {
        return;
    }

    private UniTask SavePhotoProcessAsync(int photoFilmId, string encodePhotoTexture)
    {
        // Async MoveNext: 1576 bytes, 89 blocks, 35 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoShotUtility.ExecuteMysekaiPhotoAPIAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotUtility.ResetGameStateIfNeeded x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShot.ChangeView x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShot.PlayPhotoSaveAnimationAsync x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetCameraCaptureDepthOfField(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        if (w8 == 0) goto B7;
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.set_DofIntensity);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.set_DofIntensity);
    }

    private void SetCameraCaptureFilter(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        if (w8 == 0) goto B7;
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetFilter);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetFilter);
    }

    private void ShowSelectPhotoEffectDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiPhotoEffectSelectSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
