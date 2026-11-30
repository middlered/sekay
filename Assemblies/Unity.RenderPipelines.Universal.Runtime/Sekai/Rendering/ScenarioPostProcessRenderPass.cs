// Sekai.Rendering.ScenarioPostProcessRenderPass
namespace Sekai.Rendering;

class ScenarioPostProcessRenderPass
{
    public ScenarioPostProcessRenderPass(Shader shader)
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
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        return Result();
    }

    private void AllocTempHandleIfNeeded(ref RTHandle handle, RenderTextureDescriptor desc, string handleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        TailCall(Unresolved);
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        return;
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
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B6:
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

    B2:
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        Rendering.ScenarioPostProcessRenderPass.RenderColor(/* … */);
        goto B14;

    B13:
        Rendering.ScenarioPostProcessRenderPass.RenderBlur(/* … */);

    B14:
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
        return;

    B20:
        UnresolvedCall();
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenderBlur(CommandBuffer cmd, RenderTextureDescriptor desc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        Rendering.ScenarioPostProcessRenderPass.AllocTempHandleIfNeeded(/* … */);
        Rendering.ScenarioPostProcessRenderPass.AllocTempHandleIfNeeded(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        // cmp w9, #1
        if (ArmCondition.LT) goto B12;
        if (x19 == 0) goto B15;
        goto B8;

    B7:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        // cmp w27, w9
        if (ArmCondition.GE) goto B12;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void RenderColor(CommandBuffer cmd, RenderTextureDescriptor desc)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B11;

    B6:
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        Rendering.ScenarioPostProcessRenderPass.AllocTempHandleIfNeeded(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(RTHandle cameraColorRTHandle)
    {
        TailCall(Unresolved);
    }

}
