// Sekai.Mysekai.BulkHarvestCameraState
namespace Sekai.Mysekai;

class BulkHarvestCameraState
{
    public BulkHarvestCameraState(FieldCamera camera)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        return Result();
    }

    private void ApplyLastAppliedPose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.set_position(/* … */);
        TailCall(UnityEngine.Transform.set_rotation);

    B7:
        UnresolvedCall();
    }

    private Vector3 GetAnchorPosition()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private static float GetYaw(Vector3 toCamera)
    {
        UnresolvedCall();
        return Result();
    }

    public void HoldLastAppliedPose()
    {
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.ApplyLastAppliedPose);
    }

    public void InheritPoseOnExit()
    {
        return;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.rotation;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public void OnExit()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s10, s0
        if (ArmCondition.MI) goto B11;
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        // fcmp s0, s1
        // fcmp s0, s2
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, s1
        // fcmp s10, s0

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnFollowTimelineUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        _ = UnityEngine.Transform.rotation;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s1, s0
        // fcmp s1, #0.0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B10;
        // fcmp s1, #0.0
        // fcmp s4, s0
        // fcmp s4, #0.0
        UnityEngine.Quaternion.Slerp(/* … */);

    B10:
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnHoldLastAppliedPoseUpdate()
    {
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.ApplyLastAppliedPose);
    }

    public override void OnPinch(float distance)
    {
        return;
    }

    private void OnReturnBlendUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnityEngine.Quaternion.LookRotation(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s15
        // fcmp s0, #0.0
        // fcmp s12, #0.0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // fcmp s8, s9
        // fcmp s8, #0.0
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Quaternion.Slerp(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);
        // fcmp s12, s9
        if (ArmCondition.GE) goto B12;
        return;

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B14:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.OnFollowTimelineUpdate);

    B4:
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.ApplyLastAppliedPose);

    B5:
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.OnReturnBlendUpdate);

    B6:
        return;
    }

    public override void ResetCameraSetting()
    {
        return;
    }

    public void StartReturnBlend()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.ApplyLastAppliedPose);
    }

}
