// Sekai.Core.Live.ParticleShaderSettings
namespace Sekai.Core.Live;

class ParticleShaderSettings
{
    public ParticleShaderSettings()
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

    private void Awake()
    {
        TailCall(Sekai.Core.Live.ParticleShaderSettings.UpdateMode);
    }

    private void UpdateMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        goto B12;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x20 == 0) goto B22;
        UnityEngine.ParticleSystemRenderer.GetActiveVertexStreams(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B22;
        UnresolvedCall();

    B11:
        UnityEngine.ParticleSystemRenderer.SetActiveVertexStreams(/* … */);

    B12:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B16:
        if (x20 == 0) goto B22;
        _ = UnityEngine.ParticleSystem.customData;
        UnityEngine.ParticleSystem.CustomDataModule.set_enabled(/* … */);
        UnityEngine.ParticleSystem.CustomDataModule.SetMode(/* … */);
        UnityEngine.ParticleSystem.CustomDataModule.SetVectorComponentCount(/* … */);
        if (w8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        CallConstructor<UnityEngine.ParticleSystem.MinMaxCurve>(/* … */);
        goto B21;

    B20:
        CallConstructor<UnityEngine.ParticleSystem.MinMaxCurve>(/* … */);

    B21:
        UnityEngine.ParticleSystem.CustomDataModule.SetVector(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

}
