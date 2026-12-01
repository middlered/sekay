// Sekai.Mysekai.FieldCameraManager
namespace Sekai.Mysekai;

class FieldCameraManager
{
    public FieldCameraManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    private void OnReceiveDragGesture(GestureEventData eventData)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B14;

    B13:
        return;

    B14:
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnReceiveDuoDragGesture(GestureEventData eventData)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B14;

    B13:
        return;

    B14:
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnReceiveGesture(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x1 == 0) goto B18;
        // cmp w11, w10
        if (ArmCondition.LO) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B17;
        TailCall(Sekai.Mysekai.FieldCameraManager.OnReceiveDragGesture);

    B23:
        TailCall(Sekai.Mysekai.FieldCameraManager.OnReceiveDuoDragGesture);

    B24:
        TailCall(Sekai.Mysekai.FieldCameraManager.OnReceivePinchGesture);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnReceivePinchGesture(GestureEventData eventData)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B14;

    B13:
        return;

    B14:
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void RegisterParent(Transform parent)
    {
        TailCall(Unresolved);
    }

    public void ResetAll()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Camera.set_nearClipPlane(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B8:
        UnresolvedCall();
    }

    public void ResetFarClipPlane()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B3:
        UnresolvedCall();
    }

    public void ResetNearClipPlane()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.set_nearClipPlane);

    B3:
        UnresolvedCall();
    }

    public void ResetParent()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.SetParent);

    B4:
        UnresolvedCall();
    }

    public void SetFarClipPlane(float farClipPlane)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B3:
        UnresolvedCall();
    }

    public void SetNearClipPlane(float nearClipPlane)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.set_nearClipPlane);

    B3:
        UnresolvedCall();
    }

    public void SetRenderer(MysekaiRendererType rendererType)
    {
        // cmp w1, #2
        if (ArmCondition.HS) goto B5;
        if (x8 == 0) goto B4;
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (x0 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<bool> SetupFieldCamera()
    {
        // Async MoveNext: 1352 bytes, 68 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiFieldCameraAssetBundleName x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiFieldCameraAssetName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.FieldCamera.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData x1
        // Generated implementations: 2, 1444 bytes total.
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

    public FieldCamera get_FieldCamera()
    {
        return Result();
    }

    public FieldCameraEffectController get_FieldCameraEffectController()
    {
        return Result();
    }

    public Transform get_Parent()
    {
        return Result();
    }

    public Camera get_View()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Parent(Transform value)
    {
        TailCall(Unresolved);
    }

}
