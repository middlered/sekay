// Sekai.Rendering.Mysekai.MysekaiFinalPostProcessingPass
namespace Sekai.Rendering.Mysekai;

class MysekaiFinalPostProcessingPass
{
    public MysekaiFinalPostProcessingPass(UberMaterialLibrary materialLibrary)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void BlitAction(CommandBuffer cmd, ref RenderingData data, Material finalPostMaterial, int passIndex = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B16;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        CallIndirect(x9);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Blit(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B5:
        if (w8 == 0) goto B15;

    B6:
        if (x0 == 0) goto B16;

    B7:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B24;
        if (w8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B11:
        if (x8 != 0) goto B20;
        goto B24;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B16:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B24;

    B20:
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (w8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B22:
        if (w8 == 0) goto B27;

    B23:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Blit(/* … */);

    B24:
        TailJumpIndirect(x3);

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B27:
        UnresolvedCall();
        goto B23;
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B15;

    B6:
        if (x0 == 0) goto B15;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.Mysekai.MysekaiFinalPostProcessingPass.Render(/* … */);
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
        return;

    B15:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Render(CommandBuffer cmd, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x22 == 0) goto B19;
        UnityEngine.Material.set_shaderKeywords(/* … */);
        Rendering.Mysekai.MysekaiFinalPostProcessingPass.SetSourceSize(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        CallIndirect(x10);
        if (x23 == 0) goto B19;
        // cmp w0, w8
        if (ArmCondition.HS) goto B20;
        UnityEngine.Material.EnableKeyword(/* … */);

    B18:
        Rendering.Mysekai.MysekaiFinalPostProcessingPass.BlitAction(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.RenderTextureDescriptor.useDynamicScale;
        if (w0 != 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;

    B5:
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalVector);

    B6:
        _ = UnityEngine.ScalableBufferManager.widthScaleFactor;
        _ = UnityEngine.ScalableBufferManager.heightScaleFactor;
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B8:
        UnresolvedCall();
    }

}
