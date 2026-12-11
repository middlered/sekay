// Sekai.Core.Streaming.FollowingEffectBehaviour
namespace Sekai.Core.Streaming;

class FollowingEffectBehaviour
{
    static FollowingEffectBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public FollowingEffectBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private static ParticleSystem.MinMaxGradient ApplyAlphaToGradient(ParticleSystem.MinMaxGradient original, float alpha)
    {
        // fcmp s8, s0
        if (ArmCondition.GE) goto B4;
        _ = UnityEngine.ParticleSystem.MinMaxGradient.mode;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        if (w0 != 0) goto B4;
        _ = UnityEngine.ParticleSystem.MinMaxGradient.color;
        TailCall(UnityEngine.ParticleSystem.MinMaxGradient..ctor);

    B4:
        return Result();

    B5:
        _ = UnityEngine.ParticleSystem.MinMaxGradient.colorMin;
        _ = UnityEngine.ParticleSystem.MinMaxGradient.colorMax;
        TailCall(UnityEngine.ParticleSystem.MinMaxGradient..ctor);
    }

    private void ApplyColorAdjustment()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s3, s0
        // fcmp s1, s2
        if (ArmCondition.PL) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s2, s0
        // fcmp s3, s2
        if (ArmCondition.PL) goto B12;
        // fcmp s3, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B12;

    B11:
        return;

