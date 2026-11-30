// Sekai.Rendering.Mysekai.MysekaiUberPostProcessingPass2022
namespace Sekai.Rendering.Mysekai;

class MysekaiUberPostProcessingPass2022
{
    public MysekaiUberPostProcessingPass2022(UberMaterialLibrary materialLibrary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.ParticleBloom>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.SkyDiffusion>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiFlarePara>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.SystemInfo.IsFormatSupported(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B6:
        _ = UnityEngine.QualitySettings.activeColorSpace;
        // cmp w0, #1

    B7:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.Grayscale>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.FastDof>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private BuiltinRenderTextureType BlitDstDiscardContent(CommandBuffer cmd, RenderTargetIdentifier rt)
    {
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        if (x19 == 0) goto B2;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public void Cleanup()
    {
        if (x0 == 0) goto B3;
        Rendering.Mysekai.ParticleBloom.Cleanup(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Rendering.Mysekai.SkyDiffusion.Cleanup);

    B3:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.Mysekai.MysekaiUberPostProcessingPass2022.Render(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private RenderTextureDescriptor GetCompatibleDescriptor()
    {
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        _ = UnityEngine.RenderTextureDescriptor.depthBufferBits;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        return Result();
    }

    private RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0)
    {
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        return Result();
    }

    private void Render(CommandBuffer cmd, ScriptableRenderContext context, ref RenderingData renderingData)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B35;
        UnityEngine.Material.set_shaderKeywords(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (x23 == 0) goto B35;
        UnresolvedCall();
        if (w8 == 0) goto B33;
        if (w8 == 0) goto B34;

    B8:
        UnityEngine.GL.GetGPUProjectionMatrix(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.Rendering.CommandBuffer.SetGlobalMatrix(/* … */);
        if (x0 == 0) goto B35;
        Rendering.Mysekai.Grayscale.Render(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B19;
        if (x0 == 0) goto B35;
        Rendering.Mysekai.FastDof.Execute(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Rendering.Mysekai.ParticleBloom.Render(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Rendering.Mysekai.SkyDiffusion.Render(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B28;
        if (x0 == 0) goto B35;
        Rendering.Mysekai.MysekaiFlarePara.Render(/* … */);

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Blit(/* … */);
        return;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B34:
        UnresolvedCall();
        goto B8;

    B35:
        UnresolvedCall();
    }

    public void Setup(in RenderTextureDescriptor baseDescriptor)
    {
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        TailCall(UnityEngine.RenderTextureDescriptor.set_autoGenerateMips);
    }

}
