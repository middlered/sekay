// Sekai.Rendering.SekaiDrawObjectsPass
namespace Sekai.Rendering;

class SekaiDrawObjectsPass
{
    static SekaiDrawObjectsPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiDrawObjectsPass(string profilerTag, SekaiShaderTagType shaderTagType, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Rendering.SekaiShaderTag.GetTag(/* … */);
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        if (x24 == 0) goto B5;
        if (w8 == 0) goto B6;
        CallConstructor<Rendering.SekaiDrawObjectsPass>(/* … */);
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public SekaiDrawObjectsPass(string profilerTag, ShaderTagId[] shaderTagIds, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B6;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B10;

    B6:

    B10:
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderStateBlock>(/* … */);
        return Result();
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        if (x0 == 0) goto B3;
        Rendering.SekaiBuffer.AllocSekaiBufferHandles(/* … */);
        if (x8 == 0) goto B4;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        // cmp w8, #0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B23;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.Universal.CameraData.IsCameraProjectionMatrixFlipped(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B13:

    B14:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return;

    B23:
        UnresolvedCall();
        goto B35;

    B24:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B39;
        if (w1 == 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    internal void Setup(LayerMask layerMask, StencilState stencilState, int stencilReference, SekaiBuffer buffer)
    {
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.Rendering.FilteringSettings.set_layerMask(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Rendering.StencilState.enabled;
        if (w0 != 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B7:
        UnityEngine.Rendering.RenderStateBlock.set_stencilReference(/* … */);
        UnityEngine.Rendering.RenderStateBlock.set_mask(/* … */);
        UnityEngine.Rendering.RenderStateBlock.set_stencilState(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureColorStoreAction(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureDepthStoreAction(/* … */);
        return;
    }

}
