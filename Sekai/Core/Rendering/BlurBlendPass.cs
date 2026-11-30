// Sekai.Core.Rendering.BlurBlendPass
namespace Sekai.Core.Rendering;

class BlurBlendPass
{
    static BlurBlendPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnityEngine.Shader.PropertyToID(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B13;
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public BlurBlendPass()
    {
        TailCall(System.Object..ctor);
    }

    private void BoxBlur(ScriptableRenderContext context, CommandBuffer commandBuffer, RenderPassData renderPassData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B34;
        // cmp w9, #8
        if (ArmCondition.LS) goto B35;
        // cmp w23, #0
        // cmp w22, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x9 == 0) goto B34;
        if (w10 == 0) goto B35;
        if (x8 == 0) goto B34;
        if (w9 == 0) goto B35;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        // cmp w23, #0
        // cmp w22, #0
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x9 == 0) goto B34;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        if (x8 == 0) goto B34;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B34;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (x8 == 0) goto B34;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B34;
        if (w9 == 0) goto B35;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (x8 == 0) goto B34;
        if (w9 == 0) goto B35;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private void CreateBuffer(ScriptableRenderContext context, CommandBuffer commandBuffer, RenderPassData renderPassData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B14;
        // cmp w9, #8
        if (ArmCondition.LS) goto B15;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x8 == 0) goto B14;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        // cmp w9, #8
        if (ArmCondition.LS) goto B15;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(UnityEngine.Object.Destroy);

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.DestroyImmediate(/* … */);
        TailCall(UnityEngine.Object.DestroyImmediate);
    }

    public override void Execute(ScriptableRenderContext context, Camera camera, RenderPassData renderPassData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        Core.Rendering.BlurBlendPass.CreateBuffer(/* … */);
        Core.Rendering.BlurBlendPass.BoxBlur(/* … */);
        TailCall(UnityEngine.Rendering.CommandBufferPool.Release);
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        TailCall(Unresolved);
    }

}
