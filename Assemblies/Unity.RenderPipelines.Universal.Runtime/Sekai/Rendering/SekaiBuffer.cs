// Sekai.Rendering.SekaiBuffer
namespace Sekai.Rendering;

class SekaiBuffer
{
    internal SekaiBuffer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.QualitySettings.activeColorSpace;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (x8 == 0) goto B12;
        if (w10 == 0) goto B11;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w10, #2
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #2
        if (ArmCondition.LS) goto B11;
        TailCall(Sekai.Rendering.SekaiBuffer.SetupBufferAttachments);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void AllocSekaiBufferHandles(RenderTextureDescriptor cameraTextureDescriptor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;

    B19:
        // cmp w24, w8
        if (ArmCondition.GE) goto B17;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if (x8 == 0) goto B16;
        // cmp w24, w9
        if (ArmCondition.HS) goto B18;
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (x9 == 0) goto B16;
        // cmp w24, w8
        if (ArmCondition.HS) goto B18;
        if (x26 == 0) goto B16;
        // cmp w24, w8
        if (ArmCondition.HS) goto B18;
        if (x10 == 0) goto B16;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        // cmp w24, w8
        if (ArmCondition.HS) goto B18;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 != 0) goto B19;

    B16:
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void ClearRenderTarget(CommandBuffer cmd, RTHandle handle)
    {
        if (x2 == 0) goto B3;
        if (x1 == 0) goto B3;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void ReleaseMRT()
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Setup(CommandBuffer cmd, RTHandle depthAttachment)
    {
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x19 == 0) goto B8;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B7;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        if (x8 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        // cmp w9, #1
        if (ArmCondition.GE) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupBufferAttachments(ref RTHandle[] sekaiBufferHandles)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        if (x22 == 0) goto B21;
        if (w8 == 0) goto B23;
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        if (x26 == 0) goto B21;

    B27:
        // cmp x24, x8
        if (ArmCondition.GE) goto B22;
        // cmp x24, x8
        if (ArmCondition.HS) goto B23;
        // cmp x24, x8
        if (ArmCondition.HS) goto B23;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B30:
        // cmp x24, x8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        if (x26 != 0) goto B27;

    B21:
        UnresolvedCall();

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public FilterMode[] get_BufferFilterModes()
    {
        return Result();
    }

    internal RTHandle get_DepthAttachment()
    {
        return Result();
    }

    internal RTHandle get_SekaiBufferBrightnessHandle()
    {
        if (x8 == 0) goto B3;
        // cmp w9, #2
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    internal RTHandle get_SekaiBufferColorHandle()
    {
        if (x8 == 0) goto B3;
        if (w9 == 0) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    internal RTHandle get_SekaiBufferDepthHandle()
    {
        if (x8 == 0) goto B3;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    internal GraphicsFormat[] get_SekaiBufferHandleFormats()
    {
        return Result();
    }

    internal RTHandle[] get_SekaiBufferHandles()
    {
        return Result();
    }

}
