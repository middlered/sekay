// Sekai.Rendering.DistortedUvBufferPass
namespace Sekai.Rendering;

class DistortedUvBufferPass
{
    public DistortedUvBufferPass(string lightMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Rendering.RenderQueueRange.all;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        return Result();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CallConstructor<UnityEngine.Rendering.RendererListParams>(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.CreateRendererList(/* … */);
        UnityEngine.Rendering.CommandBuffer.DrawRendererList(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B28;
        if (w1 == 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        if (x8 == 0) goto B2;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear);

    B2:
        UnresolvedCall();
    }

    public void Setup(RTHandle renderTargetRTHandle)
    {
        TailCall(Unresolved);
    }

}
