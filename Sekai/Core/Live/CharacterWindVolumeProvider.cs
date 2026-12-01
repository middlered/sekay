// Sekai.Core.Live.CharacterWindVolumeProvider
namespace Sekai.Core.Live;

class CharacterWindVolumeProvider
{
    static CharacterWindVolumeProvider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CharacterWindVolumeProvider()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float AddLooped(float currentValue, float deltaValue, float period)
    {
        // fcmp s0, s2
        // fcmp s0, #0.0
        return Result();
    }

    private void CacheIsRootBones()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B19;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B15;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B10:
        if (x8 == 0) goto B18;
        // cmp x22, x9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B18;
        System.String.EndsWith(/* … */);

    B15:
        if (x25 == 0) goto B18;
        // cmp x22, x8
        if (ArmCondition.HS) goto B21;
        if (x8 != 0) goto B5;

    B18:
        UnresolvedCall();

    B19:
        return;

    B20:
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private Vector3 GetForceOnBone(SpringBone springBone, float timeStep)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s1, s0
        if (ArmCondition.HI) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.LS) goto B23;

    B6:
        if (w9 == 0) goto B22;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B23;

    B8:
        // fcmp s0, s12
        // fcmp s0, #0.0
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.up;
        if (w8 == 0) goto B42;
        // fcmp s10, s0
        if (ArmCondition.GT) goto B43;

    B11:
        if (w8 == 0) goto B46;

    B12:
        // fcmp s9, s0
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B47;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B26;
        goto B29;

    B22:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.HI) goto B8;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B41;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // fcmp s2, s3
        if (ArmCondition.LE) goto B37;
        goto B40;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:

    B40:

    B41:
        return Result();

    B42:
        UnresolvedCall();
        // fcmp s10, s0
        if (ArmCondition.LE) goto B11;

    B43:
        // fcmp s0, s11
        // fcmp s0, #0.0
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        _ = UnityEngine.Transform.up;
        if (w8 != 0) goto B12;

    B46:
        UnresolvedCall();
        goto B12;

    B47:
        UnresolvedCall();
    }

    private float GetPositionalFactor(float x, float z, float positionalMultiplier)
    {
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsBoneCacheConsistent()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        // cmp w9, w8
        return Result();

    B3:
        return Result();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B25;
        if (x8 == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        if (x9 == 0) goto B27;
        _ = UnityEngine.Time.deltaTime;
        if (x20 == 0) goto B24;
        // fcmp s10, #0.0
        if (ArmCondition.LS) goto B13;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B24;

    B15:
        // cmp w21, w9
        if (ArmCondition.GE) goto B27;
        Core.Live.CharacterWindVolumeProvider.GetForceOnBone(/* … */);
        if (x8 == 0) goto B24;
        // cmp w21, w9
        if (ArmCondition.HS) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;

    B20:
        if (x20 == 0) goto B24;
        UTJ.SpringBone.UpdateSpring(/* … */);
        if (x8 == 0) goto B24;
        // cmp w21, w9
        if (ArmCondition.HS) goto B28;
        // cmp w8, #0
        UTJ.SpringBone.SatisfyConstraintsAndComputeRotation(/* … */);
        if (x8 != 0) goto B15;

    B24:
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B24;

    B27:
        return;

    B28:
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

    public void SetParams(in CharacterWindVolumeParams newParams)
    {
        return;
    }

    public void SetSpringManager(SpringManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        UnresolvedCall();
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        TailCall(Sekai.Core.Live.CharacterWindVolumeProvider.CacheIsRootBones);

    B13:
        UnresolvedCall();
    }

    public void SetWindActive(bool active)
    {
        return;
    }

    private void UpdatePhaseSpeedMultiplier(float timeStep)
    {
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B2;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        return;
    }

}
