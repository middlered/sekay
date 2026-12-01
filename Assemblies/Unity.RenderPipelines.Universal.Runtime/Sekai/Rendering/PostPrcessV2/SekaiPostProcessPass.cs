// Sekai.Rendering.PostPrcessV2.SekaiPostProcessPass
namespace Sekai.Rendering.PostPrcessV2;

class SekaiPostProcessPass
{
    public SekaiPostProcessPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(Unresolved);
    }

    private void AllocBloomHandle(int postWidth, int postHeight, bool requireReAllocate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w20 == 0) goto B14;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B14:
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        goto B11;

    B10:
        UnresolvedCall();
    }

    private void AllocBlurTexHandle(int postWidth, int postHeight, bool requireReAllocate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w20 == 0) goto B50;
        if (x8 == 0) goto B38;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        goto B8;

    B44:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B38;
        // cmp x20, x9
        if (ArmCondition.GE) goto B37;
        if (w9 != 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B47:
        // cmp x20, x9
        if (ArmCondition.HS) goto B39;
        if (w8 != 0) goto B44;
        UnresolvedCall();
        goto B44;

    B50:
        if (w8 == 0) goto B57;
        if (w8 == 0) goto B16;

    B21:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        if (x8 == 0) goto B38;
        // cmp x22, x9
        if (ArmCondition.GE) goto B37;
        if (w9 != 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B14:
        // cmp x22, x9
        if (ArmCondition.HS) goto B39;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x25 == 0) goto B38;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B56:
        // cmp x22, x8
        if (ArmCondition.HS) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B54;
        goto B53;

    B37:
        return;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B16:
        UnresolvedCall();
        goto B21;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void AllocDirBlurHandle(bool requireReAlloc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w20 == 0) goto B14;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B14:
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        goto B11;

    B10:
        UnresolvedCall();
    }

    private void AllocSMAAHandle(bool requireReAllocate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w20 == 0) goto B14;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B14:
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        goto B11;

    B10:
        UnresolvedCall();
    }

    private void AllocSatTexHandle(bool requireReAlloc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RenderTexture.descriptor;
        if (w20 == 0) goto B9;
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private void AllocSekaiDofHandle(int postWidth, int postHeight, bool requireReAllocate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w20 == 0) goto B26;
        if (x8 == 0) goto B78;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B78;
        if (w8 == 0) goto B79;
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B78;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B78;
        if (w8 == 0) goto B79;
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B78;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B78;
        if (w8 == 0) goto B79;
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B78;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        if (x8 == 0) goto B78;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        goto B67;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B78;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B35:
        if (w8 == 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B78;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B78;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B41:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B78;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B47:
        if (w8 == 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B78;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B78;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B53:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B78;
        if (x0 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B59:
        if (w8 == 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B78;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B78;
        if (x0 == 0) goto B65;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B65:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B67:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B78;
        if (w10 == 0) goto B79;
        if (x8 == 0) goto B78;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B78;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        return;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void BlitUberPost(CommandBuffer cmd, RTHandle source, RTHandle destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateVignette(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B21;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateDirectionalBlur(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B22;
        if (x9 == 0) goto B21;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B21;
        TailCall(UnityEngine.Rendering.Blitter.BlitCameraTexture);

    B13:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x23 == 0) goto B21;
        UnityEngine.Material.DisableKeyword(/* … */);
        UnityEngine.Material.DisableKeyword(/* … */);
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(UnityEngine.Rendering.Blitter.BlitCameraTexture);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void Blur(CommandBuffer cmd, RTHandle from, RTHandle to, RTHandle sampling, Material material, int blurPass, float widthOverHeight, float oneOverBaseSize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x23 == 0) goto B8;

    B3:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Rendering.Blitter.BlitCameraTexture);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    private void BoxBlur(CommandBuffer cmd, RTHandle source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B41;
        if (ArmCondition.LT) goto B52;

    B43:
        if (x20 == 0) goto B41;
        // cmp w28, w8
        if (ArmCondition.HS) goto B42;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.RenderTexture.graphicsFormat;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B41;
        // cmp w28, w9
        if (ArmCondition.HS) goto B42;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        // cmp w28, w8
        if (ArmCondition.HS) goto B42;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B41;
        // cmp w28, w9
        if (ArmCondition.HS) goto B42;
        if (x9 == 0) goto B41;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x20 == 0) goto B41;
        // cmp w28, w8
        if (ArmCondition.HS) goto B42;
        // cmp w8, w28
        if (ArmCondition.NE) goto B43;

    B52:
        // cmp w26, #1
        if (ArmCondition.GE) goto B54;

    B35:
        if (x8 == 0) goto B41;
        if (w9 == 0) goto B42;
        if (x9 == 0) goto B41;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B53:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        // cmp x8, #1
        if (ArmCondition.LS) goto B35;

    B54:
        if (x8 == 0) goto B41;
        // cmp x26, x9
        if (ArmCondition.HS) goto B42;
        // cmp x19, x9
        if (ArmCondition.HS) goto B42;
        if (x9 == 0) goto B41;
        if (w8 != 0) goto B53;
        UnresolvedCall();
        goto B53;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear);
    }

    private void DisableDirectionalBlurKeyword(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnityEngine.Material.DisableKeyword(/* … */);
        TailCall(UnityEngine.Material.DisableKeyword);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B6:
        if (x0 == 0) goto B23;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B23:
        Rendering.PostPrcessV2.SekaiPostProcessPass.DisposeBlurHandle(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B24:
        UnresolvedCall();
        Rendering.PostPrcessV2.SekaiPostProcessPass.DisposeSekaiDofHandle(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        Rendering.PostPrcessV2.MaterialLibrary.Cleanup(/* … */);

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        Pass.PostProcessV2.TextureResources.Cleanup(/* … */);

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Rendering.BloomExtension.Dispose(/* … */);

    B22:
        UnresolvedCall();
        return;
    }

    private void DisposeBloomHandle()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void DisposeBlurHandle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B4;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B18;
        // cmp x20, x8
        if (ArmCondition.GE) goto B25;
        if (x8 == 0) goto B18;
        // cmp x20, x9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B24;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 == 0) goto B18;

    B24:
        // cmp x20, x9
        if (ArmCondition.HS) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        goto B6;

    B25:
        TailCall(Unresolved);

    B26:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void DisposeDirBlurHandle()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void DisposeSMAAHandle()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void DisposeSatTexHandle()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void DisposeSekaiDofHandle()
    {
        if (x0 == 0) goto B34;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B34:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B36:
        // cmp x20, x9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B38;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 == 0) goto B29;

    B38:
        // cmp x20, x9
        if (ArmCondition.HS) goto B32;
        UnresolvedCall();
        if (x8 != 0) goto B36;
        goto B29;

    B12:
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B22;

    B40:
        // cmp x20, x9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B42;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 == 0) goto B29;

    B42:
        // cmp x20, x9
        if (ArmCondition.HS) goto B32;
        UnresolvedCall();
        if (x8 != 0) goto B40;
        goto B29;

    B21:
        UnresolvedCall();

    B22:
        if (x8 == 0) goto B48;

    B44:
        // cmp x20, x9
        if (ArmCondition.GE) goto B47;
        if (x0 == 0) goto B46;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 == 0) goto B29;

    B46:
        // cmp x20, x9
        if (ArmCondition.HS) goto B32;
        UnresolvedCall();
        if (x8 != 0) goto B44;

    B29:
        UnresolvedCall();

    B47:
        TailCall(Unresolved);

    B48:
        return;

    B32:
        UnresolvedCall();
    }

    private void DoSubpixelMorphologicalAntialiasing(ref CameraData cameraData, CommandBuffer cmd, RTHandle source, RTHandle destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B53;
        if (x9 == 0) goto B53;
        if (x9 == 0) goto B53;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        // cmp w8, #2
        if (ArmCondition.GE) goto B57;
        if (x8 == 0) goto B53;
        goto B60;

    B57:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w8 == 0) goto B69;
        if (w8 == 0) goto B70;

    B59:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);

    B60:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w8 == 0) goto B67;
        if (w8 == 0) goto B68;

    B62:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        _ = UnityEngine.Rendering.RTHandle.rtHandleProperties;
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (x21 == 0) goto B53;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x23 == 0) goto B53;
        UnityEngine.Material.set_shaderKeywords(/* … */);
        // cmp w8, #2
        if (ArmCondition.HI) goto B66;
        UnityEngine.Material.EnableKeyword(/* … */);

    B66:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Rendering.Universal.RenderingUtils.Blit(/* … */);
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        // cmp w9, #2
        if (ArmCondition.LS) goto B54;
        UnityEngine.Rendering.Universal.RenderingUtils.Blit(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        // cmp w9, #2
        if (ArmCondition.LS) goto B54;
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B32:
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (w8 != 0) goto B24;
        goto B23;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B68:
        UnresolvedCall();
        goto B62;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B70:
        UnresolvedCall();
        goto B59;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B15;

    B6:
        if (x21 == 0) goto B15;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.Render(/* … */);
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

    private void GaussianBlur(CommandBuffer cmd, RTHandle source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B22;
        if (w8 == 0) goto B23;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RenderTexture.graphicsFormat;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B23;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 == 0) goto B23;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B23;
        if (x9 == 0) goto B22;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B23;
        if (x9 == 0) goto B22;
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    internal static RenderTextureDescriptor GetCompatibleDescriptor(RenderTextureDescriptor desc, int width, int height, GraphicsFormat format, DepthBits depthBufferBits = (DepthBits)0)
    {
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        return Result();
    }

    private RenderTextureDescriptor GetCompatibleDescriptor()
    {
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        return Result();
    }

    private RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, GraphicsFormat format, DepthBits depthBufferBits = (DepthBits)0)
    {
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        return Result();
    }

    private Vector4 GetIncidentLightVector()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // fcmp s11, #0.0
        if (ArmCondition.LE) goto B6;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsUseSMAA()
    {
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (w0 == 0) goto B5;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w0, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        return;
    }

    private void Render(CommandBuffer cmd, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        UnityEngine.Material.set_shaderKeywords(/* … */);
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B7:
        if (x0 == 0) goto B94;
        CallIndirect(x9);

    B9:
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        if (w0 == 0) goto B199;
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        goto B16;

    B199:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B15:
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocBlurTexHandle(/* … */);

    B16:
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B18;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateBlur(/* … */);

    B18:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B19:
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x0 == 0) goto B95;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocSekaiDofHandle(/* … */);
        if (x8 == 0) goto B108;
        if (x8 == 0) goto B111;
        if (w9 == 0) goto B113;
        if (x9 == 0) goto B114;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateSekaiDof(/* … */);

    B26:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B27:
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x0 == 0) goto B96;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocBloomHandle(/* … */);
        if (x8 == 0) goto B109;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateBloom(/* … */);

    B31:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B32:
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x0 == 0) goto B97;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocSatTexHandle(/* … */);
        if (x8 == 0) goto B110;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateSaturationBlur(/* … */);

    B36:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B37:
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateScreenDistortion(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B38:
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B44;
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocSMAAHandle(/* … */);
        goto B45;

    B44:

    B45:
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x0 == 0) goto B98;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x8 == 0) goto B112;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateLightOverlay(/* … */);

    B49:
        if (x0 == 0) goto B99;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (x8 == 0) goto B115;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateIncidentLight(/* … */);

    B53:
        if (x0 == 0) goto B100;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x8 == 0) goto B116;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateSaturation(/* … */);

    B57:
        if (x0 == 0) goto B101;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateSolarisation(/* … */);
        goto B66;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x19 == 0) goto B117;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);

    B66:
        if (x0 == 0) goto B102;
        sekai_rendering.Runtime.Components.ChromaticAberration.IsActive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if (x8 == 0) goto B118;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateChromaticAberration(/* … */);

    B70:
        if (x0 == 0) goto B103;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateFadeOutBeforeProp(/* … */);
        goto B79;

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        if (x19 == 0) goto B119;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);

    B79:
        if (x0 == 0) goto B104;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if (x8 == 0) goto B120;
        Rendering.PostPrcessV2.SekaiPostProcessPass.UpdateLut(/* … */);

    B83:
        if (x8 == 0) goto B105;
        if (x8 == 0) goto B106;
        if (w9 == 0) goto B107;
        Rendering.PostPrcessV2.SekaiPostProcessPass.BlitUberPost(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B87:
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        if (w0 == 0) goto B93;
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B93;
        UnityEngine.Rendering.ProfilingSampler.Get<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.DoSubpixelMorphologicalAntialiasing(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B93:
        return;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        goto B121;

    B96:
        UnresolvedCall();
        goto B121;

    B97:
        UnresolvedCall();
        goto B121;

    B98:
        UnresolvedCall();
        goto B121;

    B99:
        UnresolvedCall();
        goto B121;

    B100:
        UnresolvedCall();
        goto B121;

    B101:
        UnresolvedCall();
        goto B121;

    B102:
        UnresolvedCall();
        goto B121;

    B103:
        UnresolvedCall();
        goto B121;

    B104:
        UnresolvedCall();
        goto B121;

    B105:
        UnresolvedCall();
        goto B121;

    B106:
        UnresolvedCall();
        goto B121;

    B107:
        UnresolvedCall();
        goto B121;

    B108:
        UnresolvedCall();
        goto B121;

    B109:
        UnresolvedCall();
        goto B121;

    B110:
        UnresolvedCall();
        goto B121;

    B111:
        UnresolvedCall();
        goto B121;

    B112:
        UnresolvedCall();
        goto B121;

    B113:
        UnresolvedCall();
        goto B121;

    B114:
        UnresolvedCall();
        goto B121;

    B115:
        UnresolvedCall();
        goto B121;

    B116:
        UnresolvedCall();
        goto B121;

    B117:
        UnresolvedCall();
        goto B121;

    B118:
        UnresolvedCall();
        goto B121;

    B119:
        UnresolvedCall();
        goto B121;

    B120:
        UnresolvedCall();

    B121:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x19 == 0) goto B93;
        UnresolvedCall();

    B124:
        UnresolvedCall();
        goto B197;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B182;
        goto B182;
        goto B193;
        goto B193;
        goto B172;
        goto B177;
        goto B172;
        goto B177;
        goto B182;
        goto B172;
        goto B177;
        goto B182;
        // cmp w1, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B19;
        goto B184;

    B151:
        UnresolvedCall();
        goto B197;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B193;
        goto B182;
        goto B193;
        goto B193;
        goto B172;
        goto B177;
        goto B182;

    B172:
        // cmp w1, #1
        if (ArmCondition.NE) goto B176;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B37;
        goto B184;

    B176:
        UnresolvedCall();
        goto B197;

    B177:
        // cmp w1, #1
        if (ArmCondition.NE) goto B181;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B32;
        goto B184;

    B181:
        UnresolvedCall();
        goto B197;

    B182:
        // cmp w1, #1
        if (ArmCondition.NE) goto B185;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B27;

    B184:
        UnresolvedCall();

    B185:
        UnresolvedCall();
        goto B197;
        // cmp w1, #1
        if (ArmCondition.NE) goto B190;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x22 == 0) goto B38;
        goto B184;

    B190:
        UnresolvedCall();
        goto B197;
        goto B193;
        goto B193;

    B193:
        // cmp w1, #1
        if (ArmCondition.NE) goto B196;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x23 == 0) goto B87;
        UnresolvedCall();

    B196:
        UnresolvedCall();

    B197:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetFadeOutBeforeProp(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ResetSolarisation(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    internal void Setup(RenderPassEvent evt, SekaiBuffer buffer, RenderTextureDescriptor baseDescriptor, in RTHandle source, in RTHandle destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B8;

    B4:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B9;

    B5:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B12;
        goto B11;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B5;

    B9:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B13;

    B11:
        // tst x8, #1
        goto B32;

    B12:
        goto B32;

    B13:

    B32:
        // fcmp d0, d1
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        CallConstructor<Rendering.PostPrcessV2.MaterialLibrary>(/* … */);
        UnresolvedCall();
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocBloomHandle(/* … */);
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B27;
        // cmp w9, #2
        if (ArmCondition.LS) goto B28;
        if (x9 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<Rendering.BloomExtension>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Pass.PostProcessV2.TextureResources>(/* … */);
        UnresolvedCall();
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocBlurTexHandle(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocSekaiDofHandle(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocSatTexHandle(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocSMAAHandle(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.AllocDirBlurHandle(/* … */);

    B20:
        _ = UnityEngine.QualitySettings.activeColorSpace;
        // cmp w0, #1
        UnityEngine.SystemInfo.IsFormatSupported(/* … */);
        if (w0 == 0) goto B25;
        _ = UnityEngine.SystemInfo.graphicsDeviceVendor;
        if (x0 == 0) goto B27;
        System.String.ToLowerInvariant(/* … */);
        if (x0 == 0) goto B27;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B25:

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void UpdateBloom(CommandBuffer cmd, Camera camera, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp w9, #2
        if (ArmCondition.LS) goto B24;
        if (x0 == 0) goto B23;
        Rendering.BloomExtension.SetupBloom(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x23 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x23 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Rendering.BloomExtension.Execute(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        CallIndirect(x10);
        if (x20 == 0) goto B23;
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        if (x9 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x19 == 0) goto B23;
        UnityEngine.Material.EnableKeyword(/* … */);
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void UpdateBlur(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B10;
        if (x9 == 0) goto B9;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        TailCall(Sekai.Rendering.PostPrcessV2.SekaiPostProcessPass.BoxBlur);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void UpdateChromaticAberration(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B21;
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x19 == 0) goto B21;
        TailCall(UnityEngine.Material.EnableKeyword);

    B21:
        UnresolvedCall();
    }

    private void UpdateDirectionalBlur(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B15;
        if (w0 != 0) goto B25;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        CallIndirect(x10);
        if (x20 == 0) goto B26;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnresolvedCall();
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x19 == 0) goto B26;
        goto B24;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        CallIndirect(x10);
        if (x20 == 0) goto B26;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x19 == 0) goto B26;

    B24:
        UnityEngine.Material.EnableKeyword(/* … */);
        TailCall(UnityEngine.Material.DisableKeyword);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void UpdateFadeOutBeforeProp(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B6:
        if (x8 == 0) goto B11;
        CallIndirect(x10);
        if (x19 == 0) goto B11;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalFloat);

    B11:
        UnresolvedCall();
    }

    private void UpdateIncidentLight(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B6:
        if (x8 == 0) goto B10;
        CallIndirect(x10);
        if (x20 == 0) goto B10;
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        Rendering.PostPrcessV2.SekaiPostProcessPass.GetIncidentLightVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Material.EnableKeyword);

    B10:
        UnresolvedCall();
    }

    private void UpdateLightOverlay(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B6:
        if (x8 == 0) goto B26;
        CallIndirect(x10);
        if (x20 == 0) goto B26;
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s10, #0.0
        if (ArmCondition.NE) goto B24;
        if (w8 == 0) goto B25;

    B22:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x19 == 0) goto B26;
        TailCall(UnityEngine.Material.EnableKeyword);

    B24:
        if (w8 != 0) goto B22;

    B25:
        UnresolvedCall();
        goto B22;

    B26:
        UnresolvedCall();
    }

    private void UpdateLut(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (w9 == 0) goto B84;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B11;
        goto B38;

    B84:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B38;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        CallIndirect(x10);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x20 == 0) goto B80;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // fcmp s12, #0.0
        if (ArmCondition.NE) goto B76;
        if (w8 == 0) goto B77;

    B37:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);

    B38:
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (w9 == 0) goto B88;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B46;

    B42:
        if (w8 == 0) goto B73;

    B43:
        if (x20 != 0) goto B74;
        goto B80;

    B88:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B42;

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        CallIndirect(x10);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x20 == 0) goto B80;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        // fcmp s2, #0.0
        if (ArmCondition.NE) goto B78;
        if (w8 == 0) goto B93;

    B92:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 != 0) goto B43;

    B73:
        UnresolvedCall();
        if (x20 == 0) goto B80;

    B74:
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x19 == 0) goto B80;
        UnityEngine.Material.EnableKeyword(/* … */);
        return;

    B76:
        if (w8 != 0) goto B37;

    B77:
        UnresolvedCall();
        goto B37;

    B78:
        if (w8 != 0) goto B92;

    B93:
        UnresolvedCall();
        goto B92;

    B80:
        UnresolvedCall();
    }

    private void UpdateSaturation(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B6:
        if (x8 == 0) goto B10;
        CallIndirect(x10);
        if (x20 == 0) goto B10;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Material.EnableKeyword);

    B10:
        UnresolvedCall();
    }

    private void UpdateSaturationBlur(CommandBuffer cmd, Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B6:
        _ = Rendering.Components.SaturationBlur.SaturationValue;
        if (x21 == 0) goto B20;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B20;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B20;
        UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        if (x19 == 0) goto B20;
        UnityEngine.Material.DisableKeyword(/* … */);
        UnityEngine.Material.EnableKeyword(/* … */);
        goto B19;

    B17:
        if (x19 == 0) goto B20;
        UnityEngine.Material.EnableKeyword(/* … */);
        UnityEngine.Material.DisableKeyword(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void UpdateScreenDistortion(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B3:
        if (x0 == 0) goto B33;
        Rendering.Components.ScreenDistortion.IsActive(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.Convert.ToSingle(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);

    B26:
        if (w8 == 0) goto B32;

    B27:
        if (x19 == 0) goto B33;

    B28:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalVector);

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B31:
        if (w8 != 0) goto B27;

    B32:
        UnresolvedCall();
        if (x19 != 0) goto B28;

    B33:
        UnresolvedCall();
    }

    private void UpdateSekaiDof(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B85;
        if (x9 == 0) goto B85;
        if (x9 == 0) goto B85;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x21 == 0) goto B85;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.Universal.PostProcessUtils.SetSourceSize(/* … */);
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x1 == 0) goto B85;
        if (w8 == 0) goto B86;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnityEngine.Rendering.CoreUtils.SetRenderTarget(/* … */);
        if (x23 == 0) goto B85;
        if ((w8 & (1UL << 0)) == 0) goto B95;
        _ = UnityEngine.Rendering.RTHandle.rtHandleProperties;
        _ = UnityEngine.Rendering.RTHandle.rtHandleProperties;
        if (w8 != 0) goto B18;
        goto B17;

    B95:
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        if (w8 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnityEngine.Rendering.Blitter.BlitTexture(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B86;
        if (x9 == 0) goto B85;
        if (w10 == 0) goto B86;
        Rendering.PostPrcessV2.SekaiPostProcessPass.Blur(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B86;
        if (x9 == 0) goto B85;
        if (w10 == 0) goto B86;
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B86;
        if (x9 == 0) goto B85;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        Rendering.PostPrcessV2.SekaiPostProcessPass.Blur(/* … */);
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B86;
        if (x9 == 0) goto B85;
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        if (w8 == 0) goto B48;
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B86;
        if (x9 == 0) goto B85;
        if (w10 == 0) goto B86;
        if (x9 == 0) goto B85;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        goto B101;

    B48:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B85;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        if (w10 == 0) goto B86;
        Rendering.PostPrcessV2.SekaiPostProcessPass.Blur(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (x8 == 0) goto B85;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B85;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B86;
        if (x9 == 0) goto B85;
        if (w10 == 0) goto B86;
        if (x9 == 0) goto B85;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B85;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B85;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        if (x9 == 0) goto B85;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        Rendering.PostPrcessV2.SekaiPostProcessPass.Blur(/* … */);

    B101:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
    }

    private void UpdateSolarisation(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B6:
        if (x8 == 0) goto B9;
        CallIndirect(x10);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalFloat);

    B9:
        UnresolvedCall();
    }

    private void UpdateVignette(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalVector);

    B18:
        UnresolvedCall();
    }

}
