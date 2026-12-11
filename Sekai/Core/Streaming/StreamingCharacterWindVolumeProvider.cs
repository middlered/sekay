// Sekai.Core.Streaming.StreamingCharacterWindVolumeProvider
namespace Sekai.Core.Streaming;

class StreamingCharacterWindVolumeProvider
{
    static StreamingCharacterWindVolumeProvider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public StreamingCharacterWindVolumeProvider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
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

    public void Detach()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.Core.Streaming.StreamingCharacterWindVolumeProvider.SetSpringManager);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        TailCall(Sekai.Core.Streaming.StreamingCharacterWindVolumeProvider.SetSpringManager);

    B8:
        UnresolvedCall();
    }

    private Vector3 GetForceOnBone(SpringBone springBone, float timeStep)
    {
        Core.Streaming.StreamingCharacterWindVolumeProvider.GetMainWindForce(/* … */);
        if (x19 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private Vector3 GetMainWindForce(SpringBone springBone, float timeStep)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s1, s0
        if (ArmCondition.HI) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.LS) goto B21;

    B6:
        if (w8 == 0) goto B20;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B21;

    B8:
        // fcmp s0, s8
        // fcmp s0, #0.0
        if (w8 == 0) goto B29;
        // fcmp s13, s0
        if (ArmCondition.GT) goto B30;

    B10:
        if (w8 == 0) goto B31;

    B11:
        // fcmp s12, s0
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B32;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B24;
        goto B27;

    B20:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.HI) goto B8;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B28;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();
        // fcmp s13, s0
        if (ArmCondition.LE) goto B10;

    B30:
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B31:
        UnresolvedCall();
        goto B11;

    B32:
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
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B38;

    B4:
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B6:
        if (x1 == 0) goto B39;
        // cmp x8, x9
        if (ArmCondition.NE) goto B9;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B10;

    B9:
        Core.Streaming.StreamingCharacterWindVolumeProvider.SetSpringManager(/* … */);

    B10:
        if ((w9 & (1UL << 0)) == 0) goto B36;
        if (x8 == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        if (x9 == 0) goto B38;
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B39;
        // fcmp s10, #0.0
        if (ArmCondition.LS) goto B17;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        Core.Streaming.StreamingCharacterWindVolumeProvider.UpdateMainWindAxes(/* … */);
        Core.Streaming.StreamingCharacterWindVolumeProvider.UpdateAdditionalWindDirection(/* … */);
        if (x9 == 0) goto B39;
        if (x8 == 0) goto B39;
        goto B22;

    B20:
        // cmp w8, #0
        UTJ.SpringBone.SatisfyConstraintsAndComputeRotation(/* … */);

    B21:
        if (x8 == 0) goto B39;

    B22:
        // cmp x22, x9
        if (ArmCondition.GE) goto B38;
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        goto B27;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B27:
        if (x20 == 0) goto B39;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B21;
        Core.Streaming.StreamingCharacterWindVolumeProvider.GetMainWindForce(/* … */);
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.HS) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;

    B33:
        UTJ.SpringBone.UpdateSpring(/* … */);
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.LO) goto B20;

    B35:
        UnresolvedCall();

    B36:
        if (x8 == 0) goto B39;

    B38:
        return;

    B39:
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

    public void SetParams(in StreamingCharacterWindVolumeParams newParams)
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
        UnresolvedCall();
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
        TailCall(Sekai.Core.Streaming.StreamingCharacterWindVolumeProvider.CacheIsRootBones);

    B13:
        UnresolvedCall();
    }

    public void SetWindActive(bool active)
    {
        return;
    }

    private void UpdateAdditionalWindDirection()
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s2, s3
        if (ArmCondition.LE) goto B8;
        goto B11;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        return;
    }

    private void UpdateMainWindAxes()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        goto B6;

    B4:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.rotation;

    B6:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        return;

    B13:
        UnresolvedCall();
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

    public SpringManager get_TargetSpringManager()
    {
        return Result();
    }

}
