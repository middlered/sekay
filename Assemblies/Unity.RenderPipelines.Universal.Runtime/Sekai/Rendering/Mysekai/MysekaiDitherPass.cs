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
        if (x0 == 0) goto B12;

    B3:
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B15;
        goto B14;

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

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B25;
        goto B24;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalVectorSafe(/* … */);
        if (w8 == 0) goto B28;
        if (w8 != 0) goto B30;
        goto B29;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B29:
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
