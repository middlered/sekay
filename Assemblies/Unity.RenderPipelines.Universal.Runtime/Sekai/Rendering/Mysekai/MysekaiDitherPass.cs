// Sekai.Rendering.Mysekai.MysekaiDitherPass
namespace Sekai.Rendering.Mysekai;

class MysekaiDitherPass
{
    public MysekaiDitherPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B54;

    B3:
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalVectorSafe(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 != 0) goto B3;

    B54:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(RenderPassEvent passEvent)
    {
        return;
    }

}
