// Sekai.Ik.LookAtEyeSekai
namespace Sekai.Ik;

class LookAtEyeSekai
{
    public LookAtEyeSekai()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Quaternion CalcEyeRotation(Vector3 vec)
    {
        Ik.LookAtEyeSekai.GetYawPitch(/* … */);
        // fcmp s0, s4
        // fcmp s0, s6
        // fcmp s1, s4
        // fcmp s0, s6
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s1, s0
        // fcmp s1, s2
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, s2
        TailCall(UnityEngine.Quaternion.Internal_FromEulerRad);
    }

    private float CalcStepLookSpeed()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s11, s12
        if (ArmCondition.GE) goto B2;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s12
        return Result();

    B2:
        _ = UnityEngine.Time.deltaTime;
        return Result();
    }

    public override void EndLookAt(float speedLate = 1, float addTime = 0)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B5;

    B3:
        // fcmp s1, s0
        if (ArmCondition.EQ) goto B6;
        CallIndirect(x9);

    B5:

    B6:
        TailJumpIndirect(x3);
    }

    private Vector3 GetLookTargetPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        goto B6;
    }

    private Vector3 GetYawPitch(Quaternion q)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        TailCall(Sekai.Ik.LookAtEyeSekai.GetYawPitch);
    }

    private Vector3 GetYawPitch(Vector3 vec)
    {
        if (w8 == 0) goto B21;
        if (w8 == 0) goto B22;

    B2:
        // fcmp s3, s1
        if (ArmCondition.LE) goto B5;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        // fcmp s2, s1
        if (ArmCondition.MI) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B24;

    B12:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B15;
        if (w8 != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:

    B18:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B20;
        UnresolvedCall();

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B22:
        UnresolvedCall();
        goto B2;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        goto B12;
    }

    public bool IsIdle()
    {
        // cmp w8, #0
        return Result();
    }

    public bool IsLooking()
    {
        // cmp w8, #1
        return Result();
    }

    public void LateUpdate()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B13;
        if (x0 == 0) goto B15;
        goto B12;

    B5:
        Ik.LookAtEyeSekai.LookEndImpl(/* … */);
        if (w0 == 0) goto B10;
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        Ik.LookAtEyeSekai.UpdateGameObjectMode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B9:
        Ik.LookAtEyeSekai.GetLookTargetPosition(/* … */);
        Ik.LookAtEyeSekai.LookUpdateImpl(/* … */);

    B10:
        if (x0 == 0) goto B15;

    B12:
        Core.Streaming.EyeController.set_EyeMoveEnabled(/* … */);

    B13:
        return;

    B14:
        CallIndirect(x9);
        return;

    B15:
        UnresolvedCall();
    }

    private bool LookEndImpl()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s9
        if (ArmCondition.LT) goto B7;
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B11;
        Core.Streaming.EyeController.MoveEye(/* … */);
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.UIElements.Experimental.Easing.InOutSine(/* … */);
        UnityEngine.Quaternion.Slerp(/* … */);
        Ik.LookAtEyeSekai.SetEyeMove(/* … */);

    B10:
        // fcmp s8, s9
        return Result();

    B11:
        UnresolvedCall();
    }

    private void LookUpdateImpl(in Vector3 targetPosition)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        Ik.LookAtEyeSekai.GetYawPitch(/* … */);
        // fcmp s0, s4
        // fcmp s0, s6
        // fcmp s1, s4
        // fcmp s0, s6
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s1, s0
        // fcmp s1, s2
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, s2
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        _ = UnityEngine.Time.deltaTime;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.GT) goto B7;
        UnresolvedCall();
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B7;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B6;
        goto B7;

    B6:
        UnityEngine.Quaternion.Slerp(/* … */);

    B7:
        TailCall(Sekai.Ik.LookAtEyeSekai.SetEyeMove);

    B8:
        UnresolvedCall();
    }

    public void ResetLookSpeed()
    {
        return;
    }

    private void SetEyeMove(Quaternion rotation)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        Ik.LookAtEyeSekai.GetYawPitch(/* … */);
        // fcmp s0, s5
        // fcmp s0, s5
        // fcmp s1, s3
        // fcmp s0, s5
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B16;
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B13;

    B10:
        goto B16;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        // fcmp s10, s0
        if (ArmCondition.GT) goto B10;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Core.Streaming.EyeController.MoveEye);

    B18:
        UnresolvedCall();
    }

    public void Setup(in LookAtEyeSekai.SetupDescription desc)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Streaming.EyeController.set_EyeMoveEnabled);

    B2:
        UnresolvedCall();
    }

    public override void StartLookAt(WeakReference<GameObject> gameObject, Vector3 targetPositionOffset, float speedLate = 1, bool isContinue = false, float addTime = 0)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (w8 != 0) goto B3;
        if ((w20 & (1UL << 0)) != 0) goto B4;

    B3:

    B4:
        UnresolvedCall();
        CallIndirect(x9);
        if ((w20 & (1UL << 0)) != 0) goto B6;

    B6:
        TailJumpIndirect(x3);
    }

    private bool UpdateGameObjectMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;

    B4:
        return Result();

    B5:
        if (x0 == 0) goto B27;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B4;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B26;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        return Result();

    B15:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        // fcmp s10, s0
        if (ArmCondition.HI) goto B20;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B21;

    B20:

    B21:
        // fcmp s10, s0
        if (ArmCondition.GE) goto B23;
        goto B26;

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public override Vector2 get_EyeAngleLimit()
    {
        return Result();
    }

    public override Vector2 get_EyeAngleRate()
    {
        return Result();
    }

    public override bool get_EyeMoveEnabled()
    {
        return Result();
    }

    public override bool get_IsLookStart()
    {
        return Result();
    }

    public override float get_LookSpeedRate()
    {
        return Result();
    }

    public WeakReference<GameObject> get_LookTargetGameObject()
    {
        return Result();
    }

    public LookAtEyeSekai.LOOK_TARGET_TYPE get_LookTargetType()
    {
        return Result();
    }

    public override void set_EyeAngleLimit(Vector2 value)
    {
        return;
    }

    public override void set_EyeAngleRate(Vector2 value)
    {
        return;
    }

    public override void set_EyeMoveEnabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w19 == 0) goto B8;

    B7:
        return;

    B8:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B15;
        Core.Streaming.EyeController.MoveEye(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public override void set_IsLookStart(bool value)
    {
        return;
    }

    public override void set_LookSpeedRate(float value)
    {
        return;
    }

}
