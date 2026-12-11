// Sekai.Core.Streaming.UniqueEffectBehaviour
namespace Sekai.Core.Streaming;

class UniqueEffectBehaviour
{
    static UniqueEffectBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public UniqueEffectBehaviour()
    {
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
        UnresolvedCall();
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ApplyMaterialProperties(float clipTime, float clipDuration, Nullable<AlphaFadeMode> fadeMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s3, s0
        // fcmp s1, s2
        if (ArmCondition.PL) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s2, s0
        // fcmp s3, s2
        if (ArmCondition.PL) goto B21;
        // fcmp s3, s0
        // fcmp s1, s0
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (w22 == 0) goto B17;
        if (w23 != 0) goto B17;

    B16:
        return;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (x8 == 0) goto B24;

    B19:
        Core.Streaming.UniqueEffectBehaviour.CalculateAlphaFromTime(/* … */);
        if (x8 != 0) goto B52;
        goto B49;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        goto B13;

    B23:
        UnresolvedCall();
        if (x8 != 0) goto B19;

    B24:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        Core.Streaming.UniqueEffectBehaviour.CalculateAlphaFromTime(/* … */);
        if (x8 == 0) goto B49;

    B52:
        goto B53;

    B26:
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B27:
        if (x8 == 0) goto B49;

    B53:
        // cmp x27, x9
        if (ArmCondition.GE) goto B16;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        goto B33;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B33:
        if (x8 == 0) goto B49;
        // cmp x27, x9
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B49;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B41;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x21 == 0) goto B49;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B41:
        if (w23 == 0) goto B46;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x21 == 0) goto B49;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B46:
        if (x8 == 0) goto B49;
        // cmp x27, x9
        if (ArmCondition.HS) goto B50;
        if (x0 != 0) goto B26;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    private float CalculateAlphaFromTime(float clipTime, float clipDuration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B20;
        Core.Streaming.UniqueEffectBehaviour.GetAutoDetectedFadeMode(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #2
        goto B9;

    B8:

    B9:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        goto B12;

    B11:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #2

    B12:
        // fcmp s13, s9
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B21;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B15:
        // fcmp s12, #0.0
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        // fcmp s0, s12
        if (ArmCondition.PL) goto B19;
        if (x0 == 0) goto B21;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private Transform FindCharacterPositionNote(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B10;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.GameObject.Find(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (x19 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (x19 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
    }

    private Nullable<AlphaFadeMode> GetAutoDetectedFadeMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;
        return Result();

    B11:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // fcmp d1, d2
        if (ArmCondition.LE) goto B15;
        // fcmp d0, d2
        if (ArmCondition.LE) goto B15;

    B14:
        goto B17;

    B15:
        // fcmp d1, d2
        if (ArmCondition.LE) goto B18;

    B17:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B18:
        // fcmp d0, d2
        if (ArmCondition.LE) goto B20;
        goto B14;

    B20:
        return Result();
    }

    private void InitializeMaterialPropertyBlock()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B4;
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B11;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B21;

    B11:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B19:
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B21:
        if (x8 == 0) goto B26;

    B23:
        // cmp w20, w9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B26;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 != 0) goto B23;

    B26:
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
        goto B55;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B43;
        goto B13;

    B11:
        UnityEngine.ParticleSystem.Simulate(/* … */);
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);

    B12:
        if (x8 == 0) goto B43;

    B13:
        // cmp x21, x9
        if (ArmCondition.GE) goto B21;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B18;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B18:
        if (x20 == 0) goto B43;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B11;
        UnityEngine.ParticleSystem.Stop(/* … */);
        goto B11;

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        UnityEngine.Transform.SetParent(/* … */);

    B25:
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B43;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B37;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B34:
        if (w8 == 0) goto B45;

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B46;
        goto B55;

    B37:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B38:
        if (x8 == 0) goto B43;

    B40:
        // cmp w20, w9
        if (ArmCondition.GE) goto B44;
        if (x0 == 0) goto B43;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 != 0) goto B40;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B35;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;

    B46:
        if (w8 == 0) goto B49;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B50;
        goto B55;

    B49:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B55;

    B50:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B53;
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Simulate(/* … */);

    B53:
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Play(/* … */);

    B55:
        return;
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (w8 == 0) goto B9;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B17;
        Core.Streaming.UniqueEffectBehaviour.FindCharacterPositionNote(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B14:
        UnityEngine.GameObject.Find(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B23;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B23:
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        goto B8;

    B7:
        if (x8 == 0) goto B18;

    B8:
        // cmp x24, x9
        if (ArmCondition.GE) goto B17;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B13:
        if (x8 == 0) goto B18;
        // cmp x24, x9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B18;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        goto B7;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (w8 == 0) goto B13;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B8:
        Core.Streaming.UniqueEffectBehaviour.GetAutoDetectedFadeMode(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        goto B23;

    B13:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B14:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B24;
        goto B20;

    B18:
        if (x0 == 0) goto B24;

    B20:
        UnityEngine.ParticleSystem.Simulate(/* … */);
        Core.Streaming.UniqueEffectBehaviour.GetAutoDetectedFadeMode(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B21:
        if (x8 == 0) goto B23;
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        Core.Streaming.UniqueEffectBehaviour.ApplyMaterialProperties(/* … */);

    B23:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public void SetEffectInstance(GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x21 == 0) goto B34;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B15;

    B14:
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x21 == 0) goto B34;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B19;

    B19:
        if (x8 == 0) goto B34;
        goto B22;

    B21:
        if (x8 == 0) goto B34;

    B22:
        // cmp w9, w10
        if (ArmCondition.GE) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (x21 != 0) goto B30;
        goto B34;

    B26:
        if (x21 == 0) goto B34;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B29;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B30;

    B29:
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);

    B30:
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B21;
        goto B21;

    B32:
        Core.Streaming.UniqueEffectBehaviour.GetAutoDetectedFadeMode(/* … */);
        Core.Streaming.UniqueEffectBehaviour.ApplyMaterialProperties(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public void SetParent(Transform parent)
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
        UnresolvedCall();
        return;
    }

    public Action get_OnDestroy()
    {
        return Result();
    }

    public void set_OnDestroy(Action value)
    {
        TailCall(Unresolved);
    }

}