    B12:
        if (x8 != 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B29;
        goto B18;

    B16:
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B17:
        if (x8 == 0) goto B29;

    B18:
        // cmp x22, x9
        if (ArmCondition.GE) goto B11;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        goto B23;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B23:
        if (x20 == 0) goto B29;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x21 == 0) goto B29;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 != 0) goto B16;

    B29:
        UnresolvedCall();
    }

    public void ApplyFadeAlpha(float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // fcmp s9, s0
        // fcmp s9, #0.0
        // fcmp s8, s0
        if (ArmCondition.MI) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s9, s2
        // fcmp s9, #0.0
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B9;

    B8:
        return;

    B9:
        if (x8 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B24;
        goto B14;

    B13:
        if (x8 == 0) goto B24;

    B14:
        // cmp x22, x9
        if (ArmCondition.GE) goto B8;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B19:
        if (x20 == 0) goto B24;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B24;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        goto B13;

    B24:
        UnresolvedCall();
    }

    private void ApplyFixedStartingPointAim()
    {
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        // cmp w8, #3
        if (ArmCondition.NE) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B20;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B12;

    B12:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Quaternion.LookRotation(/* … */);
        goto B19;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        UnityEngine.Quaternion.op_Multiply(/* … */);

    B20:
        // cmp w8, #3
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        goto B27;

    B24:
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;

    B27:
        // fcmp s14, s0
        if (ArmCondition.LS) goto B35;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B33:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B38;

    B34:
        goto B41;

    B35:
        return;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B37:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B34;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:

    B41:
        UnityEngine.Quaternion.FromToRotation(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B43;
        TailCall(UnityEngine.Transform.set_rotation);

    B43:
        UnresolvedCall();
    }

    private void ApplyFixedStartingPointTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_localRotation);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.rotation;

    B17:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_rotation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x20 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_position);

    B24:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_localPosition);

    B27:
        UnresolvedCall();
    }

    private void ApplyFollowTargetVisibility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B16;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B16:
        return;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        Core.Streaming.FollowingEffectBehaviour.ClearParticles(/* … */);

    B26:
        if (x8 == 0) goto B54;
        if ((w20 & (1UL << 0)) == 0) goto B43;
        goto B32;

    B29:
        if (x0 == 0) goto B54;

    B30:
        UnityEngine.Renderer.set_enabled(/* … */);

    B31:
        if (x8 == 0) goto B54;

    B32:
        // cmp x20, x9
        if (ArmCondition.GE) goto B16;
        if (w9 == 0) goto B36;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        goto B37;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B37:
        if (x8 == 0) goto B54;
        // cmp x20, x9
        if (ArmCondition.HS) goto B55;
        if (x9 == 0) goto B29;
        // cmp x20, x10
        if (ArmCondition.GE) goto B29;
        if (x0 != 0) goto B30;
        goto B54;

    B43:
        goto B46;

    B44:
        UnityEngine.Renderer.set_enabled(/* … */);

    B45:
        if (x8 == 0) goto B54;

    B46:
        // cmp x21, x9
        if (ArmCondition.GE) goto B16;
        if (w9 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        goto B51;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B51:
        if (x8 == 0) goto B54;
        // cmp x21, x9
        if (ArmCondition.HS) goto B55;
        if (x0 != 0) goto B44;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    private void ApplyFollowTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        TailCall(Sekai.Core.Streaming.FollowingEffectBehaviour.ApplyPlayerFollowTransform);

    B12:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.rotation;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_rotation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;

    B17:
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x20 == 0) goto B29;
        TailCall(UnityEngine.Transform.set_position);

    B21:
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.rotation;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;

    B26:
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.Transform.set_localPosition);

    B29:
        UnresolvedCall();
    }

    public void ApplyMixedAlpha(float mixedAlpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B27;
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B11;

    B24:
        Core.Streaming.FollowingEffectBehaviour.ApplyAlphaToGradient(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startColor(/* … */);

    B10:
        // cmp x22, x8
        if (ArmCondition.GE) goto B27;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B15:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x20 == 0) goto B20;
        _ = UnityEngine.ParticleSystem.main;
        if (w8 != 0) goto B24;
        UnresolvedCall();
        goto B24;

    B27:
        return;

    B20:
        UnresolvedCall();
    }

    private void ApplyPlayerFollowTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B17;

    B17:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Quaternion.LookRotation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B21:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 != 0) goto B31;
        goto B42;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B26:
        if (w8 == 0) goto B29;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 != 0) goto B31;
        goto B42;

    B29:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 == 0) goto B42;

    B31:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B42;
        UnityEngine.Transform.set_rotation(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        UnityEngine.Quaternion.op_Multiply(/* … */);

    B36:
        if (x0 == 0) goto B42;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B42;
        TailCall(UnityEngine.Transform.set_position);

    B39:
        if (x0 == 0) goto B42;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B42;
        TailCall(UnityEngine.Transform.set_localPosition);

    B42:
        UnresolvedCall();
    }

    private void CacheOriginalRendererEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B18;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x8 == 0) goto B17;
        // cmp x22, x9
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.enabled;

    B14:
        if (x24 == 0) goto B17;
        // cmp x22, x8
        if (ArmCondition.HS) goto B29;
        if (x8 != 0) goto B5;

    B17:
        UnresolvedCall();

    B18:
        return;

    B19:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B21:
        if (w8 == 0) goto B27;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B29:
        UnresolvedCall();
    }

    private void ClearParticles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x23, x9
        if (ArmCondition.GE) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Clear(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void ClearRendererProperties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp x23, x9
        if (ArmCondition.GE) goto B16;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x8 == 0) goto B17;
        // cmp x23, x9
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B17;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        goto B5;

    B15:
        return;

    B16:
        TailCall(Unresolved);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private static ParticleSystem[] CollectSelfDrivenParticleSystems(ParticleSystem[] all, HashSet<ParticleSystem> subEmitters)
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

    B2:
        if (x19 == 0) goto B22;
        if (x20 == 0) goto B28;
        if (w8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        if (x21 == 0) goto B16;
        goto B9;

    B8:
        // cmp x24, x8
        if (ArmCondition.GE) goto B29;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B15:
        // cmp x24, x8
        if (ArmCondition.GE) goto B29;

    B16:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        goto B20;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B20:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B15;
        goto B35;

    B22:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B24:
        if (w8 == 0) goto B33;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        return Result();

    B29:
        if (x21 == 0) goto B35;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B35:
        UnresolvedCall();
    }

    private static HashSet<ParticleSystem> CollectSubEmitterSystems(ParticleSystem[] all)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        if (x20 == 0) goto B20;
        goto B7;

    B6:
        // cmp x24, x8
        if (ArmCondition.GE) goto B34;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        if (x21 == 0) goto B35;
        _ = UnityEngine.ParticleSystem.subEmitters;
        _ = UnityEngine.ParticleSystem.SubEmittersModule.subEmittersCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;
        goto B15;

    B14:
        _ = UnityEngine.ParticleSystem.SubEmittersModule.subEmittersCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B6;

    B15:
        UnityEngine.ParticleSystem.SubEmittersModule.GetSubEmitterSystem(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B19:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B14;

    B20:
        goto B22;

    B21:
        // cmp x22, x8
        if (ArmCondition.GE) goto B34;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B26:
        if (x21 == 0) goto B35;
        _ = UnityEngine.ParticleSystem.subEmitters;
        _ = UnityEngine.ParticleSystem.SubEmittersModule.subEmittersCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B21;

    B29:
        UnityEngine.ParticleSystem.SubEmittersModule.GetSubEmitterSystem(/* … */);
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        _ = UnityEngine.ParticleSystem.SubEmittersModule.subEmittersCount;
        // cmp w21, w0
        if (ArmCondition.LT) goto B29;
        goto B21;

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    private bool GetOriginalRendererEnabled(int index)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LE) goto B4;
        if (ArmCondition.LS) goto B5;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnBeginFrameRendering(ScriptableRenderContext context, Camera[] cameras)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B7;

    B6:
        _ = UnityEngine.Time.frameCount;
        // cmp w20, w0
        if (ArmCondition.NE) goto B8;

    B7:
        return;

    B8:
        _ = UnityEngine.Time.frameCount;
        TailCall(Sekai.Core.Streaming.FollowingEffectBehaviour.UpdateFollowTransform);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        Core.Streaming.FollowingEffectBehaviour.UnsubscribeFrameRendering(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B8;

    B7:
        return;

    B8:
        Core.Streaming.FollowingEffectBehaviour.RestoreOriginalGradients(/* … */);
        Core.Streaming.FollowingEffectBehaviour.ResetFollowTargetVisibility(/* … */);
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B12;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        goto B27;

    B12:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B13:
        if (x8 == 0) goto B7;
        goto B16;

    B15:
        if (x8 == 0) goto B32;

    B16:
        // cmp x21, x9
        if (ArmCondition.GE) goto B7;
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x20 == 0) goto B32;
        UnityEngine.ParticleSystem.Stop(/* … */);
        goto B15;

    B25:
        if (x20 == 0) goto B32;
        UnityEngine.ParticleSystem.Stop(/* … */);
        goto B15;

    B27:
        if (x8 == 0) goto B32;

    B29:
        // cmp w20, w9
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B32;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 != 0) goto B29;

    B32:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B63;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;

    B6:
        Core.Streaming.FollowingEffectBehaviour.SubscribeFrameRendering(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B22;
        if (x8 == 0) goto B60;
        goto B13;

    B12:
        if (x8 == 0) goto B60;

    B13:
        // cmp x21, x9
        if (ArmCondition.GE) goto B22;
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B18;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B18:
        if (x8 == 0) goto B60;
        // cmp x21, x9
        if (ArmCondition.HS) goto B73;
        if (x0 == 0) goto B60;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        goto B12;

    B22:
        Core.Streaming.FollowingEffectBehaviour.TryResolveFollowTarget(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B60;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B48;
        Core.Streaming.FollowingEffectBehaviour.ApplyFixedStartingPointTransform(/* … */);
        if (w8 == 0) goto B51;

    B26:
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B52;

    B27:
        if (x8 == 0) goto B62;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B41;
        goto B32;

    B30:
        UnityEngine.ParticleSystem.Simulate(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);

    B31:
        if (x8 == 0) goto B60;

    B32:
        // cmp x21, x9
        if (ArmCondition.GE) goto B62;
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        goto B37;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B37:
        if (x20 != 0) goto B30;
        goto B60;

    B39:
        UnityEngine.ParticleSystem.Play(/* … */);

    B40:
        if (x8 == 0) goto B60;

    B41:
        // cmp x21, x9
        if (ArmCondition.GE) goto B62;
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        goto B46;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;

    B46:
        if (x20 != 0) goto B39;
        goto B60;

    B48:
        if (w8 == 0) goto B64;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;

    B50:
        Core.Streaming.FollowingEffectBehaviour.ApplyFollowTransform(/* … */);
        if (w8 != 0) goto B26;

    B51:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B52:
        if (x8 == 0) goto B62;
        goto B56;

    B54:
        if (x0 == 0) goto B60;

    B55:
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 == 0) goto B60;

    B56:
        // cmp w20, w9
        if (ArmCondition.GE) goto B61;
        if (x9 == 0) goto B54;
        // cmp w20, w10
        if (ArmCondition.GE) goto B54;
        if (x0 != 0) goto B55;

    B60:
        UnresolvedCall();

    B61:

    B62:
        Core.Streaming.FollowingEffectBehaviour.ApplyFollowTargetVisibility(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;

    B65:
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B60;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x0 == 0) goto B60;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (w8 != 0) goto B26;
        goto B51;

    B73:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnGraphStart);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        Core.Streaming.FollowingEffectBehaviour.UnsubscribeFrameRendering(/* … */);
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        Core.Streaming.FollowingEffectBehaviour.RestoreOriginalGradients(/* … */);
        Core.Streaming.FollowingEffectBehaviour.ClearRendererProperties(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B7;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B33;

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B34;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B13;
        goto B22;

    B12:
        if (x8 == 0) goto B34;

    B13:
        // cmp x25, x9
        if (ArmCondition.GE) goto B32;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B18;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B18:
        if (x24 == 0) goto B34;
        UnityEngine.ParticleSystem.Simulate(/* … */);
        goto B12;

    B20:
        UnityEngine.ParticleSystem.Simulate(/* … */);

    B21:
        if (x8 == 0) goto B34;

    B22:
        // cmp x25, x9
        if (ArmCondition.GE) goto B32;
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        goto B27;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B27:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B30;
        if (x24 == 0) goto B34;
        goto B20;

    B30:
        if (x24 == 0) goto B34;
        goto B20;

    B32:

    B33:
        Core.Streaming.FollowingEffectBehaviour.UpdateFollowTransform(/* … */);
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    private void ResetFollowTargetVisibility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w20 != 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B14;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B15;
        goto B31;

    B14:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B31;

    B15:
        if (x8 == 0) goto B31;
        goto B20;

    B17:
        if (x0 == 0) goto B30;

    B18:
        UnityEngine.Renderer.set_enabled(/* … */);

    B19:
        if (x8 == 0) goto B30;

    B20:
        // cmp x21, x9
        if (ArmCondition.GE) goto B31;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B25:
        if (x8 == 0) goto B30;
        // cmp x21, x9
        if (ArmCondition.HS) goto B32;
        if (x9 == 0) goto B17;
        // cmp x21, x10
        if (ArmCondition.GE) goto B17;
        if (x0 != 0) goto B18;

    B30:
        UnresolvedCall();

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private void RestoreOriginalGradients()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B7;

    B6:
        // cmp x22, x8
        if (ArmCondition.GE) goto B15;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x20 == 0) goto B17;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_startColor(/* … */);
        goto B6;

    B15:

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void SetEffectInstance(GameObject instance)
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

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B56;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B6:
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Core.Streaming.FollowingEffectBehaviour.CacheOriginalRendererEnabled(/* … */);
        Core.Streaming.FollowingEffectBehaviour.ApplyColorAdjustment(/* … */);
        if (x22 == 0) goto B56;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        Core.Streaming.FollowingEffectBehaviour.CollectSubEmitterSystems(/* … */);
        UnresolvedCall();
        Core.Streaming.FollowingEffectBehaviour.CollectSelfDrivenParticleSystems(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B15;

    B13:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        // cmp x28, x8
        if (ArmCondition.GE) goto B22;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B19:
        if (x24 == 0) goto B21;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.startColor;
        if (x25 != 0) goto B13;

    B21:
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B29;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B28;
        if (w9 == 0) goto B57;
        goto B29;

    B28:

    B29:
        UnresolvedCall();
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;
        goto B35;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B33:
        if (x0 == 0) goto B21;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B35:
        if (x8 == 0) goto B21;
        goto B38;

    B37:
        if (x8 == 0) goto B21;

    B38:
        // cmp x24, x9
        if (ArmCondition.GE) goto B54;
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B43;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B43:
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (x23 != 0) goto B52;
        goto B21;

    B46:
        if (x23 == 0) goto B21;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B51;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B52;

    B51:
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);

    B52:
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B37;
        goto B37;

    B54:
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);

    B56:
        return;

    B57:
        UnresolvedCall();
    }

    public void SetFollowTarget(Transform followTarget)
    {
        TailCall(Unresolved);
    }

    public void SetFollowTargetResolver(Func<Transform> resolver)
    {
        TailCall(Unresolved);
    }

    private void SubscribeFrameRendering()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.RenderPipelineManager.add_beginFrameRendering(/* … */);
        return;
    }

    private void TryResolveFollowTarget(bool isForced)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if ((w21 & (1UL << 0)) == 0) goto B11;

    B9:
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        return;

    B11:
        // fcmp s1, #0.0
        if (ArmCondition.LT) goto B9;
        // fcmp s1, s2
        if (ArmCondition.MI) goto B6;
        goto B9;

    B14:
        UnresolvedCall();
    }

    private void UnsubscribeFrameRendering()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.RenderPipelineManager.remove_beginFrameRendering(/* … */);
        return;
    }

    private void UpdateFollowTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Core.Streaming.FollowingEffectBehaviour.TryResolveFollowTarget(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B8:
        TailCall(Sekai.Core.Streaming.FollowingEffectBehaviour.ApplyFollowTargetVisibility);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        Core.Streaming.FollowingEffectBehaviour.ApplyFixedStartingPointAim(/* … */);
        TailCall(Sekai.Core.Streaming.FollowingEffectBehaviour.ApplyFollowTargetVisibility);

    B12:
        Core.Streaming.FollowingEffectBehaviour.ApplyFollowTransform(/* … */);
        TailCall(Sekai.Core.Streaming.FollowingEffectBehaviour.ApplyFollowTargetVisibility);
    }

    public bool get_HasFadeOut()
    {
        return Result();
    }

    public Action get_OnDestroy()
    {
        return Result();
    }

    public void set_HasFadeOut(bool value)
    {
        return;
    }

    public void set_OnDestroy(Action value)
    {
        TailCall(Unresolved);
    }

}
