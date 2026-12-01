// Sekai.Core.Rendering.ChromaticAberrationPass
namespace Sekai.Core.Rendering;

class ChromaticAberrationPass
{
    public ChromaticAberrationPass()
    {
        TailCall(System.Object..ctor);
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B11;
        if (w9 == 0) goto B13;
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.DestroyImmediate);

    B13:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);
    }

    public override void Execute(ScriptableRenderContext context, Camera camera, RenderPassData renderPassData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B38;

    B35:
        if (x8 == 0) goto B33;

    B36:
        if (w9 == 0) goto B34;
        Core.Rendering.ChromaticAberrationPass.ExecuteCore(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B38:
        UnresolvedCall();
        if (x8 != 0) goto B36;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private void ExecuteCore(ScriptableRenderContext context, RenderPassData renderPassData, RenderTargetIdentifier source, RenderTargetIdentifier destination, int pass = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B29;

    B6:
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

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B10:
        // cmp w12, w11
        if (ArmCondition.LO) goto B29;
        // cmp x10, x9
        if (ArmCondition.NE) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        if (x26 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(UnityEngine.Debug.LogError);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x24 == 0) goto B30;
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    internal void ExecuteOnComposite(ScriptableRenderContext context, RenderPassData renderPassData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        // cmp w9, #0xb
        if (ArmCondition.LS) goto B8;
        Core.Rendering.ChromaticAberrationPass.ExecuteCore(/* … */);
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.Find(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Debug.LogError);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogError);
    }

}
