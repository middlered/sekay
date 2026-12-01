// Sekai.Rendering.SekaiAfterPostProcessRendererFeature
namespace Sekai.Rendering;

class SekaiAfterPostProcessRendererFeature
{
    public SekaiAfterPostProcessRendererFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Rendering.SekaiAfterPostProcessRendererFeature.EnqueuePasses<object>);
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        CallConstructor<Rendering.SekaiAfterPostProcessRenderPass>(/* … */);
        TailCall(Unresolved);
    }

    private void EnqueuePasses<T>(T renderer)
    {
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B5:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B4:
        return;

    B10:
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        if (x21 == 0) goto B4;
        if (x0 == 0) goto B4;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

}
