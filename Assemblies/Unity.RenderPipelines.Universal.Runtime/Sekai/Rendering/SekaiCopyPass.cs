// Sekai.Rendering.SekaiCopyPass
namespace Sekai.Rendering;

class SekaiCopyPass
{
    public SekaiCopyPass(string profilerTag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        TailCall(Unresolved);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(RTHandle source, RTHandle dest)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
