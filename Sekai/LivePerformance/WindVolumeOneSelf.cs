// Sekai.LivePerformance.WindVolumeOneSelf
namespace Sekai.LivePerformance;

class WindVolumeOneSelf
{
    static WindVolumeOneSelf()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public WindVolumeOneSelf()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float AddPeriodically(float currentValue, float deltaValue, float period)
    {
        // fcmp s0, s2
        if (ArmCondition.LT) goto B2;

    B1:
        // fcmp s0, s2
        if (ArmCondition.GE) goto B1;

    B2:
        return Result();
    }

    private Vector3 GetForceOnBone(SpringBone springBone)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s13, s0
        if (ArmCondition.HI) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s13, s0
        if (ArmCondition.LS) goto B30;

    B6:
        if (w9 == 0) goto B29;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B30;

    B8:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s15, s14
        if (ArmCondition.LT) goto B10;

    B9:
        // fcmp s15, s14
        if (ArmCondition.GE) goto B9;

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.up;
        // fcmp s2, s3
        if (ArmCondition.LE) goto B17;
        // fcmp s11, s12
        if (ArmCondition.LT) goto B14;

    B13:
        // fcmp s11, s12
        if (ArmCondition.GE) goto B13;

    B14:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnresolvedCall();
        _ = UnityEngine.Transform.up;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        // fcmp s9, s0
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B49;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Transform.forward;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B33;
        goto B36;

    B29:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.HI) goto B8;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        goto B46;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:

    B36:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w8 == 0) goto B47;
        if (w8 == 0) goto B48;

    B40:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B42;
        goto B45;

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B48:
        UnresolvedCall();
        goto B40;

    B49:
        UnresolvedCall();
    }

    private float GetPositionalFactor(float x, float y, float positionalMultiplier)
    {
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (w9 == 0) goto B12;
        if (x8 == 0) goto B26;
        if (x21 == 0) goto B14;
        // cmp w8, #0
        if (ArmCondition.LE) goto B15;
        // cmp w8, #1
        if (ArmCondition.GE) goto B16;
        goto B14;

    B12:
        if (x8 == 0) goto B26;

    B14:
        return;

    B15:
        _ = UnityEngine.Time.deltaTime;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B16:
        goto B19;

    B17:

    B18:
        UTJ.SpringBone.SatisfyConstraintsAndComputeRotation(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B14;

    B19:
        if (x8 == 0) goto B26;
        LivePerformance.WindVolumeOneSelf.GetForceOnBone(/* … */);
        if (x20 == 0) goto B26;
        UTJ.SpringBone.UpdateSpring(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w22, w9
        if (ArmCondition.HS) goto B27;
        if (w8 != 0) goto B17;
        goto B18;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public SpringManager get_SpringManager()
    {
        return Result();
    }

    public void set_SpringManager(SpringManager value)
    {
        TailCall(Unresolved);
    }

}
