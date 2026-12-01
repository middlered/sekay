// Sekai.Rendering.SekaiMeshFlareParaPass
namespace Sekai.Rendering;

class SekaiMeshFlareParaPass
{
    public SekaiMeshFlareParaPass()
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

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B5;
        if (w10 == 0) goto B6;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget);

    B4:
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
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
        UnityEngine.Rendering.Universal.CameraData.IsCameraProjectionMatrixFlipped(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B21;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B11:

    B12:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        return;

    B21:
        UnresolvedCall();
        goto B31;

    B22:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B35;
        if (w1 == 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    internal void Setup(string profilerId, SekaiShaderTagType shaderTagType, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference, SekaiBuffer buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        // cmp w26, #6
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        if (x25 == 0) goto B7;
        if (w8 == 0) goto B8;
        Rendering.SekaiMeshFlareParaPass.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    internal void Setup(string profilerTag, ShaderTagId[] shaderTagIds, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference, SekaiBuffer buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B4;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderStateBlock>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Rendering.StencilState.enabled;
        if (w0 == 0) goto B7;
        UnityEngine.Rendering.RenderStateBlock.set_stencilReference(/* … */);
        UnityEngine.Rendering.RenderStateBlock.set_mask(/* … */);
        UnityEngine.Rendering.RenderStateBlock.set_stencilState(/* … */);

    B7:
        return;
    }

}
