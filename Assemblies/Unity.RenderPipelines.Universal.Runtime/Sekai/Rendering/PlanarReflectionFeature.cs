// Sekai.Rendering.PlanarReflectionFeature
namespace Sekai.Rendering;

class PlanarReflectionFeature
{
    public PlanarReflectionFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x21 != 0) goto B10;
        goto B14;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B14;

    B10:
        if (x0 == 0) goto B12;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x1 == 0) goto B25;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B17:
        if (x0 != 0) goto B23;
        goto B26;

    B19:
        UnresolvedCall();
        if (x1 != 0) goto B16;

    B25:
        UnresolvedCall();
        CallConstructor<Rendering.PlanarReflectionPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B21:
        UnresolvedCall();
        if (x0 != 0) goto B23;

    B26:
        UnresolvedCall();
        CallConstructor<Rendering.PlanarReflectionPass>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B23:
        TailCall(Sekai.Rendering.PlanarReflectionPass.SetPass);

    B24:
        UnresolvedCall();
    }

    protected override void Dispose(bool disposing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.Dispose(/* … */);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B5;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

}
