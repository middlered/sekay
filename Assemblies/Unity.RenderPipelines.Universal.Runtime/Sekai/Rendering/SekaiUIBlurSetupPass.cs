// Sekai.Rendering.SekaiUIBlurSetupPass
namespace Sekai.Rendering;

class SekaiUIBlurSetupPass
{
    public SekaiUIBlurSetupPass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B5;
        Rendering.SekaiUIBuffer.Dispose(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        return;
    }

    public void Setup(SekaiUIBuffer uiBuffer, RenderTextureDescriptor colorDescriptor, RenderTextureDescriptor depthDescriptor)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        Rendering.SekaiUIBuffer.TryGetRTHandle(/* … */);

    B2:
        return;
    }

}
