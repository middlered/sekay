// Sekai.Mysekai.SiteEnvironmentEditCameraState
namespace Sekai.Mysekai;

class SiteEnvironmentEditCameraState
{
    public SiteEnvironmentEditCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraStateBase>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    private Direction GetNextDirection()
    {
        // cmp w8, #4
        return Result();
    }

    private float GetRotationY()
    {
        // cmp x8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return Result();
    }

    private void OnChangeLookCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        Mysekai.FieldCameraStateBase.DoTweenRotate(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        Mysekai.FieldCameraStateBase.MoveLookAt(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.ClampCameraLookAtToFloorBounds);

    B4:
        UnresolvedCall();
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        _ = Mysekai.FieldCamera.PrevState;
        // cmp w0, #2
        if (ArmCondition.NE) goto B27;
        if (x9 == 0) goto B16;
        if (x10 == 0) goto B16;
        if (x8 == 0) goto B16;
        goto B28;

    B27:
        if (x9 == 0) goto B16;

    B28:
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B16;
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B16:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    private void OnLayoutAction(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp w11, w10
        if (ArmCondition.LO) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        // cmp w8, #0xe
        if (ArmCondition.NE) goto B7;
        Mysekai.SiteEnvironmentEditCameraState.OnChangeLookCamera(/* … */);

    B7:
        // cmp w8, #0xd
        if (ArmCondition.NE) goto B10;
        // cmp w9, #3
        if (ArmCondition.HI) goto B11;
        goto B12;

    B10:
        return;

    B11:

    B12:
        if (x8 == 0) goto B14;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenRotate);

    B14:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        TailCall(Sekai.Mysekai.FieldCameraStateBase.AddDistance);

    B11:
        UnresolvedCall();
    }

    private void OnRotateCamera()
    {
        // cmp w9, #3
        if (ArmCondition.HI) goto B2;
        goto B3;

    B2:

    B3:
        if (x8 == 0) goto B9;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenRotate);

    B9:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B6;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.LookAt);

    B6:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
