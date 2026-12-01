// Sekai.Rendering.AreaPostProcessRendererFeature
namespace Sekai.Rendering;

class AreaPostProcessRendererFeature
{
    public AreaPostProcessRendererFeature()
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        CallConstructor<Rendering.AreaPostProcessRenderPass>(/* … */);
        TailCall(Unresolved);
    }

    protected override void Dispose(bool disposing)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Rendering.AreaPostProcessRenderPass.Dispose);

    B5:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if (x1 == 0) goto B3;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (x19 == 0) goto B3;
        TailCall(Sekai.Rendering.AreaPostProcessRenderPass.Setup);

    B3:
        UnresolvedCall();
    }

}
