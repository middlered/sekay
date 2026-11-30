// Sekai.Rendering.SekaiDrawUIPass
namespace Sekai.Rendering;

class SekaiDrawUIPass
{
    static SekaiDrawUIPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiDrawUIPass(string profilerTag)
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

    public void Cleanup()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Configure(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear(/* … */);
        return;
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        if (w8 == 0) goto B12;
        if (w8 == 0) goto B13;

    B6:
        if (x21 == 0) goto B14;

    B7:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.Universal.CameraData.IsCameraProjectionMatrixFlipped(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 == 0) goto B15;
        if (w8 != 0) goto B20;
        goto B19;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B47;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B34;
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x21 == 0) goto B32;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return;

    B32:
        UnresolvedCall();
        goto B47;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B47;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();
        goto B51;
        if (w1 == 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    private void ExecuteRenderUI(ScriptableRenderContext context, ref RenderingData renderingData, ref DrawingSettings drawingSettings, FilteringSettings filteringSettings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        return;
    }

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.OnCameraSetup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureColorStoreAction(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureDepthStoreAction);
    }

    internal void Setup(LayerMask layerMask, StencilState stencilState, int stencilReference, RTHandle colorTargetHandle, RTHandle depthTargetHandle, bool isCameraRT, RenderQueueRange renderQueueRange)
    {
        Rendering.SekaiShaderTag.GetTag(/* … */);
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderStateBlock>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Rendering.StencilState.enabled;
        if (w0 == 0) goto B2;
        UnityEngine.Rendering.RenderStateBlock.set_stencilReference(/* … */);
        UnityEngine.Rendering.RenderStateBlock.set_mask(/* … */);
        UnityEngine.Rendering.RenderStateBlock.set_stencilState(/* … */);

    B2:
        return;
    }

}
