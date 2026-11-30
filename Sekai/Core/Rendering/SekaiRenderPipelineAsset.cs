// Sekai.Core.Rendering.SekaiRenderPipelineAsset
namespace Sekai.Core.Rendering;

class SekaiRenderPipelineAsset
{
    public SekaiRenderPipelineAsset()
    {
        TailCall(UnityEngine.Rendering.RenderPipelineAsset..ctor);
    }

    protected override RenderPipeline CreatePipeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Rendering.SekaiRenderPipelineInstance>(/* … */);
        return Result();
    }

    public float get_BlendBufferSize()
    {
        return Result();
    }

    public Mesh get_FlareLightMesh()
    {
        return Result();
    }

    public Texture get_FlareLightTexture()
    {
        return Result();
    }

    public SekaiRenderPipelineAsset.GraphicsQuality get_Quality()
    {
        return Result();
    }

    public bool get_UseBlendBuffer()
    {
        return Result();
    }

    public bool get_UseDepthFade()
    {
        return Result();
    }

    public bool get_UseSRPBatcher()
    {
        return Result();
    }

}
