// Sekai.Core.Streaming.StreamingLiveParticleShaderSettings
namespace Sekai.Core.Streaming;

class StreamingLiveParticleShaderSettings
{
    static StreamingLiveParticleShaderSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public StreamingLiveParticleShaderSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Apply()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B20;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B6:
        if (x20 == 0) goto B48;
        UnityEngine.ParticleSystemRenderer.GetActiveVertexStreams(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.SequenceEqual<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x21 == 0) goto B48;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B14;
        System.Array.Clear(/* … */);

    B14:
        if (w8 == 0) goto B18;

    B15:
        if (x21 != 0) goto B19;
        goto B48;

    B17:
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x21 == 0) goto B48;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnityEngine.ParticleSystemRenderer.SetActiveVertexStreams(/* … */);

    B20:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B47;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;

    B24:
        if (x20 == 0) goto B48;
        _ = UnityEngine.ParticleSystem.customData;
        _ = UnityEngine.ParticleSystem.CustomDataModule.enabled;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        UnityEngine.ParticleSystem.CustomDataModule.set_enabled(/* … */);

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.ParticleSystem.CustomDataModule.GetMode(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B31;
        UnityEngine.ParticleSystem.CustomDataModule.SetMode(/* … */);

    B31:
        UnityEngine.ParticleSystem.CustomDataModule.GetVectorComponentCount(/* … */);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B33;
        UnityEngine.ParticleSystem.CustomDataModule.SetVectorComponentCount(/* … */);

    B33:
        // cmp w8, #0
        UnityEngine.ParticleSystem.CustomDataModule.GetVector(/* … */);
        if (w8 == 0) goto B36;
        _ = UnityEngine.ParticleSystem.MinMaxCurve.mode;
        if (w0 != 0) goto B40;
        goto B37;

    B36:
        UnresolvedCall();
        _ = UnityEngine.ParticleSystem.MinMaxCurve.mode;
        if (w0 != 0) goto B40;

    B37:
        _ = UnityEngine.ParticleSystem.MinMaxCurve.constant;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        // fcmp s0, s8
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B41;

    B40:
        CallConstructor<UnityEngine.ParticleSystem.MinMaxCurve>(/* … */);
        UnityEngine.ParticleSystem.CustomDataModule.SetVector(/* … */);

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.ParticleSystem.CustomDataModule.GetMode(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B45;
        UnityEngine.ParticleSystem.CustomDataModule.SetMode(/* … */);

    B45:
        UnityEngine.ParticleSystem.CustomDataModule.GetVectorComponentCount(/* … */);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B47;
        UnityEngine.ParticleSystem.CustomDataModule.SetVectorComponentCount(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    private void Awake()
    {
        TailCall(Sekai.Core.Streaming.StreamingLiveParticleShaderSettings.Apply);
    }

    private static void EnsureVector4(ParticleSystem.CustomDataModule customData, ParticleSystemCustomData stream)
    {
        UnityEngine.ParticleSystem.CustomDataModule.GetMode(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B3;
        UnityEngine.ParticleSystem.CustomDataModule.GetVectorComponentCount(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B4;

    B2:
        return;

    B3:
        UnityEngine.ParticleSystem.CustomDataModule.SetMode(/* … */);
        UnityEngine.ParticleSystem.CustomDataModule.GetVectorComponentCount(/* … */);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B2;

    B4:
        UnityEngine.ParticleSystem.CustomDataModule.SetVectorComponentCount(/* … */);
        return;
    }

    private static bool IsConstant(ParticleSystem.MinMaxCurve curve, float value)
    {
        _ = UnityEngine.ParticleSystem.MinMaxCurve.mode;
        if (w0 == 0) goto B2;
        return Result();

    B2:
        _ = UnityEngine.ParticleSystem.MinMaxCurve.constant;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        return Result();
    }

}
