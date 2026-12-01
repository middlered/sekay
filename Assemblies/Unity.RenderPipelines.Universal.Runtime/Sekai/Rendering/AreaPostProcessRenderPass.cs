// Sekai.Rendering.AreaPostProcessRenderPass
namespace Sekai.Rendering;

class AreaPostProcessRenderPass
{
    static AreaPostProcessRenderPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public AreaPostProcessRenderPass(Material material)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void AllocBloomSamplingHandles(RenderTextureDescriptor cameraColorDesc, bool requireReAlloc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (x8 != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B15;

    B32:
        // cmp w9, #2
        // ccmp w8, #2, #8, ge
        if (ArmCondition.LT) goto B26;
        if (x24 == 0) goto B27;
        if (x8 == 0) goto B27;
        // cmp x25, x9
        if (ArmCondition.HS) goto B28;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // cmp x25, x8
        if (ArmCondition.HS) goto B28;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        // cmp x23, #0x60
        if (ArmCondition.NE) goto B32;
        goto B26;

    B15:

    B36:
        // cmp w9, #2
        // ccmp w8, #2, #8, ge
        if (ArmCondition.LT) goto B26;
        if (x8 == 0) goto B27;
        // cmp x24, x9
        if (ArmCondition.HS) goto B28;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x25 == 0) goto B27;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B24:
        // cmp x24, x8
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();
        // cmp x23, #0x60
        if (ArmCondition.NE) goto B36;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (w8 == 0) goto B47;

    B2:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x0 == 0) goto B51;

    B3:
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B51:
        if (x0 == 0) goto B45;
        if (w8 == 0) goto B49;
        if (x8 == 0) goto B8;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B8:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B49;
        if (x8 == 0) goto B13;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // cmp x8, #3
        if (ArmCondition.LO) goto B49;
        if (x8 == 0) goto B18;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B18:
        // cmp x8, #3
        if (ArmCondition.LO) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B49;
        if (x8 == 0) goto B23;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // cmp x8, #5
        if (ArmCondition.LO) goto B49;
        if (x8 == 0) goto B28;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B28:
        // cmp x8, #5
        if (ArmCondition.LO) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // cmp x8, #6
        if (ArmCondition.LO) goto B49;
        if (x8 == 0) goto B33;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B33:
        // cmp x8, #6
        if (ArmCondition.LO) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // cmp x8, #7
        if (ArmCondition.LO) goto B49;
        if (x8 == 0) goto B38;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B38:
        // cmp x8, #7
        if (ArmCondition.LO) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B49;
        if (x8 == 0) goto B43;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x0 == 0) goto B50;

    B43:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B49;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        return;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B47:
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x0 != 0) goto B3;
        goto B51;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B27;

    B6:
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B13:
        if (w8 == 0) goto B25;

    B14:
        if ((w8 & (1UL << 1)) != 0) goto B26;

    B15:
        if (x20 == 0) goto B27;

    B16:
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = UnityEngine.Camera.projectionMatrix;
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B23:
        Rendering.AreaPostProcessRenderPass.RenderBloom(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 1)) == 0) goto B15;

    B26:
        Rendering.AreaPostProcessRenderPass.RenderVignette(/* … */);
        if (x20 != 0) goto B16;

    B27:
        UnresolvedCall();
    }

    public override void FrameCleanup(CommandBuffer cmd)
    {
        return;
    }

    private bool IsApplyEffect(int effectType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // tst w8, w19
        return Result();
    }

    private bool IsApplyEffectAny()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #0
        return Result();
    }

    private void RenderBloom(CommandBuffer cmd, RenderTextureDescriptor desc)
    {
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        if (x8 != 0) goto B8;
        goto B42;

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B42;
        UnityEngine.Material.SetVector(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Material.SetColor(/* … */);
        Rendering.AreaPostProcessRenderPass.AllocBloomSamplingHandles(/* … */);
        goto B21;

    B48:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B42;
        // cmp x28, x9
        // ccmp w26, #2, #8, lt
        // ccmp w27, #2, #8, ge
        if (ArmCondition.LT) goto B29;
        if (x8 == 0) goto B42;
        // cmp x28, x9
        if (ArmCondition.HS) goto B43;
        // cmp x28, #0
        if (w8 != 0) goto B48;
        UnresolvedCall();
        goto B48;

    B29:
        if (w9 != 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B53:
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if ((w26 & (1UL << 31)) == 0) goto B38;

    B33:

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(UnityEngine.Rendering.Blitter.BlitCameraTexture);

    B37:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (ArmCondition.LE) goto B34;

    B38:
        if (x8 == 0) goto B42;
        // cmp x26, x9
        if (ArmCondition.HS) goto B43;
        if (w8 != 0) goto B37;
        UnresolvedCall();
        goto B37;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private void RenderVignette(CommandBuffer cmd, ref RenderingData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B6:
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B27;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B9:
        // fcmp s0, #0.0
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B11:
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        if (x22 != 0) goto B17;
        goto B30;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x22 == 0) goto B30;

    B17:
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetColor(/* … */);
        if (w8 == 0) goto B32;
        _ = UnityEngine.Rendering.Universal.RenderingUtils.fullscreenMesh;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B25:
        if (x19 == 0) goto B30;

    B26:
        UnityEngine.Rendering.CommandBuffer.DrawMesh(/* … */);

    B27:
        return;

    B32:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.RenderingUtils.fullscreenMesh;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B29:
        UnresolvedCall();
        if (x19 != 0) goto B26;

    B30:
        UnresolvedCall();
    }

    public void Setup(RTHandle targetHandle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RenderTexture.descriptor;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.RenderTexture.descriptor;
        Rendering.AreaPostProcessRenderPass.AllocBloomSamplingHandles(/* … */);

    B3:
        return;

    B12:
        UnresolvedCall();
    }

}
