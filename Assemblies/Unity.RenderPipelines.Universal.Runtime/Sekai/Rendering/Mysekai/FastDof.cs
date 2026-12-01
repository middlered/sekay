// Sekai.Rendering.Mysekai.FastDof
namespace Sekai.Rendering.Mysekai;

class FastDof
{
    public FastDof()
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
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void Cleanup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B2:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x0 == 0) goto B4;

    B3:
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B8:
        if (x0 == 0) goto B10;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B10:
        if (x0 == 0) goto B12;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B14:
        if (x0 == 0) goto B16;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B16:
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B19:
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x0 != 0) goto B3;
        goto B4;

    B21:
        return;
    }

    private void Composite(CommandBuffer cmd, FastDofVolume fastDofVolume)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B10;

    B6:
        if (x8 == 0) goto B10;
        CallIndirect(x10);
        if (x19 == 0) goto B10;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void ConfigureRTHandles(RenderTextureDescriptor cameraTextureDescriptor)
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

    B2:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_colorFormat(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        // cmp w8, #0
        // cmp w9, #0
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        // cmp w8, #0
        // cmp w9, #0
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        // cmp w8, #0
        // cmp w9, #0
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;
    }

    private void CreateBokehTexture(CommandBuffer cmd, ref RenderingData renderingData, FastDofVolume fastDofVolume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x22 == 0) goto B18;
        if (w8 == 0) goto B19;
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w9 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderTargetBinding>(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.CommandBuffer.DrawProcedural(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void CreateCoCTexture(CommandBuffer cmd, FastDofVolume fastDofVolume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Execute(CommandBuffer cmd, ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.Mysekai.FastDof.ConfigureRTHandles(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Time.frameCount;
        if (x19 == 0) goto B13;
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        Rendering.Mysekai.FastDof.CreateCoCTexture(/* … */);
        Rendering.Mysekai.FastDof.CreateBokehTexture(/* … */);
        Rendering.Mysekai.FastDof.Composite(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
