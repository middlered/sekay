// Sekai.Ik.LookAtCore
namespace Sekai.Ik;

class LookAtCore
{
    public LookAtCore()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Quaternion CalcEyeRotation(Vector3 vec)
    {
        Ik.LookAtCore.GetYawPitch(/* … */);
        TailCall(UnityEngine.Quaternion.Internal_FromEulerRad);
    }

    private float CalcStepLookSpeed()
    {
        // fcmp s2, s9
        if (ArmCondition.GE) goto B2;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s9
        return Result();

    B2:
        _ = UnityEngine.Time.deltaTime;
        return Result();
    }

    public void EndLookAt(float speedLate = 1, float addTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        goto B13;

    B6:
        // fcmp s0, s9
        if (ArmCondition.NE) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        UnresolvedCall();

    B13:
        return;

    B10:
        UnresolvedCall();
    }

    private Vector3 GetLookTargetPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B13;

    B5:
        goto B46;

    B6:
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B55;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B13:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B15:
        if (w8 == 0) goto B37;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        goto B46;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B57;
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.forward;
        goto B46;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B57:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Quaternion.op_Multiply(/* … */);

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    private Vector3 GetYawPitch(Quaternion q)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        TailCall(Sekai.Ik.LookAtCore.GetYawPitch);
    }

    private Vector3 GetYawPitch(Vector3 vec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s3, s1
        if (ArmCondition.LE) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        // fcmp s2, s1
        if (ArmCondition.MI) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        // fcmp s0, s2
        if (ArmCondition.LE) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        goto B41;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:

    B41:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B20;
        UnresolvedCall();

    B20:
        return Result();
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
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        Ik.LookAtCore.UpdateGameObjectMode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        Ik.LookAtCore.GetLookTargetPosition(/* … */);
        Ik.LookAtCore.LookUpdateImpl(/* … */);

    B5:
        return;

    B6:
        Ik.LookAtCore.LookEndImpl(/* … */);
        if (w0 == 0) goto B5;
        return;

    B8:
        Ik.LookAtCore.EndLookAt(/* … */);
        return;
    }

    private bool LookEndImpl()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s9
        if (ArmCondition.LT) goto B11;
        if (x20 == 0) goto B17;
        UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.set_weight(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B17;
        Core.Model.MotionController.MoveEye(/* … */);
        goto B25;

    B11:
        UnityEngine.UIElements.Experimental.Easing.InOutSine(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.set_weight(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.UIElements.Experimental.Easing.InOutSine(/* … */);
        UnityEngine.Quaternion.Slerp(/* … */);
        Ik.LookAtCore.SetEyeMove(/* … */);

    B25:
        // fcmp s8, s9
        return Result();

    B17:
        UnresolvedCall();
    }

    private void LookUpdateImpl(in Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B175;
        UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.set_weight(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B166;
        if (w8 != 0) goto B182;
        if ((w8 & (1UL << 0)) == 0) goto B180;
        goto B181;

    B8:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B181;

    B180:
        UnresolvedCall();

    B181:
        UnityEngine.Quaternion.LookRotation(/* … */);

    B182:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B186;
        goto B187;

    B186:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

    B187:
        // fcmp s2, s12
        if (ArmCondition.GE) goto B189;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s12
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B190;

    B189:
        _ = UnityEngine.Time.deltaTime;
        if ((w8 & (1UL << 0)) != 0) goto B190;

    B26:
        UnresolvedCall();

    B190:
        UnityEngine.Quaternion.LookRotation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B191;
        UnresolvedCall();

    B191:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();

    B193:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B196;
        if ((w8 & (1UL << 0)) == 0) goto B199;
        goto B200;

    B196:
        if ((w8 & (1UL << 0)) != 0) goto B198;
        UnresolvedCall();

    B198:
        if ((w8 & (1UL << 0)) != 0) goto B200;

    B199:
        UnresolvedCall();

    B200:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B203;
        UnresolvedCall();

    B203:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B204;
        goto B45;

    B204:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:

    B45:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B207;
        UnresolvedCall();

    B207:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B209;
        goto B210;

    B209:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:

    B210:
        if (w8 == 0) goto B212;
        goto B213;

    B212:
        UnresolvedCall();
        // cmp w8, #0

    B213:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s1, s2
        // fcmp s1, s2
        if (w27 == 0) goto B215;
        UnresolvedCall();

    B215:
        // fcmp d0, d1
        if (ArmCondition.LE) goto B218;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B219;
        if ((w8 & (1UL << 0)) == 0) goto B78;
        goto B79;

    B218:
        goto B80;

    B219:
        if ((w8 & (1UL << 0)) != 0) goto B220;
        UnresolvedCall();

    B220:
        if ((w8 & (1UL << 0)) != 0) goto B79;

    B78:
        UnresolvedCall();

    B79:
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);

    B80:
        if (x0 == 0) goto B175;
        _ = UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.data;
        _ = UnityEngine.Animations.Rigging.MultiAimConstraintData.limits;
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B224;
        UnresolvedCall();

    B224:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B229;
        if (w8 == 0) goto B230;

    B227:
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B16:
        if (w8 == 0) goto B231;

    B228:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B232;
        goto B96;

    B229:
        UnresolvedCall();
        if (w8 != 0) goto B227;

    B230:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B228;

    B231:
        UnresolvedCall();
        goto B228;

    B232:
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();

    B95:

    B96:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        if (w8 != 0) goto B237;
        UnresolvedCall();

    B237:
        // fcmp s3, s1
        if (ArmCondition.LE) goto B240;
        if ((w8 & (1UL << 0)) != 0) goto B242;
        UnresolvedCall();
        goto B242;

    B240:
        if ((w8 & (1UL << 0)) != 0) goto B241;
        UnresolvedCall();

    B241:

    B242:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B252;
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();

    B247:
        if (w8 != 0) goto B249;
        UnresolvedCall();

    B249:
        // fcmp s3, s1
        if (ArmCondition.LE) goto B251;
        goto B252;

    B251:
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();

    B105:

    B252:
        if (w8 != 0) goto B254;
        UnresolvedCall();

    B254:
        UnresolvedCall();
        // fcmp d0, d1
        if (ArmCondition.LE) goto B259;
        // fcmp s0, s1
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B131;
        UnresolvedCall();

    B131:
        UnityEngine.Quaternion.LookRotation(/* … */);
        goto B260;

    B259:

    B260:
        // fcmp s0, s2
        if (ArmCondition.LE) goto B138;
        // fcmp s1, s0
        if (ArmCondition.LS) goto B139;

    B135:
        // fcmp s1, s8
        if (ArmCondition.PL) goto B140;

    B136:
        if (x0 != 0) goto B141;
        goto B175;

    B138:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.HI) goto B135;

    B139:
        // fcmp s1, s8
        if (ArmCondition.MI) goto B136;

    B140:
        UnityEngine.Quaternion.Slerp(/* … */);
        if (x0 == 0) goto B175;

    B141:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B262;
        UnresolvedCall();

    B262:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x22 == 0) goto B175;
        UnityEngine.Transform.set_position(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B151;
        if (w8 != 0) goto B266;
        if ((w8 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();

    B150:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        goto B157;

    B151:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.parent;
        if ((w8 & (1UL << 0)) != 0) goto B265;
        UnresolvedCall();

    B265:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x22 == 0) goto B175;
        UnityEngine.Transform.InverseTransformVector(/* … */);

    B157:

    B266:
        // cmp w8, #1
        if (ArmCondition.NE) goto B165;
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        Ik.LookAtCore.GetYawPitch(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B174;
        UnresolvedCall();
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B174;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B173;
        goto B174;

    B165:
        return;

    B166:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B175;
        UnityEngine.Transform.TransformVector(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B180;
        goto B181;

    B173:
        UnityEngine.Quaternion.Slerp(/* … */);

    B174:
        TailCall(Sekai.Ik.LookAtCore.SetEyeMove);

    B175:
        UnresolvedCall();
    }

    public void ResetLookSpeed()
    {
        return;
    }

    private void SetEyeMove(Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        Ik.LookAtCore.GetYawPitch(/* … */);
        // fcmp s0, s5
        // fcmp s0, s5
        // fcmp s1, s3
        // fcmp s0, s5
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B24;

    B10:
        goto B16;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        // fcmp s10, s0
        if (ArmCondition.GT) goto B10;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Core.Model.MotionController.MoveEye);

    B18:
        UnresolvedCall();
    }

    public void Setup(in LookAtCore.SetupDescription desc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Animations.Rigging.RigConstraint<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType, object>.set_weight);

    B4:
        UnresolvedCall();
    }

    public void SetupEyeMove(MotionController motionController)
    {
        TailCall(Unresolved);
    }

    public void StartLookAt(in Vector3 pos, float speedLate = 1, bool isContinue = false, float addTime = 0)
    {
        if ((w2 & (1UL << 0)) != 0) goto B2;

    B2:
        return;
    }

    public void StartLookAtByAngle(in Vector2 angle, float speedLate = 1, bool isContinue = false, float addTime = 0)
    {
        if ((w2 & (1UL << 0)) != 0) goto B2;

    B2:
        return;
    }

    public void StartLookAtByGameObject(WeakReference<GameObject> gameObject, float speedLate = 1, bool isContinue = false, float addTime = 0)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (w20 == 0) goto B3;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;

    B3:

    B4:
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B6;

    B6:
        return;
    }

    private bool UpdateGameObjectMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B27;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B10;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B7;

    B10:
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

    public bool get_EyeMoveEnabled()
    {
        return Result();
    }

    public float get_LookSpeedLate()
    {
        return Result();
    }

    public Vector2 get_LookTargetAngle()
    {
        return Result();
    }

    public WeakReference<GameObject> get_LookTargetGameObject()
    {
        return Result();
    }

    public Vector3 get_LookTargetPos()
    {
        return Result();
    }

    public LookAtCore.LOOK_TARGET_TYPE get_LookTargetType()
    {
        return Result();
    }

    public void set_EyeMoveEnabled(bool value)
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B15;
        Core.Model.MotionController.MoveEye(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        return;

    B15:
        UnresolvedCall();
    }

    private void set_LookSpeedLate(float value)
    {
        return;
    }

}
