// Sekai.Rendering.ScenarioPostProcessRendererFeature
namespace Sekai.Rendering;

class ScenarioPostProcessRendererFeature
{
    public ScenarioPostProcessRendererFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B5:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.ScenarioPostProcessRenderPass>(/* … */);
        TailCall(Unresolved);
    }

    protected override void Dispose(bool disposing)
    {
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B3;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B3:
        if (x0 == 0) goto B5;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B5:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if (x1 == 0) goto B3;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (x19 == 0) goto B3;
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

}
