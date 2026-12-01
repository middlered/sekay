// Sekai.Rendering.SekaiAfterPostProcessRenderPass
namespace Sekai.Rendering;

class SekaiAfterPostProcessRenderPass
{
    static SekaiAfterPostProcessRenderPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiAfterPostProcessRenderPass(string profilerId, LayerMask targetLayer, Material fadeOutBlendMaterial)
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
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        Rendering.SekaiShaderTag.GetTag(/* … */);
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Rendering.RenderQueueRange.opaque;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        _ = UnityEngine.Rendering.RenderQueueRange.transparent;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderStateBlock>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void ChangeRenderPassEvent(bool isEnablePostProcess)
    {
        // cmp w1, #0
        return;
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #0
        if (w8 == 0) goto B8;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B11;
        // tst x9, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        goto B14;

    B8:

    B14:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void DrawContext(CommandBuffer cmd, ScriptableRenderContext context, ref RenderingData renderingData, bool isOpaque)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B16;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.Universal.CameraData.IsCameraProjectionMatrixFlipped(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w21 == 0) goto B11;
        goto B19;

    B11:

    B19:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.SekaiAfterPostProcessRenderPass.DrawContext(/* … */);
        Rendering.SekaiAfterPostProcessRenderPass.DrawContext(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x19 == 0) goto B47;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B16:
        if (x21 == 0) goto B47;
        CallIndirect(x9);
        if (w0 == 0) goto B19;
        // cmp x8, #0
        goto B20;

    B19:

    B20:
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if ((w25 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B50;
        if (w9 == 0) goto B52;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Blit(/* … */);

    B25:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if ((w25 & (1UL << 0)) != 0) goto B41;
        if (x21 == 0) goto B49;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x21 == 0) goto B54;
        UnityEngine.Material.SetVector(/* … */);
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B56;
        if (w9 == 0) goto B57;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);

    B41:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B58;

    B49:
        UnresolvedCall();
        goto B58;

    B50:
        UnresolvedCall();
        goto B58;

    B51:
        UnresolvedCall();
        goto B58;

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        goto B58;

    B54:
        UnresolvedCall();
        goto B58;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B77;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B81;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B81;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(RTHandle destColorHandle, RTHandle destDepthHandle, SekaiBuffer buffer)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
