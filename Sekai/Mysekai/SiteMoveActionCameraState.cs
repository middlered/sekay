// Sekai.Mysekai.SiteMoveActionCameraState
namespace Sekai.Mysekai;

class SiteMoveActionCameraState
{
    public SiteMoveActionCameraState(FieldCamera camera)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        return Result();
    }

    private GameObject GetFollowTarget(SiteMoveActionCameraState.PlayerRoot root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (w19 == 0) goto B17;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w19, #2
        if (ArmCondition.NE) goto B13;
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 != 0) goto B20;
        goto B21;

    B13:
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B20;
        goto B21;

    B17:
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;

    B20:
        TailCall(UnityEngine.Component.get_gameObject);

    B21:
        UnresolvedCall();
    }

    public float InQuad(float t)
    {
        return Result();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        Mysekai.SiteMoveActionCameraState.GetFollowTarget(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B8:
        if (w8 == 0) goto B10;

    B9:
        return;

    B10:
        if (x20 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // fcmp s1, s0
        // fcmp s1, #0.0
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B16:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public override void OnPinch(float distance)
    {
        return;
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SiteMoveActionCameraState.GetFollowTarget(/* … */);
        Mysekai.SiteMoveActionCameraState.GetFollowTarget(/* … */);
        Mysekai.SiteMoveActionCameraState.GetFollowTarget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        if (x0 == 0) goto B84;
        Mysekai.PlayerAvatarPresenter.GetCurrentAnimationName(/* … */);
        System.String.op_Equality(/* … */);
        if (w25 == 0) goto B8;
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x8 == 0) goto B84;
        if (x20 != 0) goto B16;
        goto B84;

    B8:
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B84;
        if (x0 == 0) goto B84;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B84;
        if (x20 == 0) goto B84;

    B16:
        if (x22 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x8 != 0) goto B67;
        goto B84;

    B20:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x8 != 0) goto B62;
        goto B84;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B84;
        if (x20 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 != 0) goto B67;
        goto B84;

    B31:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Time.deltaTime;
        UnityEngine.Vector3.SmoothDamp(/* … */);
        if (x21 == 0) goto B84;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 != 0) goto B63;
        goto B84;

    B42:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B84;
        if (x20 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 != 0) goto B67;
        goto B84;

    B50:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;

    B52:
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x22 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B84;

    B62:
        if (x20 == 0) goto B84;

    B63:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B84;

    B66:
        if (x8 == 0) goto B84;

    B67:
        if (x0 == 0) goto B84;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B84;
        if (x0 == 0) goto B84;
        TailCall(UnityEngine.Transform.LookAt);

    B71:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;

    B73:
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B84;
        if (x20 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        // fcmp s2, s1
        if (x9 == 0) goto B84;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B95;
        goto B95;

    B82:
        if (x0 == 0) goto B84;

    B95:
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 != 0) goto B67;

    B84:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
