// Sekai.Core.VirtualLive.VirtualLiveCameraManager
namespace Sekai.Core.VirtualLive;

class VirtualLiveCameraManager
{
    public VirtualLiveCameraManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        TailJumpIndirect(x2);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnresolvedCall();
        if (x20 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B13:
        TailCall(Unresolved);
    }

    public void OnUpdateRenderQuality(VLQuality quality)
    {
        Core.VirtualLive.VirtualLiveCameraManager.SetupRenderTexture(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.VirtualLive.Graphics.VirtualLivePostEffect.Setup);

    B2:
        UnresolvedCall();
    }

    public void OnUpdateRenderQualityStreaming(VLQuality quality)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Rendering.RenderCameraSettings.UpdateRenderQualityStreaming);

    B5:
        UnresolvedCall();
    }

    private void ReleaseVirtualLiveRT()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        UnityEngine.RenderTexture.Release(/* … */);
        TailCall(Unresolved);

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

    public void SetTarget(Transform target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        TailJumpIndirect(x2);
    }

    public void Setup(StreamingLiveController controller, VLQuality quality)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        Core.Rendering.RenderCameraSettings.UpdateRenderQualityStreaming(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.GyroCamera>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B19;
        Core.VirtualLive.GyroCamera.Set(/* … */);
        if (x0 == 0) goto B19;
        Core.VirtualLive.GyroCamera.GetCameraType(/* … */);
        if (x22 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        Core.VirtualLive.VirtualLiveCameraManager.SwitchCameraType(/* … */);
        if (x0 == 0) goto B19;
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        if (x20 == 0) goto B19;
        Core.Rendering.RenderCameraSettings.UpdateBlurAlpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, VLQuality quality)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.VirtualLiveCameraManager.SetupRenderTexture(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        VirtualLive.Graphics.VirtualLivePostEffect.Setup(/* … */);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.GyroCamera>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w8 == 0) goto B51;
        if (x1 == 0) goto B14;

    B50:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B17;
        goto B31;

    B51:
        UnresolvedCall();
        if (x1 != 0) goto B50;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B31;

    B17:
        if (x8 == 0) goto B39;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x0 == 0) goto B39;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B39;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B31;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x22 == 0) goto B39;
        Core.VirtualLive.GyroCamera.InitVirtualMessageCamera(/* … */);

    B31:
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        Core.VirtualLive.GyroCamera.Set(/* … */);
        if (x0 == 0) goto B39;
        Core.VirtualLive.GyroCamera.GetCameraType(/* … */);
        if (x22 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B39;
        Core.VirtualLive.VirtualLiveCameraManager.SwitchCameraType(/* … */);
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void SetupRenderTexture(VLQuality quality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;

    B3:
        if (w20 != 0) goto B12;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B13;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        // cmp w20, #2
        if (ArmCondition.NE) goto B3;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B13;

    B12:

    B13:
        Core.VirtualLive.VirtualLiveCameraManager.ReleaseVirtualLiveRT(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        TailCall(Unresolved);
    }

    public void ShakeVertical(float amount, int count, float duration)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.GyroCamera.ShakeVertical);

    B6:
        UnresolvedCall();
    }

    public void SwitchCameraType(VirtualLiveCameraType cameraType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B21;
        if (x22 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);

    B12:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B22;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnresolvedCall();
        if (x20 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B13:
        TailCall(Unresolved);
    }

    public Camera get_Camera()
    {
        return Result();
    }

    public VirtualLiveCameraType get_CameraType()
    {
        return Result();
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

    public Camera get_UICamera()
    {
        return Result();
    }

    public RenderTexture get_VLRenderTexture()
    {
        return Result();
    }

    public IVirtualLiveCamera get_VirtualLiveCamera()
    {
        return Result();
    }

    private void set_CameraType(VirtualLiveCameraType value)
    {
        return;
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_VirtualLiveCamera(IVirtualLiveCamera value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
