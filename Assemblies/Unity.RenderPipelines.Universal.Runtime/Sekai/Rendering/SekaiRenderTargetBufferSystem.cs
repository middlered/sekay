// Sekai.Rendering.SekaiRenderTargetBufferSystem
namespace Sekai.Rendering;

class SekaiRenderTargetBufferSystem
{
    public SekaiRenderTargetBufferSystem(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        System.String.Concat(/* … */);
        TailCall(Unresolved);
    }

    public void Clear()
    {
        return;
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B2:
        return;
    }

    public void EnableMSAA(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Debug.LogWarning(/* … */);
        return;
    }

    public RTHandle GetBackBuffer(CommandBuffer cmd)
    {
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        return Result();
    }

    public RTHandle GetBufferA()
    {
        return Result();
    }

    public RTHandle GetFrontBuffer(CommandBuffer cmd)
    {
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        return Result();
    }

    public RTHandle PeekBackBuffer()
    {
        return Result();
    }

    private void ReAllocate(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B6;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SetCameraSettings(RenderTextureDescriptor desc, FilterMode filterMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        // cmp w8, #2
        if (ArmCondition.GE) goto B4;
        return;

    B4:
        TailCall(Sekai.Rendering.SekaiRenderTargetBufferSystem.EnableMSAA);
    }

    public void Swap()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Debug.LogWarning);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);
    }

}
